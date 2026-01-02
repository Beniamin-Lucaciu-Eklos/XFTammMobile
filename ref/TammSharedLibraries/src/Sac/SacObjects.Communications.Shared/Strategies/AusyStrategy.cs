using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.AusyDataManager;
using static SACObjects.Communications.DataManagers.ModbusInfo;

namespace SACObjects.Communications.Strategies
{
    public class AusyStrategy : BaseStrategy
    {
        private AusyClockHandler ausyClockHandler = null;
        private byte[] CommandWords = null;
        private List<AusyObjectID> expectedReads;

        private List<AusyCommand> ausyCommands;
        private AusyCommandsFromMdm ausyCmdManager;

        public AusyStrategy(AusySocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands) : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            BaseDataMan = new AusyDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode, anagrafica.COST);

            TimeLimitToSkipSetClock.Upper = TimeSpan.FromMinutes(240);
        }

        private AusySocketProtocol AusyProtocol
        {
            get
            {
                return (AusySocketProtocol)baseProtocol;
            }
        }

        private AusyDataManager AusyDataManager
        {
            get
            {
                return (AusyDataManager)BaseDataMan;
            }
        }

        public int GetCommandPacketsCount()
        {
            if ((ausyCommands == null) || (ausyCommands.Count == 0))
                return 0;
            return ausyCommands[0].ausyCmdPackets.Count;
        }

        public int GetCommandsCount()
        {
            if (ausyCommands == null)
                return 0;
            return ausyCommands.Count;
        }

        public byte[] GetCommandWord()
        {
            return CommandWords;
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.Ausy);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            sr.InternalInfo = new AusyExtraInfo();

            AusyDataManager.ExtractMachineStatusPacket(AusyProtocol.machineStatusMessage, AusyProtocol.machineStatusMessageTime, sr);

            ausyClockHandler = new AusyClockHandler(this)
            {
                clockDisplacement = sr.MeterInfo.ClockDisplacement,
                clockValue = sr.InternalInfo.clockValue
            };

            EncodeCommands(sr);

            LoopExecute(sr);

            if (sr.CommandResults?.Count > 0)
                availableCommands.SetResult(sr.CommandResults);

            return sr;
        }

        #region Execute a loop
        public void LoopExecute(IStrategyResult sr)
        {
            byte[] message;
            bool keepRunning = true;
            sr.CommunicationResult = MeterCommunicationResult.OK_OK;
            while (keepRunning && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
            {
                if (AusyProtocol.ReceiveBytes(out message))
                {
                    ModbusFunction receivedFunction = AusyProtocol.GetReceivedModbusFunction(message);
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Received {receivedFunction} packet type");

                    _ = AusyDataManager.EstraiValore(message, 2, out ushort modbusAddress);
                    AusyObjectID ausyObjectID = AusyObjectInfo.GetObjIdFromModbusAddress(modbusAddress);

                    ManageReceivedPacket(message, receivedFunction, modbusAddress, ausyObjectID, out keepRunning, sr);
                }
                else
                {
                    sr.CommunicationResult = MeterCommunicationResult.NOK_HostNotResponding;
                }
            }
        }

        private void ManageReceivedPacket(byte[] message, ModbusFunction receivedFunction, ushort modbusAddress, AusyObjectID ausyObjectID, out bool keepRunning, IStrategyResult sr)
        {
            keepRunning = true;
            switch (receivedFunction)
            {
                case ModbusFunction.ReadHoldingRegisters:
                    ManageReceivedReadHoldingRegisters(message, modbusAddress, ausyObjectID, out keepRunning, sr);
                    break;

                case ModbusFunction.PresetMultipleRegisters:
                    ManageReceivedPresetMultipleRegisters(message, modbusAddress, ausyObjectID, out keepRunning, sr);
                    break;

                default:
                    //L'utilizzo di message[1] nella stampa è un po' rischioso. Se message è lungo meno di due bytes va in eccezione 
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Received unexpected function {receivedFunction} (0x{message[1]})");
                    break;
            }
        }


        #region Gestione delle richieste di lettura

        //Lascio passare sempre la lettura della command word ma blocco tutte le altre letture se non sono attese
        private bool MustBeManaged(AusyObjectID objectID)
        {
            //Lascio passare sempre la lettura della command word ma blocco tutte le altre letture se non sono attese
            if (objectID == AusyObjectID.CommandsWord)
                return true;

            if ((expectedReads != null) && (expectedReads.Any(aoi => aoi == objectID)))
                return true;

            //Se tra tutti i comandi ce ne è almeno uno per cui, nella lista dei suoi commandPackets ce ne è almeno uno
            //che abbia l'object ID corrisondente a quello in esame allora l'objectId in esame è atteso
            if ((ausyCommands != null) && (ausyCommands.Any(ac => ac.ausyCmdPackets.Any(acp => acp.objectID == objectID))))
                return true;

            return false;
        }

        private void ManageReceivedReadHoldingRegisters(byte[] message, ushort modbusAddress, AusyObjectID ausyObjectID, out bool keepRunning, IStrategyResult sr)
        {
            keepRunning = true;
            byte[] values = null;
            LoggerManager.Info($"ID {anagrafica.IDTLT} Received read request for object {ausyObjectID} at address 0x{modbusAddress:X4} that is {modbusAddress + 40001}");

            if (!MustBeManaged(ausyObjectID))
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Received unwaited read request for object {ausyObjectID} at address 0x{modbusAddress:X4} that is {modbusAddress + 40001}");
                keepRunning = false;
                return;
            }

            switch (ausyObjectID)
            {
                case AusyObjectID.CommandsWord:
                    values = ManageCommandWord(message, sr);
                    break;

                case AusyObjectID.UpdateClock:
                    values = ManageUpdateClock();
                    UpdateSetClockCmd(sr);
                    break;

                case AusyObjectID.MachineConfiguration:
                case AusyObjectID.GprsParametersSetup:
                    values = SendCommand(message, ausyObjectID, ref keepRunning, sr);
                    break;

                case AusyObjectID.ChannelSetup:         //Gestito con mappa modbus
                case AusyObjectID.Thresholds:           //Gestito con mappa modbus
                case AusyObjectID.ConnectionDelay:      //Gestito con mappa modbus
                case AusyObjectID.Isteresi:             //Gestito con mappa modbus
                case AusyObjectID.SetupEvents:          //Gestito con mappa modbus
                case AusyObjectID.SetupEventsForDin:    //Gestito con mappa modbus
                    values = SendCommandViaModbusMap(message, ausyObjectID, ref keepRunning, sr);
                    break;

                default:
                    break;
            }

            if (values?.Length > 0)
            {
                AusyProtocol.AnswerToReadRequest(ModbusFunction.ReadHoldingRegisters, message[0], values);
            }
            else
            {
                keepRunning = false;
            }
        }

        private void UpdateSetClockCmd(IStrategyResult sr)
        {
            //Cerco l'AusyCommand che contiene l'AusycommandPacket di risposta all'oggetto richiesto.
            //In questo caso l'AusyCommandPacket ha un array di bytes vuoto nel campo modbusBytes ma l'object Id di riferimento è UpdateClock
            //Posso fare così perchè quando faccio la set clock durante la normale esecuzione della strategia non viene aggiunto un ausyCommand.
            AusyCommand setClockCmd = ausyCommands.FirstOrDefault(ac => ac.ausyCmdPackets.Any(acp => acp.objectID == AusyObjectID.UpdateClock));
            if (setClockCmd == null)
                return;

            LoggerManager.Info($"ID {anagrafica.IDTLT} Updating result for Set clock command");
            setClockCmd.ausyCmdPackets.FirstOrDefault(acp => acp.objectID == AusyObjectID.UpdateClock).sentToDevice = true;

            AddOkCommandResult(setClockCmd, sr);
        }

        private byte[] ManageCommandWord(byte[] message, IStrategyResult sr)
        {
            //Quando il meter richiede la lettura della command word verifico se è necessario aggiornare il clock.
            //In tal caso aggiungo alla command word le maschere di aggiornamento clock e di reboot scheda.
            //Tutto viene fatto nella AdjustClock.
            ausyClockHandler.AdjustClock(sr, ClockHandler.AdjustPolicy.IfNeededLimited, false);

            int index = 4;
            ushort numbOfRegisters;
            if (!AusyDataManager.EstraiValore(message, ref index, out numbOfRegisters))
                return new byte[16];

            byte[] res = new byte[numbOfRegisters * 2];

            //Se non c'è nessun comando rispondo con un array vuoto di lunghezza pari a quella richiesta
            if (CommandWords == null)
            {
                return res;
            }

            //Copia il contenuto di CommandWords nel risultato lasciando a 0 i bit non usati.
            Array.Copy(CommandWords, res, CommandWords.Length);

            return res;
        }

        #endregion Gestione delle richieste di lettura


        #region Gestione delle richieste di scrittura

        private void ManageReceivedPresetMultipleRegisters(byte[] message, ushort modbusAddress, AusyObjectID ausyObjectID, out bool keepRunning, IStrategyResult sr)
        {
            keepRunning = true;
            LoggerManager.Info($"ID {anagrafica.IDTLT} Received write request for object {ausyObjectID} at address 0x{modbusAddress:X4} that is {modbusAddress + 40001}");

            switch (ausyObjectID)
            {
                case AusyObjectID.ParametersPacket:
                    ManageParametersPacket(message, sr);
                    break;

                case AusyObjectID.ParametersTrigger:
                    //ManageParametersTrigger(message, out keepRunning);
                    break;

                case AusyObjectID.PressureStatisticChannel1:
                    ManagePressureStatisticPacket(message, 1, sr);
                    break;

                case AusyObjectID.PressureStatisticChannel2:
                    ManagePressureStatisticPacket(message, 2, sr);
                    break;

                case AusyObjectID.PressureStatisticTimestamp:
                    ManagePressureStatisticTimestamp(message, sr);
                    break;

                case AusyObjectID.PressureStatisticTrigger:
                    ManagePressureStatisticTrigger(message, sr);
                    break;

                case AusyObjectID.Alarm:
                    ManageAlarmPacket(message, sr);
                    break;

                case AusyObjectID.AlarmTrigger:
                    ManageAlarmTriggerPacket(message, sr);
                    break;

                case AusyObjectID.Event:
                    ManageEventPacket(message, sr);
                    break;

                case AusyObjectID.EventValue:
                    ManageEventValuePacket(message, sr);
                    break;

                case AusyObjectID.EventTrigger:
                    ManageEventTriggerPacket(message, sr);
                    break;

                case AusyObjectID.LogHeader:
                    ManageLogHeaderPacket(message, sr);
                    break;

                case AusyObjectID.LogBlockMeasures:
                    ManageLogMeasuresPacket(message, sr);
                    break;

                case AusyObjectID.LogBlockMeasuresTimestamps:
                    ManageLogMeasuresTimestamps(message, sr);
                    break;

                case AusyObjectID.LogBlockNumber:
                    ManageLogBlockNumber(message, sr);
                    break;

                case AusyObjectID.LogBlockTrigger:
                    ManageLogBlockTrigger(message, sr);
                    break;

                case AusyObjectID.Barcode:
                    ManageBarcode(message, out keepRunning, sr);
                    break;

                default:
                    //Ho ricevuto una richiesta di scrittura inattesa, la loggo, ma non interrompo la strategia. 
                    ManageUnknownObjectWriteRequest(message, modbusAddress, out keepRunning);
                    break;
            }

            //Dopo aver gestito il dato ricevuto rispondo al pacchetto di scrittura
            ushort numbOfRegisters;
            int index = AusyDataManager.EstraiValore(message, 4, out numbOfRegisters);
            if (!AusyProtocol.AnswerToWriteRequest(ModbusFunction.PresetMultipleRegisters, message[0], modbusAddress, numbOfRegisters))
            {
                keepRunning = false;
            }
        }

        private void ManageParametersPacket(byte[] message, IStrategyResult sr)
        {
            AusyDataManager.ExtractParametersPacket(message, sr);
        }

        //private void manageParametersTrigger(byte[] message, out bool keepRunning)
        //{
        //    keepRunning = true;
        //}

        private void ManagePressureStatisticPacket(byte[] message, byte channel, IStrategyResult sr)
        {
            _ = AusyDataManager.ExtractPressureStatisticPacket(message, channel, sr);
        }

        private void ManagePressureStatisticTimestamp(byte[] message, IStrategyResult sr)
        {
            _ = AusyDataManager.ExtractPressureStatisticTimestamp(message, sr);
        }

        private void ManagePressureStatisticTrigger(byte[] message, IStrategyResult sr)
        {
            _ = AusyDataManager.ExtractPressureStatisticTrigger(message, sr);
        }

        private void ManageAlarmPacket(byte[] message, IStrategyResult sr)
        {
            _ = AusyDataManager.ExtractAlarmPacket(message, sr);
        }

        private void ManageAlarmTriggerPacket(byte[] message, IStrategyResult sr)
        {
            _ = AusyDataManager.ExtractAlarmTrigger(message, sr);
        }

        private void ManageEventPacket(byte[] message, IStrategyResult sr)
        {
            AusyDataManager.ExtractEventPacket(message, sr);
        }

        private void ManageEventValuePacket(byte[] message, IStrategyResult sr)
        {
            AusyDataManager.ExtractEventValuePacket(message, sr);
        }

        private void ManageEventTriggerPacket(byte[] message, IStrategyResult sr)
        {
            AusyDataManager.ExtractEventTriggerPacket(message, sr);
        }

        private void ManageLogHeaderPacket(byte[] message, IStrategyResult sr)
        {
            AusyDataManager.ExtractLogHeader(message, anagrafica.KPDR, sr);
        }

        private void ManageLogMeasuresPacket(byte[] message, IStrategyResult sr)
        {
            AusyDataManager.ExtractLogMeasures(message, sr);
        }

        private void ManageLogMeasuresTimestamps(byte[] message, IStrategyResult sr)
        {
            AusyDataManager.ExtractLogTimestamps(message, sr);
            if (((AusyExtraInfo)sr.InternalInfo).mustReboot)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Reboot needed!");
                AddExpectedRead(AusyObjectID.UpdateClock, CommandWordMask.RebootScheda);
            }
        }

        private void ManageLogBlockNumber(byte[] message, IStrategyResult sr)
        {

            AusyDataManager.ExtractLogBlockNumber(message, sr);
        }

        private void ManageLogBlockTrigger(byte[] message, IStrategyResult sr)
        {
            AusyDataManager.ExtractLogBlockTrigger(message, sr);
        }

        //La scrittura del Barcode indica la fine della strategia.
        //Il barcode deve essere "0000000000000000" ma non faccio il controllo
        private void ManageBarcode(byte[] message, out bool keepRunning, IStrategyResult sr)
        {
            keepRunning = false;
        }

        private void ManageUnknownObjectWriteRequest(byte[] message, ushort modbusAddress, out bool keepRunning)
        {
            keepRunning = true;
            LoggerManager.Warn($"ID {anagrafica.IDTLT} writing request for unexpected object at address 0x{modbusAddress:X4} that is {modbusAddress + 40001}");
        }

        #endregion Gestione delle richieste di scrittura

        #endregion Execute a loop

        #region Gestione comandi 

        private void AddCommandBitmask(CommandWordMask commandWordMask)
        {
            //Ricerco la bitmask relativa al comando
            if (CommandWords == null)
                CommandWords = new byte[6];

            if (!AusyObjectInfo.CommandMasks.TryGetValue(commandWordMask, out byte[] bitMask))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Creation of unknown command {commandWordMask} issued");
                return;
            }

            for (int i = 0; i < 6; i++)
            {
                CommandWords[i] |= bitMask[i];
            }
        }

        public void AddAusyCommand(AusyCommand ausyCmd)
        {
            foreach (CommandWordMask cwm in ausyCmd.commandWordMasks)
                AddCommandBitmask(cwm);

            ////Per evitare di inserire due scritture per lo stesso oggetto
            //foreach(AusyCommandPacket acp in ausyCmd.ausyCmdPackets)
            //if (!ausyCommandPackets.Any(ac => ac.objectID == acp.objectID))
            //        ausyCommandPackets.Add(acp);
            ausyCommands.Add(ausyCmd);
        }

        public void AddExpectedRead(AusyObjectID ausyObjectID, CommandWordMask commandWordMask)
        {
            AddCommandBitmask(commandWordMask);

            if (expectedReads == null)
                expectedReads = new List<AusyObjectID>();

            if (!expectedReads.Contains(ausyObjectID))
                expectedReads.Add(ausyObjectID);
        }

        public void PrepareClockCommand()
        {
            AddExpectedRead(AusyObjectID.UpdateClock, CommandWordMask.AggiornaOra);
            AddExpectedRead(AusyObjectID.UpdateClock, CommandWordMask.RebootScheda);
        }

        private byte[] ManageUpdateClock()
        {
            //Restituisce il clock da settare, in orario locale e comprensivo di NetLag
            DateTime timeToBeSet = ausyClockHandler.GetClockValue();

            //Lo converto da orario del SAC ad orario del device.
            //Avrei voluto farlo dentro il metodo ausyClockHandler.GetClockValue, ma l'AusyClockHandler non
            //ha il TimeZoneHelper per fare la conversione.
            timeToBeSet = ((AusyDataManager)BaseDataMan).BaseTime.ConvertLocalToDeviceTime(timeToBeSet);

            //Riporto in Unixtime
            uint unixTime = EpochLibrary.Unix.FromDateTime(timeToBeSet);
            return AusyDataManager.UintToModbusWords(unixTime);
        }

        private byte[] SendCommand(byte[] message, AusyObjectID ausyObjectID, ref bool keepRunning, IStrategyResult sr)
        {
            //Dopo aver processato la richiesta si potrebbe rimuovere l'ausyCommandPacket dalla lista, ma
            //in questo modo, se l'apparato tentasse una rilettura non si risponderebbe.
            //E' bene non rimuovere l'ausyCommandPacket dalla lista in modo che l'apparato possa leggerlo di
            //nuovo, ad esempio nel caso in cui, per problemi di rete, non abbia ricevuto la risposta.

            //Cerco l'AusyCommand che contiene l'AusycommandPacket di risposta all'oggetto richiesto
            AusyCommand ausyCommand = ausyCommands.FirstOrDefault(ac => ac.ausyCmdPackets.Any(acp => acp.objectID == ausyObjectID));
            if (ausyCommand == null)
            {
                keepRunning = false;
                return new byte[0];
            }

            //Cerco anche l'AusycommandPacket di risposta all'oggetto richiesto
            AusyCommandPacket ausyCommandPacket = ausyCommand.ausyCmdPackets.FirstOrDefault(acp => acp.objectID == ausyObjectID);
            if (ausyCommandPacket == null)
            {
                keepRunning = false;
                return new byte[0];
            }

            int index = 4;
            ushort numbOfRequestedRegisters;
            if (!AusyDataManager.EstraiValore(message, ref index, out numbOfRequestedRegisters))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Don't understand how many registers where requested, but {ausyCommandPacket.modbusBytes.Length / 2} will be sent");
                ausyCommandPacket.sentToDevice = true;
                AddOkCommandResult(ausyCommand, sr);
                return ausyCommandPacket.modbusBytes;
            }


            int numbOfRequestedBytes = numbOfRequestedRegisters * 2;

            //Attenzione! il meter ha chiesto meno bytes di quelli previsti nella risposta preparata.
            //Rimuovo gli ultimi bytes della risposta preparata per inviare un numero di bytes pari a quello richiesto dal meter.
            if (numbOfRequestedBytes < ausyCommandPacket.modbusBytes.Length)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} {numbOfRequestedRegisters} registers where requested but {ausyCommandPacket.modbusBytes.Length / 2} were prepeared. Tail will be removed.");
                ausyCommandPacket.sentToDevice = true;
                AddOkCommandResult(ausyCommand, sr);
                ausyCommandPacket.modbusBytes = ausyCommandPacket.modbusBytes.Take(numbOfRequestedBytes).ToArray();
                return ausyCommandPacket.modbusBytes;
            }

            //Attenzione! il meter ha chiesto più bytes di quelli previsti nella risposta preparata.
            //Invio un numero di bytes pari a quello richiesto. In testa ci metto i bytes della risposta preparata.
            if (numbOfRequestedBytes > ausyCommandPacket.modbusBytes.Length)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} {numbOfRequestedRegisters} registers where requested but the fields are {ausyCommandPacket.modbusBytes.Length / 2} registers long. Zero padding will be done in order to send {numbOfRequestedRegisters} registers.");
                byte[] buffer = new byte[numbOfRequestedBytes];
                Array.Copy(ausyCommandPacket.modbusBytes, buffer, ausyCommandPacket.modbusBytes.Length);
                ausyCommandPacket.sentToDevice = true;
                AddOkCommandResult(ausyCommand, sr);
                return buffer;
            }

            ausyCommandPacket.sentToDevice = true;
            AddOkCommandResult(ausyCommand, sr);
            return ausyCommandPacket.modbusBytes;
        }

        private byte[] SendCommandViaModbusMap(byte[] message, AusyObjectID ausyObjectID, ref bool keepRunning, IStrategyResult sr)
        {
            //Dopo aver processato la richiesta si potrebbe rimuovere l'ausyCommandPacket dalla lista, ma
            //Dal momento che in questo caso la risposta viene letta dalla mappa modbus e non è contenuta nell'ausyCommandPacket
            //verrebbe la voglia di rimuoverlo.
            //Ma se lo rimuovessimo, e l'apparato tentasse una rilettura non si risponderebbe. Non perchè la risposta è stata 
            //cancellata, quella viene comunque letta dalla mappa modbus, ma perchè tra gli oggetti a cui si è autorizzati a
            //rispondere non ci sarebbe più l'oggetto che era contenuto nell'ausyCommandPacket

            //Cerco l'AusyCommand che contuiene l'AusycommandPacket di risposta all'oggetto richiesto
            AusyCommand ausyCommand = ausyCommands.FirstOrDefault(ac => ac.ausyCmdPackets.Any(acp => acp.objectID == ausyObjectID));
            if (ausyCommand == null)
            {
                keepRunning = false;
                return new byte[0];
            }

            //Cerco anche l'AusycommandPacket di risposta all'oggetto richiesto
            AusyCommandPacket ausyCommandPacket = ausyCommand.ausyCmdPackets.FirstOrDefault(acp => acp.objectID == ausyObjectID);
            if (ausyCommandPacket == null)
            {
                keepRunning = false;
                return new byte[0];
            }

            int index = 4;
            if (!AusyDataManager.EstraiValore(message, ref index, out ushort numbOfRequestedRegisters))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Don't understand how many registers where requested, but {ausyCommandPacket.modbusBytes.Length / 2} will be sent");
                ausyCommandPacket.sentToDevice = true;
                AddOkCommandResult(ausyCommand, sr);
                return ausyCommandPacket.modbusBytes;
            }


            int numbOfRequestedBytes = numbOfRequestedRegisters * 2;

            if ((ausyCmdManager == null) || (ausyCmdManager.modbusMapsManager == null))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Missing modbus maps for read request of object {ausyObjectID} all zero packet will be sent");
                return new byte[numbOfRequestedBytes];
            }


            if (!ausyCmdManager.modbusMapsManager.TryGetRegisters(ausyObjectID, numbOfRequestedRegisters, out byte[] buffer))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Missing modbus maps for read request of object {ausyObjectID} all zero packet will be sent");
                return new byte[numbOfRequestedBytes];
            }

            ausyCmdManager.modbusMapsManager.ModbusMapDump(ausyObjectID);

            ausyCommandPacket.modbusBytes = new byte[buffer.Length];
            Array.Copy(buffer, ausyCommandPacket.modbusBytes, buffer.Length);
            ausyCommandPacket.sentToDevice = true;
            AddOkCommandResult(ausyCommand, sr);
            return ausyCommandPacket.modbusBytes;
        }

        private void AddOkCommandResult(AusyCommand ausyCommand, IStrategyResult sr)
        {
            if (ausyCommand.ausyCmdPackets.All(acp => acp.sentToDevice))
            {
                sr.CommandResults.Add(new MeterCommandResult()
                {
                    Ticket = ausyCommand.Ticket,
                    Esito = StatoComando.Ok,
                    DataExe = AusyDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow)
                });
            }
        }

        private void AddKoCommandResults(IStrategyResult sr)
        {
            //Se c'è un comando per cui non ho inviato tutti i pacchetti necessari lo metto in KO
            foreach (AusyCommand ausyCommand in ausyCommands)
            {
                if (!ausyCommand.ausyCmdPackets.All(acp => acp.sentToDevice))
                {
                    sr.CommandResults.Add(new MeterCommandResult()
                    {
                        Ticket = ausyCommand.Ticket,
                        Esito = StatoComando.Ko,
                        DataExe = AusyDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow)
                    });
                }
            }
        }

        public void EncodeCommands(IStrategyResult sr)
        {
            if (ausyCommands == null)
                ausyCommands = new List<AusyCommand>();

            ausyCmdManager = new AusyCommandsFromMdm(anagrafica);
            sr.CommandResults.AddRange(AddAusyCommands(ausyCmdManager, availableCommands.Runnings));
            sr.CommandResults.AddRange(AddAusyCommands(ausyCmdManager, availableCommands.News));
        }

        private List<MeterCommandResult> AddAusyCommands(AusyCommandsFromMdm ausyCmdManager, List<StrategyCommand> strategyCommands)
        {
            List<MeterCommandResult> CompletedCommands = new List<MeterCommandResult>();
            foreach (StrategyCommand sc in strategyCommands)
            {
                List<AusyCommand> toBeAdded = ausyCmdManager.Encode(sc);
                MdmCommand CommandCode = (MdmCommand)Enum.Parse(typeof(MdmCommand), sc.Key, true);
                if (toBeAdded?.Count > 0)
                {
                    foreach (AusyCommand ac in toBeAdded)
                    {
                        ac.Ticket = sc.Ticket;
                        AddAusyCommand(ac);

                        //Se è un comando di reboot scheda lo metto immediatamente in OK.
                        //La mask di reboot scheda viene aggiunta anche quando si aggiunge il comando di set clock
                        //quindi per trovare il comando di reboot devo vedere anche che sia un RAW.
                        if ((CommandCode == MdmCommand.RAW) && (ac.commandWordMasks.Contains(CommandWordMask.RebootScheda)))
                        {
                            CompletedCommands.Add(new MeterCommandResult()
                            {
                                Ticket = sc.Ticket,
                                Esito = StatoComando.Ok,
                                DataExe = AusyDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow)
                            });
                        }
                    }
                }
                else
                //Se fallisce la decodifica di un comando passo al successivo, ma devo metter KO il comando fallito.
                {
                    CompletedCommands.Add(new MeterCommandResult()
                    {
                        Ticket = sc.Ticket,
                        FailureRson = ausyCmdManager.ErrorMessage,
                        Esito = StatoComando.Ko,
                        DataExe = AusyDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow)
                    });
                }
            }
            return CompletedCommands;
        }

        #endregion Gestione comandi 

        public override void OffLineExecute(IStrategyResult sr)
        {
            //Questo chiama il post process
            base.OffLineExecute(sr);

            //Se alla fine della comunicazione ci sono dei comandi per i quali
            //non ho inviato tutti i pacchetti li metto in KO. 
            AddKoCommandResults(sr);

            //Raggruppo i SingleSamples per OutType e, per ciascun OutType rimuovo
            //tutti i SingleSamples con data antecedente all'ultima data conosciuta 
            StrategyHelper.RemoveAlreadyKnownSamples(anagrafica, sr);

            //Aggiorno il dizionario delle TmLastTime della anagrafica in cache con le date dei SingleSamples rimasti
            StrategyHelper.UpdateTmLastTimeWithSamples(anagrafica, sr, true);

            StrategyHelper.RemoveAlreadyKnownEvents(anagrafica.Parameters.parameters, sr.Events, LogSource.standard);

            Codeves codeves = new Codeves(anagrafica.Parameters.parameters);
            codeves.UpdateAnagrafica(sr.Events, sr.DinStatusInfos);
        }

        public override void Terminate()
        {
            throw new NotImplementedException();
        }
    }

    public class AusyClockHandler : ClockHandler
    {
        public TimeSpan NetLag { get; private set; } = TimeSpan.Zero;
        public double? clockDisplacement { get; set; }
        public ClockValue clockValue { get; set; }

        public AusyClockHandler(AusyStrategy ausyStrategy) : base(ausyStrategy)
        {
        }

        public override bool ReadClockSyncroInfo(out TimeSpan TimeDifference, out TimeSpan NetLag, out ClockValue cv)
        {
            NetLag = this.NetLag;

            if (!clockDisplacement.HasValue)
            {
                TimeDifference = TimeSpan.Zero;
                cv = new ClockValue();
                return false;
            }

            TimeDifference = TimeSpan.FromSeconds(clockDisplacement.Value);
            cv = clockValue;
            return true;
        }

        protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
        {
            ((AusyStrategy)ActiveStrategy).PrepareClockCommand();
            return true;
        }

        /// <summary>
        /// Restituisce il clock da settare, comprensivo di NetLag in orario Locale
        /// </summary>
        /// <returns></returns>
        public DateTime GetClockValue()
        {
            return DateTime.Now + NetLag;
        }
    }

    public class AusyCommandsFromMdm : CommandsFromMDM<AusyCommand>
    {
        private readonly StrategyRegistryEnhanced anagrafica;
        public ModbusMapsManager modbusMapsManager { get; set; }

        public AusyCommandsFromMdm(StrategyRegistryEnhanced anagrafica)
        {
            this.anagrafica = anagrafica;
            modbusMapsManager = new ModbusMapsManager();
        }

        protected override List<AusyCommand> Encode(MdmCommand CommandCode, string value)
        {
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.ANALOGINPUTS_AUSY:
                        return Command_PressureChannelConfig(sValues);

                    case MdmCommand.GPRSAPN_AUSY:
                        return Command_GPRSConfig(sValues);

                    ////case MdmCommand.AUSY_CONFIG_MACCHINA:
                    ////    return Command_DeviceConfig(sValues);

                    case MdmCommand.RAW:
                        return Command_Raw(sValues);

                    case MdmCommand.SET_CLOCK_TSG:
                        return Command_SetClock(sValues);

                    default:
                        return base.Encode(CommandCode, value);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Exception parsing command '{CommandCode}': {ex}";
                return new List<AusyCommand>();
            }
        }

        #region Comando completo di configurazione canali

        private List<AusyCommand> Command_PressureChannelConfig(string[] values)
        {
            /*
             * PACCHETTO SETUP CANALI
             * [0] = setup canale
             * [1] = channelConfigWord
             * [2] = fondoscala pressione 1
             * [3] = delay tra 2 misure
             * PACCHETTO SOGLIE
             * [4] = passaggio di soglia
             * PACCHETTO CONNECTION DELAY
             * [5] = attesa tra due connessioni
             * PACCHETTO ISTERESI
             * [6] = isteresi
             * PACCHETTO SETUP EVENTI
             * [7] = azione pressione
             * [8] = delay pressione
             */

            /*
                Fondo scala 
                Tempo di connessione
                Valore FasciaBassaBassa
                Valore FasciaBassa
                Valore FasciaAlta
                Valore FasciaAltaAlta
                Attivazione modem FasciaBassaBassa
                Attivazione modem FasciaBassa
                Attivazione modem FasciaAlta
                Attivazione modem FasciaAltaAlta

                Fondo scala 
                Tempo di connessione
                Valore FasciaBassaBassa
                Valore FasciaBassa
                Valore FasciaAlta
                Valore FasciaAltaAlta
                Attivazione modem FasciaBassaBassa
                Attivazione modem FasciaBassa
                Attivazione modem FasciaAlta
                Attivazione modem FasciaAltaAlta
             */

            const int NUMBER_OF_ARGS = 10;
            if (values.Length != NUMBER_OF_ARGS && values.Length != 2 * NUMBER_OF_ARGS)
            {
                ErrorMessage = $"Malformed command invalid number of arguments {values.Length}";
                LoggerManager.Warn(ErrorMessage);
                return new List<AusyCommand>();
            }

            ushort numbOfChannels = (ushort)(values.Length / NUMBER_OF_ARGS);
            PressureChannelParams[] parameters = new PressureChannelParams[numbOfChannels];


            //Nella email di Alessandro Bettaglio di giovedì 19/05/2022 17:18 si legge:
            //In configurazione con un canale attivo (terminale di rete) è popolato solo il canale 1, con scala in millibar
            //In configurazione con due canali attivi = canale 1 scala in bar, canale 2 scala in millibar.

            //Se nel comando ci sono 10 parametri sono relativi alla Pd e quindi devo configurare il canale 1
            //Se nel comando ci sono 20 parametri i primi sono relativi alla Pd e devono andare sul canale 2
            //ed i secondi dono relativi alla Pu e devono andare sul canale 1

            if (numbOfChannels == 1)
            {
                if (anagrafica.COST == Costruttore.AUSY_XLEAF_2CH)
                {
                    ErrorMessage = "Received a single channel configuration for a two channels meter";
                    LoggerManager.Warn(ErrorMessage);
                    return new List<AusyCommand>();
                }

                parameters[0] = PressureChannelParamsCheck(values.Take(NUMBER_OF_ARGS).ToArray(), NUMBER_OF_ARGS, ChannelId.CanalePressione1, numbOfChannels);
                if (parameters[0] == null)
                {
                    ErrorMessage = "Failed to create ConfigPressure1 command";
                    LoggerManager.Warn(ErrorMessage);
                    return new List<AusyCommand>();
                }
            }

            if (numbOfChannels == 2)
            {
                if (anagrafica.COST == Costruttore.AUSY_XLEAF_1CH)
                {
                    ErrorMessage = "Received a two channels configuration for a single channel meter";
                    LoggerManager.Warn(ErrorMessage);
                    return new List<AusyCommand>();
                }

                //ATTENZIONE!!
                //Se nel comando ci sono due canali il primo è Pd e deve essere inviato al secondo canale dell'apparato
                //ed il secondo è Pu e deve essere inviato al primo canale dell'apparato

                //Nella email di Alessandro Bettaglio di giovedì 19/05/2022 17:18 si legge:
                //In configurazione con un canale attivo (terminale di rete) è popolato solo il canale 1, con scala in millibar
                //In configurazione con due canali attivi = canale 1 scala in bar, canale 2 scala in millibar.

                //Tuttavia, su Erogasmet, l'apparato 00000537 è un apparato a due canali, ma non rispetta le indicazioni di Ausy.
                //Il Primo canale che dovrebbe essere in Bar emette dei valori che si aggirano intorno ai 25.
                //Il secondo canale è sempre 0. Sembra che abbiano usato un apparato a due canali come se fosse un apparato
                //a canale singolo canale, ossia mettendo una sonda di pressione Downstream sul primo canale e non mettendo
                //niente sul secondo canale.
                //Per porre rimedio a questo errore di configurazione verifico che i valori del secondo canale siano tutti 0.
                //Se sono tutti a zero considero il meter come un singolo canale, cancello i dati relativi al secondo canale
                //E correggo la etichetta ed i valori del primo canale riportando Pd ed il valore in millibar.
                //Da una chiamata con Arici pare che lo 00000537 sia un XSTEAM

                //Pertanto se mi arriva una configurazione di due canali, ma il flag firstchannelOnly è attivo devo configurare 
                //solo il primo canale con la Pd
                //Per fare questo dovrei salvare il valore dei firstChannelOnly in anagrafica nel campo AUX. Attualmente non c'è!!!

                parameters[0] = PressureChannelParamsCheck(values.Take(NUMBER_OF_ARGS).ToArray(), NUMBER_OF_ARGS, ChannelId.CanalePressione2, numbOfChannels);
                if (parameters[0] == null)
                {
                    ErrorMessage = "Failed to create ConfigPressure2 command";
                    LoggerManager.Warn(ErrorMessage);
                    return new List<AusyCommand>();
                }

                parameters[1] = PressureChannelParamsCheck(values.Skip(NUMBER_OF_ARGS).Take(NUMBER_OF_ARGS).ToArray(), NUMBER_OF_ARGS, ChannelId.CanalePressione1, numbOfChannels);
                if (parameters[1] == null)
                {
                    ErrorMessage = "Failed to create ConfigPressure1 command";
                    LoggerManager.Warn(ErrorMessage);
                    return new List<AusyCommand>();
                }
            }

            //Ho verificato la correttezza della stringa di comando ed ho raccolto i dati in essa contenuti
            //Mi devo creare le mappe modbus delle aree relative ai 5 pacchetti che il meter me richiederà:
            //"Setup canali", "Setup Soglie", "Connection delay", "Isteresi" e "Setup eventi"
            //N.B. Il modbusMapsManager è stato creato nel costruttore dell'AusyCommandsFromMdm e quindi 
            //non è null. Il metodo di creazione delle mappe crea le sincgole mappe solo se non sono null.
            //Così si evitano sovrascritture. Nel caso di più comandi che insistono sulla stessa mappa
            //la mappa non viene sovrascritta ad ogni comando.
            modbusMapsManager.CreateMapsForChannelConfig();

            List<AusyCommandRecord> commandRecords = new List<AusyCommandRecord>();
            for (int i = 0; i < numbOfChannels; i++)
            {
                AusyCommandRecord channelConfig = Command_ChannelConfig(parameters[i].ChannelIdentifier, parameters[i].SetupChannelParams);
                if (channelConfig != null)
                    commandRecords.Add(channelConfig);
                else
                {
                    ErrorMessage = $"Failed to create ChannelConfig command for channel {parameters[i].ChannelIdentifier}";
                    LoggerManager.Warn(ErrorMessage);
                    return new List<AusyCommand>();
                }

                AusyCommandRecord thresholdConfig = Command_Threshold(parameters[i].ChannelIdentifier, parameters[i].Thresholds);
                if (thresholdConfig != null)
                    commandRecords.Add(thresholdConfig);
                else
                {
                    ErrorMessage = $"Failed to create ThresholdConfig command for channel {parameters[i].ChannelIdentifier}";
                    LoggerManager.Warn(ErrorMessage);
                    return new List<AusyCommand>();
                }

                AusyCommandRecord connectionDelay = Command_ConnectionDelay(parameters[i].ChannelIdentifier, parameters[i].ConnectionDelaies);
                if (connectionDelay != null)
                    commandRecords.Add(connectionDelay);
                else
                {
                    ErrorMessage = $"Failed to create ConnectionDelay command for channel {parameters[i].ChannelIdentifier}";
                    LoggerManager.Warn(ErrorMessage);
                    return new List<AusyCommand>();
                }

                AusyCommandRecord hysteresis = Command_Isteresi(parameters[i].ChannelIdentifier, parameters[i].Isteresi);
                if (hysteresis != null)
                    commandRecords.Add(hysteresis);
                else
                {
                    ErrorMessage = $"Failed to create Isteresi command for channel {parameters[i].ChannelIdentifier}";
                    LoggerManager.Warn(ErrorMessage);
                    return new List<AusyCommand>();
                }

                AusyCommandRecord eventsSetup = Command_EventsSetup(parameters[i].ChannelIdentifier, parameters[i].SetupChannelEventsParams);
                if (eventsSetup != null)
                    commandRecords.Add(eventsSetup);
                else
                {
                    ErrorMessage = $"Failed to create EventsSetup command for channel {parameters[i].ChannelIdentifier}";
                    LoggerManager.Warn(ErrorMessage);
                    return new List<AusyCommand>();
                }

                //05030544002D
                //Il meter fa una richiesta di 0x2D (45) registri a partire dall'indirizzo 0x544 (41349), con cui acquisisce
                //i primi 45 registri della mappa Setup Eventi, ossia dal registro 41349 al 41393 compresi.
                //Questa parte di mappa modbus viene popolata con i dati relativi ad i canali 1 e 2 
                //Il metodo Command_EventsSetup popola questa pare di mappa con i dati di configurazione di pressione 1 e 2.
                //050305710042
                //Subito dopo (o prima) fa una seconda richiesta di 0x42 (66) registri a partire dall'indirizzo 0x571 (41394)
                //con cui acquisisce i secondi 66 registri della mappa Setup Eventi, ossia dal registro 41394 al 41459 compresi.
                //Questa parte di mappa modbus contiene i dati relativi agli ingressi digitali, che non vengono modificati in 
                //questo comando, quindi il comando la lascia inalterata.
                //
                //Il meter utilizza due pachetti per acquisire tutta la mappa Setup Eventi.
                //Con un pacchetto recupera la prima parte, contenente i dati di pressione 1 e 2 e temperatura, e con l'altro
                //recupera la seconda parte contenente i dati degli ingressi ed uscite digitali.
                AusyCommandRecord eventsSetupForDin = new AusyCommandRecord(new AusyCommandPacket(AusyObjectID.SetupEventsForDin, null), CommandWordMask.None);
                commandRecords.Add(eventsSetupForDin);
            }

            //Se arrivo qui ho processato correttamente il comando ed ho preparato tutti i pacchetti

            //Devo uscire con una lista di un solo AusyCommand.
            //Questo unico ausyCommand deve contenere l'elenco deoi pacchetti da inviare e
            //l'elenco delle CommandWordMask da inserire.

            List<AusyCommandPacket> ausyCmdPackets = new List<AusyCommandPacket>();
            List<CommandWordMask> commandWordMasks = new List<CommandWordMask>();
            foreach (AusyCommandRecord acr in commandRecords)
            {
                //Devo inserire un solo AusyCommandPacket per ogni AusyObjectID
                if (!ausyCmdPackets.Any(ausyCmdPacket => ausyCmdPacket.objectID == acr.ausyCommandPacket.objectID))
                    ausyCmdPackets.Add(acr.ausyCommandPacket);

                //Devo inserire una commandWord una sola volta. (Questo in realtà potrebbe anche non essere necessario).
                //Non inserisco CommandWordMask.None
                if ((acr.commandWordMask != CommandWordMask.None) &&
                    (!commandWordMasks.Any(commandWordMask => commandWordMask == acr.commandWordMask)))
                {
                    commandWordMasks.Add(acr.commandWordMask);
                }
            }

            List<AusyCommand> ausyCommands = new List<AusyCommand>();
            AusyCommand ausyCommand = new AusyCommand(ausyCmdPackets, commandWordMasks);
            ausyCommands.Add(ausyCommand);

            return ausyCommands;
        }

        #region Metodi per il popolamento delle aree modbus per i comandi

        private bool CheckChannelId(ChannelId channelId)
        {
            //if ((channelId != ChannelId.CanalePressione1) && (channelId != ChannelId.CanalePressione2))
            //    throw new ArgumentOutOfRangeException($"Channel {channelId} is not managed yet");

            return ((channelId == ChannelId.CanalePressione1) || (channelId == ChannelId.CanalePressione2));
        }

        //Da usare per scegliere la commandMask da applicare quando si fa la configurazione dei canali
        //P1, P2, e probabilmete anche Pt1000, DIN e DOUT
        private CommandWordMask GetCommandMaskFormChannelId(ChannelId channelId)
        {
            switch (channelId)
            {
                case ChannelId.CanalePressione1:
                    return CommandWordMask.Configura_Pressione_1;

                case ChannelId.CanalePressione2:
                    return CommandWordMask.Configura_Pressione_2;

                default:
                    return CommandWordMask.None;
            }
        }

        #region Metodi per il popolamento della area modbus di "Setup canali"

        private AusyCommandRecord Command_ChannelConfig(ChannelId channelId, SetupChannelParams setupChannelParams)
        {
            if (!CheckChannelId(channelId))
                throw new ArgumentOutOfRangeException($"Channel {channelId} is not managed yet");

            //Se la scrittura nella mappa modbus fallisce non ho il comando da inviare
            if (!WriteChannelSetup(channelId, setupChannelParams.ChannelConfigWord, setupChannelParams.FullScaleValue, setupChannelParams.SamplingSeconds))
                return null;

            CommandWordMask commandWordMask = GetCommandMaskFormChannelId(channelId);
            AusyCommandPacket ausyCommandPacket = new AusyCommandPacket(AusyObjectID.ChannelSetup);

            return new AusyCommandRecord(ausyCommandPacket, commandWordMask);
        }

        private bool WriteChannelSetup(ChannelId channelId, ushort ChannelConfigWord, float MaxPressValue, ushort[] SamplingSecondsArray)
        {
            AusyFieldID setup;
            AusyFieldID fullScale;
            AusyFieldID delay;
            switch (channelId)
            {
                case ChannelId.CanalePressione1:
                    setup = AusyFieldID.SetupPressioniEPt1000;
                    fullScale = AusyFieldID.FondoscalaPressione1;
                    delay = AusyFieldID.DelayTra2MisurePressione1RangeLL;
                    break;

                case ChannelId.CanalePressione2:
                    setup = AusyFieldID.SetupPressioniEPt1000;
                    fullScale = AusyFieldID.FondoscalaPressione2;
                    delay = AusyFieldID.DelayTra2MisurePressione2RangeLL;
                    break;

                default:
                    return false;
            }
            return WriteChannelSetup(setup, fullScale, delay, ChannelConfigWord, MaxPressValue, SamplingSecondsArray);
        }

        private bool WriteChannelSetup(AusyFieldID setup, AusyFieldID fullScale, AusyFieldID delay, ushort ChannelConfigWord, float MaxPressValue, ushort[] SamplingSecondsArray)
        {
            if (!modbusMapsManager.BitMaskUpdateUshort(setup, ChannelConfigWord))
                return false;

            if (!modbusMapsManager.WriteFloat(fullScale, MaxPressValue))
                return false;

            //Verificare che l'array sia lungo 5
            //if (!AusyObjectInfo.tryGetRegisterAddress(delay, out ushort registerAddress))
            //    return false;

            //for (int i = 0; i < SamplingSecondsArray.Length; i++)
            //{
            //    if (!modbusMapsManager.WriteUshort(registerAddress++, SamplingSecondsArray[i]))
            //        return false;
            //}

            if (!modbusMapsManager.WriteUshortArray(delay, SamplingSecondsArray))
                return false;

            return true;
        }

        #endregion Metodi per il popolamento della area modbus di "Setup canali"

        #region Metodi per il popolamento della area modbus di "Setup soglie"

        private AusyCommandRecord Command_Threshold(ChannelId channelId, float[] thresholds)
        {
            if (!CheckChannelId(channelId))
                throw new ArgumentOutOfRangeException($"Channel {channelId} is not managed yet");

            //Se la scrittura nella mappa modbus fallisce non ho il comando da inviare
            if (!WriteThresholdsSetup(channelId, thresholds))
                return null;

            CommandWordMask commandWordMask = GetCommandMaskFormChannelId(channelId);
            AusyCommandPacket ausyCommandPacket = new AusyCommandPacket(AusyObjectID.Thresholds);

            return new AusyCommandRecord(ausyCommandPacket, commandWordMask);
        }

        private bool WriteThresholdsSetup(ChannelId channelId, float[] thresholds)
        {
            AusyFieldID thresholdsFieldId;
            switch (channelId)
            {
                case ChannelId.CanalePressione1:
                    thresholdsFieldId = AusyFieldID.Soglia_LL_L_Pressione1;
                    break;

                case ChannelId.CanalePressione2:
                    thresholdsFieldId = AusyFieldID.Soglia_LL_L_Pressione2;
                    break;

                default:
                    return false;
            }
            return WriteThresholdsSetup(thresholdsFieldId, thresholds);
        }

        private bool WriteThresholdsSetup(AusyFieldID thresholdsFieldId, float[] thresholds)
        {
            //Verificare che l'array sia lungo 4
            if (thresholds.Length != ChannelParams.NumbOfThresholds)
                return false;

            if (!modbusMapsManager.WriteFloatArray(thresholdsFieldId, thresholds))
                return false;

            return true;
        }

        #endregion Metodi per il popolamento della area modbus di "Setup soglie"


        #region Metodi per il popolamento della area modbus di "Connection delay"

        private AusyCommandRecord Command_ConnectionDelay(ChannelId channelId, uint[] ConnectionDelaies)
        {
            if (!CheckChannelId(channelId))
                throw new ArgumentOutOfRangeException($"Channel {channelId} is not managed yet");

            //Se la scrittura nella mappa modbus fallisce non ho il comando da inviare
            if (!WriteConnectionDelaies(channelId, ConnectionDelaies))
                return null;

            CommandWordMask commandWordMask = GetCommandMaskFormChannelId(channelId);
            AusyCommandPacket ausyCommandPacket = new AusyCommandPacket(AusyObjectID.ConnectionDelay);

            return new AusyCommandRecord(ausyCommandPacket, commandWordMask);
        }

        private bool WriteConnectionDelaies(ChannelId channelId, uint[] ConnectionDelaies)
        {
            AusyFieldID connDelayFieldId;
            switch (channelId)
            {
                case ChannelId.CanalePressione1:
                    connDelayFieldId = AusyFieldID.AttesaTra2ConnessioniRange_LL_Pressione1;
                    break;

                case ChannelId.CanalePressione2:
                    connDelayFieldId = AusyFieldID.AttesaTra2ConnessioniRange_LL_Pressione2;
                    break;

                default:
                    return false;
            }
            return WriteConnectionDelaies(connDelayFieldId, ConnectionDelaies);
        }

        private bool WriteConnectionDelaies(AusyFieldID thresholdsAddr, uint[] ConnectionDelaies)
        {
            //Verificare che l'array sia lungo 5
            if (ConnectionDelaies.Length != ChannelParams.NumbOfBands)
                return false;

            if (!modbusMapsManager.WriteUintArray(thresholdsAddr, ConnectionDelaies))
                return false;

            return true;
        }

        #endregion Metodi per il popolamento della area modbus di "Setup soglie"


        #region Metodi per il popolamento della area modbus di "Isteresi"

        private AusyCommandRecord Command_Isteresi(ChannelId channelId, float[] Isteresi)
        {
            if (!CheckChannelId(channelId))
                throw new ArgumentOutOfRangeException($"Channel {channelId} is not managed yet");

            //Se la scrittura nella mappa modbus fallisce non ho il comando da inviare
            if (!WriteIsteresi(channelId, Isteresi))
                return null;

            CommandWordMask commandWordMask = GetCommandMaskFormChannelId(channelId);
            AusyCommandPacket ausyCommandPacket = new AusyCommandPacket(AusyObjectID.Isteresi);

            return new AusyCommandRecord(ausyCommandPacket, commandWordMask);
        }

        private bool WriteIsteresi(ChannelId channelId, float[] Isteresi)
        {
            AusyFieldID isteresyFieldId;
            switch (channelId)
            {
                case ChannelId.CanalePressione1:
                    isteresyFieldId = AusyFieldID.Isteresi_LL_L_Pressione1;
                    break;

                case ChannelId.CanalePressione2:
                    isteresyFieldId = AusyFieldID.Isteresi_LL_L_Pressione2;
                    break;

                default:
                    return false;
            }
            return WriteIsteresi(isteresyFieldId, Isteresi);
        }

        private bool WriteIsteresi(AusyFieldID isteresiFieldId, float[] Isteresi)
        {
            //Verificare che l'array sia lungo 4
            if (Isteresi.Length != ChannelParams.NumbOfThresholds)
                return false;

            if (!modbusMapsManager.WriteFloatArray(isteresiFieldId, Isteresi))
                return false;

            return true;
        }

        #endregion Metodi per il popolamento della area modbus di "Isteresi"


        #region Metodi per il popolamento della area modbus di "Setup eventi"

        private AusyCommandRecord Command_EventsSetup(ChannelId channelId, SetupChannelEventsParams setupChannelEventsParams)
        {
            if (!CheckChannelId(channelId))
                throw new ArgumentOutOfRangeException($"Channel {channelId} is not managed yet");

            //Se la scrittura nella mappa modbus fallisce non ho il comando da inviare
            if (!WriteSetupEventi(channelId, setupChannelEventsParams))
                return null;

            CommandWordMask commandWordMask = GetCommandMaskFormChannelId(channelId);
            AusyCommandPacket ausyCommandPacket = new AusyCommandPacket(AusyObjectID.SetupEvents);

            return new AusyCommandRecord(ausyCommandPacket, commandWordMask);
        }

        private bool WriteSetupEventi(ChannelId channelId, SetupChannelEventsParams setupChannelEventsParams)
        {
            AusyFieldID setupeventiFieldId;
            switch (channelId)
            {
                case ChannelId.CanalePressione1:
                    setupeventiFieldId = AusyFieldID.Azione_Pressione1_Soglia_LL;
                    break;

                case ChannelId.CanalePressione2:
                    setupeventiFieldId = AusyFieldID.Azione_Pressione2_Soglia_LL;
                    break;

                default:
                    return false;
            }
            return WriteSetupEventi(setupeventiFieldId, setupChannelEventsParams);
        }

        //ATTENZIONE!! Non è valido per gli ingressi digitali!!!!!!
        private bool WriteSetupEventi(AusyFieldID setupeventiFieldId, SetupChannelEventsParams setupChannelEventsParams)
        {
            //Verificare che l'array sia lungo 5
            if ((setupChannelEventsParams.EventAction.Length != ChannelParams.NumbOfBands) ||
                (setupChannelEventsParams.EventActionDelay.Length != ChannelParams.NumbOfBands))
                return false;

            (ushort usValue, uint uiValue)[] usUiRecors = new (ushort usValue, uint uiValue)[setupChannelEventsParams.EventAction.Length];

            for (int i = 0; i < usUiRecors.Length; i++)
            {
                usUiRecors[i] = (setupChannelEventsParams.EventAction[i], setupChannelEventsParams.EventActionDelay[i]);
            }

            if (!modbusMapsManager.WriteUshortUintRecordsArray(setupeventiFieldId, usUiRecors))
                return false;

            return true;
        }

        #endregion Metodi per il popolamento della area modbus di "Setup eventi"

        #endregion Metodi per il popolamento delle aree modbus per i comandi

        #endregion Comando completo di configurazione canali

        #region Comando di configurazione GPRS

        private List<AusyCommand> Command_GPRSConfig(string[] values)
        {
            //String 12 byte Numero sms server          40129 - 40134
            //String 20 byte APN url                    40135 - 40144
            //String 10 byte APN userid                 40145 - 40149
            //String 16 byte APN password               40150 - 40157
            //String 16 byte IP server Modbus           40158 - 40165
            //Uint16 2 byte Porta server Modbus         40166
            //Uint16 2 byte Tentativi di connettersi    40167           3
            //Uint16 2 byte Invio log                   40168           0
            //Uint16 2 byte Canale inizio ModBus        40169           1
            //Uint16 2 byte Canale fine ModBus          40170           15

            GprsConfigParams gprsParams = GprsConfigParamsCheck(values);
            if (gprsParams == null)
                return null;

            byte[] buffer = CreateBufferForGprsConfiguration(gprsParams);

            if (!BufferCheck(buffer))
                return null;

            //Preparo la lista di AusyCommandPackets con un pacchetto solo
            AusyCommandPacket ausyCmdPacket = new AusyCommandPacket(AusyObjectID.GprsParametersSetup, buffer);
            List<AusyCommandPacket> ausyCommandPackets = new List<AusyCommandPacket>() { ausyCmdPacket };

            //Preparo la lista di CommandWordMask con un sola CommandWordMask
            List<CommandWordMask> commandWordMasks = new List<CommandWordMask>() { CommandWordMask.AggiornaConfigurazioneGprs };

            //Preparo l'ausyCommandPacket che contiene le due liste
            AusyCommand ausyCommand = new AusyCommand(ausyCommandPackets, commandWordMasks);

            //Preparo la lista contenente l'unico AusyCommand
            return new List<AusyCommand>() { ausyCommand };
        }

        public static byte[] CreateBufferForGprsConfiguration(GprsConfigParams gprsParams)
        {
            byte[] buffer = new byte[84];

            int index = 0;
            bool writeOk = true;
            writeOk &= WriteValue(buffer, ref index, gprsParams.smsServerNum);
            //Riposiziono l'indice perchè il numero di telefono potrebbe essere più corto
            index = 12;

            writeOk &= WriteValue(buffer, ref index, gprsParams.apn);
            //Riposiziono l'indice perchè l'apn potrebbe essere più corto
            index = 32; //12 + 20;

            if (!string.IsNullOrEmpty(gprsParams.apnUserName))
                writeOk &= WriteValue(buffer, ref index, gprsParams.apnUserName);
            //Riposiziono l'indice perchè lo username potrebbe essere più corto o vuoto
            index = 42; //12 + 20 + 10;


            if (!string.IsNullOrEmpty(gprsParams.apnPassword))
                writeOk &= WriteValue(buffer, ref index, gprsParams.apnPassword);
            //Riposiziono l'indice perchè la password potrebbe essere più corta o vuota
            index = 58; //12 + 20 + 10 + 16;


            writeOk &= WriteValue(buffer, ref index, gprsParams.ipAddress);
            //Riposiziono l'indice perchè anche l'indirizzo IP potrebbe essere più corto
            index = 74; //12 + 20 + 10 + 16 + 16;

            writeOk &= WriteValue(buffer, ref index, gprsParams.port);
            //Non è necessario riposizionare l'indice
            //index = 76; //12 + 20 + 10 + 16 + 16 + 2;

            writeOk &= WriteValue(buffer, ref index, gprsParams.numbOfAttempts);
            //Non è necessario riposizionare l'indice
            //index = 78; //12 + 20 + 10 + 16 + 16 + 2 + 2;

            writeOk &= WriteValue(buffer, ref index, gprsParams.logSend);
            //Non è necessario riposizionare l'indice
            //index = 80; //12 + 20 + 10 + 16 + 16 + 2 + 2 + 2;

            writeOk &= WriteValue(buffer, ref index, gprsParams.firstModbusChannel);
            //Non è necessario riposizionare l'indice
            //index = 82; //12 + 20 + 10 + 16 + 16 + 2 + 2 + 2 + 2;

            writeOk &= WriteValue(buffer, ref index, gprsParams.lastModbusChannel);
            //Non è necessario riposizionare l'indice
            //index = 80; //12 + 20 + 10 + 8 + 16 + 2 + 2 + 2 + 2 + 2;


            if (writeOk)
                return buffer;
            else
                return new byte[0];
        }

        private GprsConfigParams GprsConfigParamsCheck(string[] values)
        {
            //String 12 byte Numero sms server          40129 - 40134
            //String 20 byte APN url                    40135 - 40144
            //String 10 byte APN userid                 40145 - 40149
            //String 16 byte APN password               40150 - 40157
            //String 16 byte IP server Modbus           40158 - 40165
            //Uint16 2 byte Porta server Modbus         40166
            //Uint16 2 byte Tentativi di connettersi    40167           3
            //Uint16 2 byte Invio log                   40168           0
            //Uint16 2 byte Canale inizio ModBus        40169           1
            //Uint16 2 byte Canale fine ModBus          40170           15

            //Esempio di stringa di comando
            //Numero sms server; APN; APN userName; APN password; Indirizzo IP; Porta
            //+393359609600;ibox.tim.it;;;88.63.177.204;5102

            if (!ConfigParamsCheck(values, 6))
            {
                LoggerManager.Warn($"Error: {ErrorMessage}");
                return null;
            }

            //Dalla email di Battaglio del mercoledì 15/06/2022 10:21 si dice che il numero di telefono non serve.
            //Pertanto, se arriva vuoto, lo accetto. Se invece arriva qualcosa verifico che sia corretto.
            if (!string.IsNullOrEmpty(values[0]))
            {
                if (!SimDataHelper.IsAValidTelNumber(values[0]))
                {
                    ErrorMessage = "Invalid telephone number";
                    LoggerManager.Warn(ErrorMessage);
                    return null;
                }

                if (values[0].StartsWith("+39"))
                    values[0] = values[0].Substring(3);
                else if (values[0].StartsWith("39"))        //TODO Pericoloso: Wind3 e VeryMobile usano i prefissi 391, 391 e 393
                    values[0] = values[0].Substring(2);

                if ((values[0].Length > 12))
                {
                    ErrorMessage = "Invalid telephone number";
                    LoggerManager.Warn(ErrorMessage);
                    return null;
                }
            }

            //Nella documentazione si dice che sono 20 bytes
            //L'APN deve essere sempre presente. String.empty non è ammesso. 
            if (string.IsNullOrEmpty(values[1]))
            {
                ErrorMessage = "Missing APN";
                LoggerManager.Warn(ErrorMessage);
                return null;
            }

            if (values[1].Length > 20)
            {
                ErrorMessage = $"Invalid APN {values[1]}";
                LoggerManager.Warn(ErrorMessage);
                return null;
            }

            //String.empty è ammesso
            if (values[2].Length > 10)
            {
                ErrorMessage = $"Invalid APN user name {values[2]}";
                LoggerManager.Warn(ErrorMessage);
                return null;
            }


            //String.empty è ammesso
            if (values[3].Length > 16)
            {
                ErrorMessage = $"Invalid APN password {values[3]}";
                LoggerManager.Warn(ErrorMessage);
                return null;
            }

            //L'indirizzo IP deve essere sempre presente. String.empty non è ammesso. 
            if (string.IsNullOrEmpty(values[4]))
            {
                ErrorMessage = "Missing IP address";
                LoggerManager.Warn(ErrorMessage);
                return null;
            }

            if (!IPAddress.TryParse(values[4], out IPAddress ipAddress))
            {
                ErrorMessage = $"Invalid IP address {values[4]}";
                LoggerManager.Warn(ErrorMessage);
                return null;
            }

            //La porta deve essere sempre presente. String.empty non è ammesso. 
            if (string.IsNullOrEmpty(values[5]))
            {
                ErrorMessage = "Missing port";
                LoggerManager.Warn(ErrorMessage);
                return null;
            }

            if (!UInt16.TryParse(values[5], out ushort port))
            {
                ErrorMessage = $"Invalid port {values[5]}";
                LoggerManager.Warn(ErrorMessage);
                return null;
            }

            //Popolo le parti mancanti con dei valori di default
            ushort numbOfAttempts = 3;
            ushort logSend = 0;
            ushort firstModbusChannel = 1;
            ushort lastModbusChannel = 15;

            GprsConfigParams retVal = new GprsConfigParams
            {
                smsServerNum = values[0],
                apn = values[1],
                apnUserName = values[2],
                apnPassword = values[3],
                ipAddress = values[4],
                port = port,
                numbOfAttempts = numbOfAttempts,
                logSend = logSend,
                firstModbusChannel = firstModbusChannel,
                lastModbusChannel = lastModbusChannel
            };

            return retVal;
        }

        #endregion Comando di configurazione GPRS

        #region Comando di Reboot

        private List<AusyCommand> Command_Raw(string[] values)
        {
            if (!ConfigParamsCheck(values, 1))
            {
                LoggerManager.Warn($"Error: {ErrorMessage}");
                return null;
            }

            switch (values[0].ToLower())
            {
                case "reboot":
                    return Command_Reboot();

                default:
                    LoggerManager.Warn($"Error: invalid command \"{values[0]}\"");
                    return null;
            }
        }

        private List<AusyCommand> Command_Reboot()
        {
            //Preparo l'ausyCommandPacket che contiene le due liste
            //Dal momento che il comando di reboot non prevede una richiesta da parte del meter nè una risposta da parte del SAC
            //la lista con i pacchetti da inviare è vuota
            AusyCommand ausyCommand = new AusyCommand(new List<AusyCommandPacket>(), new List<CommandWordMask> { CommandWordMask.RebootScheda });

            //Preparo la lista contenente l'unico AusyCommand
            return new List<AusyCommand>() { ausyCommand };
        }

        #endregion Comando di Reboot


        #region Comando di Set clock

        private List<AusyCommand> Command_SetClock(string[] sValues)
        {
            //Preparo la lista di AusyCommandPackets con un pacchetto solo
            AusyCommandPacket ausyCmdPacket = new AusyCommandPacket(AusyObjectID.UpdateClock, null);
            List<AusyCommandPacket> ausyCommandPackets = new List<AusyCommandPacket>() { ausyCmdPacket };

            //Preparo la lista di CommandWordMask che contiene due CommandWordMask
            List<CommandWordMask> commandWordMasks = new List<CommandWordMask>() { CommandWordMask.AggiornaOra, CommandWordMask.RebootScheda };

            AusyCommand ausyCommand = new AusyCommand(ausyCommandPackets, commandWordMasks);

            //Preparo la lista contenente l'unico AusyCommand
            return new List<AusyCommand>() { ausyCommand };
        }

        #endregion Comando di Set clock


        private bool ConfigParamsCheck(string[] values, int len)
        {
            //Verifico che non manchi nessun argomento
            if (values.Length != len)
            {
                ErrorMessage = "Malformed command";
                return false;
            }

            //Se non è presente nemmeno un parametro non invio il comando
            if (values.All(par => string.IsNullOrEmpty(par)))
            {
                ErrorMessage = string.Format("Malformed command");
                return false;
            }
            return true;
        }

        #region PressureChannelParamsCheck e metodi accessori

        private PressureChannelParams PressureChannelParamsCheck(string[] values, int numOfArgs, ChannelId channelId, ushort numbOfChannels)
        {
            if (!ConfigParamsCheck(values, numOfArgs))
            {
                LoggerManager.Warn($"Error: {ErrorMessage}");
                return null;
            }

            /*
            * [0] = setup canale
            * [1] = channelConfigWord
            * [2] = fondoscala pressione 1
            * [3] = delay tra 2 misure banda LL
            * [4] = delay tra 2 misure banda L
            * [5] = delay tra 2 misure banda N
            * [6] = delay tra 2 misure banda H
            * [7] = delay tra 2 misure banda HH
            * [8] = soglia LL_L
            * [9] = soglia L_N
            * [10] = soglia N_H
            * [11] = soglia H_HH
            * [12] = attesa tra due connessioni per fascia N
            * [13] = attesa tra due connessioni per altre fasce
            * [14] = isteresi
            * [15] = azione pressione
            * [16] = delay pressione
            */

            /*
                Fondo scala 
                Tempo di connessione
                Valore FasciaBassaBassa
                Valore FasciaBassa
                Valore FasciaAlta
                Valore FasciaAltaAlta
                Attivazione modem FasciaBassaBassa
                Attivazione modem FasciaBassa
                Attivazione modem FasciaAlta
                Attivazione modem FasciaAltaAlta

                Fondo scala 
                Tempo di connessione
                Valore FasciaBassaBassa
                Valore FasciaBassa
                Valore FasciaAlta
                Valore FasciaAltaAlta
                Attivazione modem FasciaBassaBassa
                Attivazione modem FasciaBassa
                Attivazione modem FasciaAlta
                Attivazione modem FasciaAltaAlta
             */

            //if (!ushort.TryParse(values[0], out ushort channelNumber))
            //{
            //    LoggerManager.Warn($"Error: invalid value {values[0]} for channel number");
            //    return null;
            //}

            //Nella email di Alessandro Bettaglio di giovedì 19/05/2022 17:18 si legge:
            //In configurazione con un canale attivo (terminale di rete) è popolato solo il canale 1, con scala in millibar
            //In configurazione con due canali attivi = canale 1 scala in bar, canale 2 scala in millibar.

            //Se nel comando ci sono 10 parametri sono relativi alla Pd e quindi devo configurare il canale 1
            //Se nel comando ci sono 20 parametri i primi sono relativi alla Pd e devono andare sul canale 2
            //ed i secondi dono relativi alla Pu e devono andare sul canale 1


            //La word di configurazione pressioni è così costituita:
            //Bit 15-3: Reserved
            //Bit 2: Pt1000 abilitato
            //Bit 1: Pressione 2 abilitato
            //Bit 0: Pressione 1 abilitato
            //Ogni bit indica un'azione da svolgere solo in caso esso sia alto, impostare sempre a 1.


            string completionString = AusyCmdHelper.GetCompletionString(channelId, numbOfChannels);
            LoggerManager.Debug($"Parsing channel parameters for channel {channelId} with {numbOfChannels} channels ({completionString})");

            ushort channelConfigWord = AusyCmdHelper.GetChannelConfigWord(channelId);
            if (channelConfigWord == ushort.MinValue)
            {
                LoggerManager.Warn($"Error: Can't find channel config word for channel {channelId} with {numbOfChannels} channels");
                return null;
            }

            #region Fondoscala

            if (!GetKmolt(channelId, numbOfChannels, out float kmolt))
                return null;

            if (!GetFullScale(values, kmolt, out float maxPressValue))
                return null;

            #endregion Fondoscala

            #region Ritardo di campionamento

            ushort[] samplingSeconds = GetSamplingSecondsInterval();

            #endregion Ritardo di campionamento


            #region Thresholds

            //Configurazione delle soglie

            float[] thresholds = GetThresholds(values, kmolt, maxPressValue);
            if (thresholds == null)
                return null;

            #endregion Thresholds

            #region ConectionDelay

            uint nBandConnectionDelay = GetNBandConnectionDelay();

            if (!GetOtherBandsConnectionDelay(values, out uint otherBandsConnectionDelay))
                return null;

            #endregion ConectionDelay

            #region Isteresi

            float isteresi = GetIsteresi();

            #endregion Isteresi

            #region Actions

            ushort[] actions = GetActionsArray(values);
            if (actions == null)
                return null;

            #endregion Actions

            #region Pressure delay

            uint pressureDelay = GetPressureDelay();

            #endregion Pressure delay


            PressureChannelParams pressChanParams = new PressureChannelParams();
            pressChanParams.ChannelIdentifier = channelId;
            pressChanParams.NumbOfChannels = numbOfChannels;
            pressChanParams.SetupChannelParams.ChannelConfigWord = channelConfigWord;
            pressChanParams.SetupChannelParams.FullScaleValue = maxPressValue;
            pressChanParams.SetupChannelParams.SamplingSeconds[(int)BandIndex.LL] = samplingSeconds[(int)BandIndex.LL];
            pressChanParams.SetupChannelParams.SamplingSeconds[(int)BandIndex.L] = samplingSeconds[(int)BandIndex.L];
            pressChanParams.SetupChannelParams.SamplingSeconds[(int)BandIndex.N] = samplingSeconds[(int)BandIndex.N];
            pressChanParams.SetupChannelParams.SamplingSeconds[(int)BandIndex.H] = samplingSeconds[(int)BandIndex.H];
            pressChanParams.SetupChannelParams.SamplingSeconds[(int)BandIndex.HH] = samplingSeconds[(int)BandIndex.HH];
            pressChanParams.Thresholds[(int)ThreshodlIndex.LL_L] = thresholds[(int)ThreshodlIndex.LL_L];
            pressChanParams.Thresholds[(int)ThreshodlIndex.L_N] = thresholds[(int)ThreshodlIndex.L_N];
            pressChanParams.Thresholds[(int)ThreshodlIndex.N_H] = thresholds[(int)ThreshodlIndex.N_H];
            pressChanParams.Thresholds[(int)ThreshodlIndex.H_HH] = thresholds[(int)ThreshodlIndex.H_HH];
            pressChanParams.ConnectionDelaies[(int)BandIndex.LL] = otherBandsConnectionDelay;
            pressChanParams.ConnectionDelaies[(int)BandIndex.L] = otherBandsConnectionDelay;
            pressChanParams.ConnectionDelaies[(int)BandIndex.N] = nBandConnectionDelay;
            pressChanParams.ConnectionDelaies[(int)BandIndex.H] = otherBandsConnectionDelay;
            pressChanParams.ConnectionDelaies[(int)BandIndex.HH] = otherBandsConnectionDelay;
            pressChanParams.Isteresi[(int)ThreshodlIndex.LL_L] = isteresi;
            pressChanParams.Isteresi[(int)ThreshodlIndex.L_N] = isteresi;
            pressChanParams.Isteresi[(int)ThreshodlIndex.N_H] = isteresi;
            pressChanParams.Isteresi[(int)ThreshodlIndex.H_HH] = isteresi;

            pressChanParams.SetupChannelEventsParams.EventAction[(int)BandIndex.LL] = actions[(int)BandIndex.LL];
            pressChanParams.SetupChannelEventsParams.EventActionDelay[(int)BandIndex.LL] = pressureDelay;
            pressChanParams.SetupChannelEventsParams.EventAction[(int)BandIndex.L] = actions[(int)BandIndex.L];
            pressChanParams.SetupChannelEventsParams.EventActionDelay[(int)BandIndex.L] = pressureDelay;
            pressChanParams.SetupChannelEventsParams.EventAction[(int)BandIndex.N] = actions[(int)BandIndex.N];
            pressChanParams.SetupChannelEventsParams.EventActionDelay[(int)BandIndex.N] = pressureDelay;
            pressChanParams.SetupChannelEventsParams.EventAction[(int)BandIndex.H] = actions[(int)BandIndex.H];
            pressChanParams.SetupChannelEventsParams.EventActionDelay[(int)BandIndex.H] = pressureDelay;
            pressChanParams.SetupChannelEventsParams.EventAction[(int)BandIndex.HH] = actions[(int)BandIndex.HH];
            pressChanParams.SetupChannelEventsParams.EventActionDelay[(int)BandIndex.HH] = pressureDelay;
            return pressChanParams;
        }

        #region Fullscale

        private bool GetKmolt(ChannelId channelId, ushort numbOfChannels, out float kmolt)
        {
            kmolt = 1;
            try
            {
                kmolt = AusyCmdHelper.GetKmoltForChannel(channelId, numbOfChannels);
                return true;
            }
            catch (Exception ae)
            {
                LoggerManager.Warn($"Error: {ae.Message}");
                return false;
            }
        }

        private bool GetFullScale(string[] values, float kmolt, out float maxPressValue)
        {
            maxPressValue = 0;
            if (!float.TryParse(values[0], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out float cmdMaxPressValue))
            {
                LoggerManager.Warn($"Error: invalid value {values[2]} for channel max pressure");
                return false;
            }


            maxPressValue = cmdMaxPressValue * kmolt;
            LoggerManager.Debug($"Channel max pressure in command: {cmdMaxPressValue} convert for meter: {maxPressValue}");
            return true;
        }

        #endregion Fullscale


        #region Ritardo di campionamento

        private ushort[] GetSamplingSecondsInterval()
        {
            //Configurazione dei ritardi di campionamento. Configuro lo stesso intervallo su tutte le soglie.
            //Attenzione!! L'Ausy impiega un secondo per la composizione del campione, quindi invece di 900 metto 899.
            ushort samplingInterval = 899;
            ushort[] samplingSeconds = new ushort[ChannelParams.NumbOfBands];
            for (int i = 0; i < ChannelParams.NumbOfBands; i++)
            {
                samplingSeconds[i] = samplingInterval;
            }
            return samplingSeconds;
        }
        #endregion Ritardo di campionamento


        #region Thresholds

        private float[] GetThresholds(string[] values, float kmolt, float maxPressValue)
        {
            float tmpThres;
            float lowerLimit;
            float upperLimit;
            float[] thresholds = new float[ChannelParams.NumbOfThresholds];

            for (int i = 0; i < ChannelParams.NumbOfThresholds; i++)
            {
                if (!float.TryParse(values[2 + i], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out tmpThres))
                {
                    LoggerManager.Warn($"Error: invalid value {values[2 + i]} for threshold {(ThreshodlIndex)i}");
                    return null;
                }

                thresholds[i] = tmpThres * kmolt;
                LoggerManager.Debug($"Threshold {(ThreshodlIndex)i} in command: {tmpThres} convert for meter: {thresholds[i]}");


                //Controllo che ogni soglia non sia inferiore alla precedente e non sia superiore al fondoscala impostato
                lowerLimit = i == 0 ? 0 : thresholds[i - 1];
                upperLimit = maxPressValue;
                if (thresholds[i] < lowerLimit || thresholds[i] > upperLimit)
                {
                    LoggerManager.Warn($"Error: invalid value for threshold {(ThreshodlIndex)i}, given value {thresholds[i]}, expected [{lowerLimit}-{upperLimit}]");
                    return null;
                }
            }
            return thresholds;
        }

        #endregion Thresholds


        #region ConectionDelay

        private uint GetNBandConnectionDelay()
        {
            //uint nBandConnectionDelay = 86400; //Ritardo di connessione in fascia normale fisso a 24 ore

            //if (nBandConnectionDelay < 60)
            //{
            //    LoggerManager.Warn($"Error: invalid value for connectionDelay, given value {otherBandsConnectionDelay}, expected >= 60");
            //    return null;
            //}
            return 86400;
        }

        private bool GetOtherBandsConnectionDelay(string[] values, out uint otherBandsConnectionDelay)
        {
            otherBandsConnectionDelay = 3600;
            if (!uint.TryParse(values[1], out otherBandsConnectionDelay))
            {
                LoggerManager.Warn($"Error: invalid value {values[1]} for delay connection");
                return false;
            }

            if (otherBandsConnectionDelay < 3600)
            {
                LoggerManager.Warn($"Error: invalid value for connectionDelay, given value {otherBandsConnectionDelay}, expected >= 3600");
                return false;
            }

            return true;
        }

        #endregion ConectionDelay

        #region Isteresi

        private float GetIsteresi()
        {
            //if (!float.TryParse(values[14], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out float isteresi))
            //{
            //    LoggerManager.Warn($"Error: invalid value {values[14]} for isteresi");
            //    return null;
            //}

            //Uso un valore di default
            return 0;
        }

        #endregion Isteresi


        #region Actions

        //private ushort[] getActionsArray(string[] values)
        //{
        //    ushort[] actions = new ushort[ChannelParams.NumbOfBands];
        //    for (int i = 0; i < ChannelParams.NumbOfBands; i++)
        //    {
        //        if (!ushort.TryParse(values[6 + i], out actions[i]))
        //        {
        //            LoggerManager.Warn($"Error: invalid value {values[6 + i]} for action");
        //            return null;
        //        }

        //        if (actions[i] != 0 && actions[i] != 1)
        //        {
        //            LoggerManager.Warn($"Error: invalid value for action, given value {actions[i]}, expected [0-1]");
        //            return null;
        //        }
        //    }
        //}

        private ushort[] GetActionsArray(string[] values)
        {
            ushort[] actions = new ushort[ChannelParams.NumbOfBands];
            if (!ushort.TryParse(values[6], out actions[(int)BandIndex.LL]))
            {
                LoggerManager.Warn($"Error: invalid value for action, given value {values[6]} expected [0-1]");
                return null;
            }

            if (!ushort.TryParse(values[7], out actions[(int)BandIndex.L]))
            {
                LoggerManager.Warn($"Error: invalid value for action, given value {values[7]} expected [0-1]");
                return null;
            }

            //Non vogliamo che ci sia l'attivazione del modem anche in fascia normale. Metto fisso a zero.
            //Dietro consiglio di Bettaglio mettiamo fisso ad 1.
            actions[(int)BandIndex.N] = 1;

            if (!ushort.TryParse(values[8], out actions[(int)BandIndex.H]))
            {
                LoggerManager.Warn($"Error: invalid value for action, given value {values[8]} expected [0-1]");
                return null;
            }

            if (!ushort.TryParse(values[9], out actions[(int)BandIndex.HH]))
            {
                LoggerManager.Warn($"Error: invalid value for action, given value {values[9]} expected [0-1]");
                return null;
            }
            return actions;
        }

        #endregion Actions

        #region Pressure delay

        private uint GetPressureDelay()
        {
            //if (!uint.TryParse(values[1], out uint pressureDelay))
            //{
            //    LoggerManager.Warn($"Error: invalid value {values[1]} for delay event");
            //    return null;
            //}

            //if (pressureDelay < 0 || pressureDelay > 30)
            //{
            //    LoggerManager.Warn($"Error: invalid value for pressureDelay, given value {pressureDelay}, expected [0-30]");
            //    return null;
            //}

            //Uso valore fisso
            return 15;
        }

        #endregion Pressure delay

        #endregion PressureChannelParamsCheck e metodi accessori

        private bool BufferCheck(byte[] buffer)
        {
            if (buffer == null || buffer.Length == 0)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in creating buffer");
                return false;
            }

            if (buffer.Length % 2 != 0)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Command buffer with an odd number of bytes {buffer.Length}");
                return false;
            }

            return true;
        }

        public class PressureChannelParams : ChannelParams
        {
            public ushort NumbOfChannels { get; set; }
        }

        public class ChannelParams
        {
            public const int NumbOfThresholds = 4;
            public const int NumbOfBands = 5;

            public ChannelParams()
            {
                SetupChannelParams = new SetupChannelParams();
                SetupChannelEventsParams = new SetupChannelEventsParams();
                Thresholds = new float[NumbOfThresholds];
                ConnectionDelaies = new uint[NumbOfBands];
                Isteresi = new float[NumbOfThresholds];
            }

            public SetupChannelParams SetupChannelParams { get; set; }
            public SetupChannelEventsParams SetupChannelEventsParams { get; set; }

            public ChannelId ChannelIdentifier { get; set; }

            public float[] Thresholds { get; set; }
            public uint[] ConnectionDelaies { get; set; }
            public float[] Isteresi { get; set; }
        }

        public class SetupChannelParams
        {
            public SetupChannelParams()
            {
                SamplingSeconds = new ushort[ChannelParams.NumbOfBands];
            }

            public ushort ChannelConfigWord { get; set; }
            public float FullScaleValue { get; set; }
            public ushort[] SamplingSeconds { get; set; }
        }

        public class SetupChannelEventsParams
        {
            public SetupChannelEventsParams()
            {
                EventAction = new ushort[ChannelParams.NumbOfBands];
                EventActionDelay = new uint[ChannelParams.NumbOfBands];
            }

            public ushort[] EventAction { get; set; }
            public uint[] EventActionDelay { get; set; }
        }

        public class GprsConfigParams
        {
            public string smsServerNum { get; set; }
            public string apn { get; set; }
            public string apnUserName { get; set; }
            public string apnPassword { get; set; }
            public string ipAddress { get; set; }
            public ushort port { get; set; }
            public ushort numbOfAttempts { get; set; }
            public ushort logSend { get; set; }
            public ushort firstModbusChannel { get; set; }
            public ushort lastModbusChannel { get; set; }
        }

    }

    public class AusyCmdHelper
    {
        private static ushort[] admittedChannelNumbers = new ushort[] { 1, 2 };

        public static float GetMaxValueForMaxPressureValue(ushort channelNumber, ushort numbOfChannels, out float kmolt)
        {
            //Nella email di Alessandro Bettaglio di giovedì 19/05/2022 17:18 si legge:
            //In configurazione con un canale attivo (terminale di rete) è popolato solo il canale 1, con scala in millibar
            //In configurazione con due canali attivi = canale 1 scala in bar, canale 2 scala in millibar.

            kmolt = 1;
            if ((channelNumber == 1) && (numbOfChannels == 1))
            {
                kmolt = 1000;
                return 70;
            }

            if ((channelNumber == 1) && (numbOfChannels == 2))
            {
                return 10;
            }

            if ((channelNumber == 2) && (numbOfChannels == 2))
            {
                kmolt = 1000;
                return 70;
            }

            return float.MinValue;
        }

        public static float GetKmoltForChannel(ChannelId channelId, ushort numbOfChannels)
        {
            //Nella email di Alessandro Bettaglio di giovedì 19/05/2022 17:18 si legge:
            //In configurazione con un canale attivo (terminale di rete) è popolato solo il canale 1, con scala in millibar
            //In configurazione con due canali attivi = canale 1 scala in bar, canale 2 scala in millibar.

            //Se il numero di canali presenti sull'apparato non è 1 o 2, o se il canale che si sta configurando non è l'1 o il 2
            //lancio una eccezione.
            ushort channelNumber = (ushort)((ushort)channelId + 1);
            if ((!admittedChannelNumbers.Contains(channelNumber)) || (!admittedChannelNumbers.Contains(numbOfChannels)))
                throw new ArgumentException($"Invalid arguments: channelNumber:{channelNumber}, numbOfChannels:{numbOfChannels}");

            //Se sto configurando il primo ed unico canale (channelNumber == numbOfChannels == 1) sono millibar
            //Se sto configurando il canale 2 di un apparato a due canali (channelNumber == numbOfChannels == 2) sono millibar
            if (channelNumber == numbOfChannels)
                return 1000;

            return 1;
        }

        public static ushort GetChannelConfigWord(ChannelId channelId)
        {
            //Nella documentazione si dice che:
            //La word di configurazione pressioni è così costituita:
            //Bit 15-3: Reserved
            //Bit 2: Pt1000 abilitato
            //Bit 1: Pressione 2 abilitato
            //Bit 0: Pressione 1 abilitato
            //Ogni bit indica un'azione da svolgere solo in caso esso sia alto, impostare sempre a 1.
            //Quindi nel caso di canale 1 la Word deve essere 00000000 000000001 ossia 0x0001
            if (channelId == ChannelId.CanalePressione1)
                return 0x0001;

            //Nel caso di canale 1 la Word deve essere 00000000 000000010 ossia 0x0002
            if (channelId == ChannelId.CanalePressione2)
                return 0x0002;

            return ushort.MinValue;
        }

        public static string GetCompletionString(ChannelId channelId, ushort numbOfChannels)
        {
            if ((numbOfChannels == 1) && (channelId == ChannelId.CanalePressione1))
                return "Pd in millibar";

            if ((numbOfChannels == 2) && (channelId == ChannelId.CanalePressione1))
                return "Pu in bar";

            if ((numbOfChannels == 2) && (channelId == ChannelId.CanalePressione2))
                return "Pd in millibar";

            return $"Unknown for {channelId} with {numbOfChannels} channels";
        }

    }

    public class ModbusMap
    {
        public readonly AusyObjectID objectId;

        //Indirizzo base dell'area diminuito dei 40001. 
        //Ad esempio per l'area di setup canali che ha indirizzo 40321 devo scrivere 320 
        public readonly ushort baseRegisterAddress;

        //Lunghezza dell'area in registri
        public readonly ushort areaRegisterLength;

        //L'indirizzo dell'ultimo registro contenuto nell'area
        public readonly ushort lastRegisterAddress;

        private readonly byte[] modbusArea;

        public ModbusMap(AusyObjectID objectId, ushort baseRegisterAddress, ushort areaRegisterLength)
        {
            this.objectId = objectId;

            //Indirizzo base dell'area diminuito dei 40001. 
            //Ad esempio per l'area di setup canali che ha indirizzo 40321 devo scrivere 320 
            this.baseRegisterAddress = baseRegisterAddress;

            //Lunghezza dell'area in registri
            this.areaRegisterLength = areaRegisterLength;

            this.lastRegisterAddress = (ushort)(this.baseRegisterAddress + this.areaRegisterLength - 1);

            modbusArea = new byte[this.areaRegisterLength * 2];
        }

        #region Lettura scrittura ushort

        /// <summary>
        /// Scrittura di un ushort nella mappa modbus all'indirizzo specificato
        /// </summary>
        /// <param name="registerAddress">Indirizzo del registro a cui scrivere il valore. 
        /// Un eventuale offset di 40001 deve essere già stato sottratto</param>
        /// <param name="registerValue">Il valore da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteUshort(ushort registerAddress, ushort registerValue)
        {
            //Prima di tutto vedo se il campo che devo scrivere mi farebbe sforare dalla mappa
            //modbus. Se sfora esco senza fare la scrittura.
            //In questo caso però sto scrivendo un registro. Che nella mappa c'è o non c'è.
            //Il controllo sulla presenza è già stato fatto al momento della scelta della mappa
            //quindi il controllo sulla lunghezza del campo è inutile
            //int fieldRegisterLength = 1;
            //if (registerAddress + fieldRegisterLength > lastRegisterAddress)
            //    return false;

            if (!TryConvertRegAddToByteArrIndex(registerAddress, out int byteArrayIndex))
                return false;

            //int offset = AusyDataManager.WriteValue(modbusArea, byteArrayIndex, registerValue);
            //if (offset == byteArrayIndex)
            //    return false;

            if (!AusyDataManager.WriteValue(modbusArea, ref byteArrayIndex, registerValue))
                return false;

            return true;
        }

        /// <summary>
        /// Lettura di un ushort nella mappa modbus all'indirizzo specificato
        /// </summary>
        /// <param name="registerAddress">Indirizzo del registro a cui scrivere il valore. 
        /// Un eventuale offset di 40001 deve essere già stato sottratto</param>
        /// <param name="usValue">Il valore letto dal registro</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool ReadUshort(ushort registerAddress, out ushort usValue)
        {
            usValue = ushort.MaxValue;

            //Prima di tutto vedo se il campo che devo leggere mi farebbe sforare dalla mappa
            //modbus. Se sfora esco senza fare la lettura.
            //In questo caso però sto leggendo un registro. Che nella mappa c'è o non c'è.
            //Il controllo sulla presenza è già stato fatto al momento della scelta della mappa
            //quindi il controllo sulla lunghezza del campo è inutile
            //int fieldRegisterLength = 1;
            //if (registerAddress + fieldRegisterLength > lastRegisterAddress)
            //    return false;

            if (!TryConvertRegAddToByteArrIndex(registerAddress, out int byteArrayIndex))
                return false;

            //int offset = AusyDataManager.EstraiValore(modbusArea, byteArrayIndex, out ushort usResult);
            //if (offset == byteArrayIndex)
            //    return false;

            if (!AusyDataManager.EstraiValore(modbusArea, ref byteArrayIndex, out ushort usResult))
                return false;


            usValue = usResult;
            return true;
        }

        //public bool BitMaskUpdateUshort(ushort registerAddress, ushort registerBitmaskValue)
        //{
        //    //Leggo il registro
        //    if (!ReadUshort(registerAddress, out ushort usValue))
        //        return false;

        //    //Aggiorno il registro
        //    ushort registerValue = (ushort)(usValue | registerBitmaskValue);

        //    //Scrivo il registro
        //    if (!WriteUshort(registerAddress, registerValue))
        //        return false;

        //    return true;
        //}

        //Questa versione rispetto a quella vecchia risparmia sul calcolo dell'indice
        /// <summary>
        /// Modifica il registro all'indirizzo specificato facendo l'or bit a bit con il valore passato.
        /// L'indirizzo deve essere già diminuito dell'offset 40001.
        /// </summary>
        /// <param name="registerAddress">L'indirizzo del registro che deve essere modificato</param>
        /// <param name="registerBitmaskValue">Il valore con cui fare l'or bit a bit del contenuto del registro</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool BitMaskUpdateUshort(ushort registerAddress, ushort registerBitmaskValue)
        {
            //Prima di tutto vedo se il campo che devo leggere mi farebbe sforare dalla mappa
            //modbus. Se sfora esco senza fare la lettura.
            //In questo caso però sto leggendo un registro. Che nella mappa c'è o non c'è.
            //Il controllo sulla presenza è già stato fatto al momento della scelta della mappa
            //quindi il controllo sulla lunghezza del campo è inutile
            //int fieldRegisterLength = 1;
            //if (registerAddress + fieldRegisterLength > lastRegisterAddress)
            //    return false;

            if (!TryConvertRegAddToByteArrIndex(registerAddress, out int byteArrayIndex))
                return false;

            int origByteArrayIndex = byteArrayIndex;
            if (!AusyDataManager.EstraiValore(modbusArea, ref byteArrayIndex, out ushort usResult))
                return false;


            //Aggiorno il registro
            ushort registerValue = (ushort)(usResult | registerBitmaskValue);


            //Scrivo il registro
            byteArrayIndex = origByteArrayIndex;
            if (!AusyDataManager.WriteValue(modbusArea, ref byteArrayIndex, registerValue))
                return false;

            return true;
        }

        #endregion Lettura scrittura ushort

        #region Lettura scrittura uint

        /// <summary>
        /// Scrittura di un uint nella mappa modbus all'indirizzo specificato
        /// </summary>
        /// <param name="registerAddress">Indirizzo del registro a cui scrivere il valore. 
        /// Un eventuale offset di 40001 deve essere già stato sottratto</param>
        /// <param name="uiValue">Il valore da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteUint(ushort registerAddress, uint uiValue)
        {
            //Prima di tutto vedo se l'uint che devo scrivere entra nella mappa modbus o
            //mi farebbe sforare dalla mappa. Se sfora esco senza fare la scrittura.
            int fieldRegisterLength = 2;
            if (registerAddress + fieldRegisterLength > lastRegisterAddress)
                return false;

            if (!TryConvertRegAddToByteArrIndex(registerAddress, out int byteArrayIndex))
                return false;

            //int offset = AusyDataManager.WriteValue(modbusArea, byteArrayIndex, uiValue);
            //if (offset == byteArrayIndex)
            //    return false;

            if (!AusyDataManager.WriteValue(modbusArea, ref byteArrayIndex, uiValue))
                return false;

            return true;
        }

        #endregion Lettura scrittura uint

        #region Lettura scrittura float

        /// <summary>
        /// Scrittura di un float nella mappa modbus all'indirizzo specificato
        /// </summary>
        /// <param name="registerAddress">Indirizzo del registro a cui scrivere il valore. 
        /// Un eventuale offset di 40001 deve essere già stato sottratto</param>
        /// <param name="floatValue">Il valore da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteFloat(ushort registerAddress, float floatValue)
        {
            //Prima di tutto vedo se il float che devo scrivere entra nella mappa modbus o
            //mi farebbe sforare dalla mappa. Se sfora esco senza fare la scrittura.
            int fieldRegisterLength = 2;
            if (registerAddress + fieldRegisterLength > lastRegisterAddress)
                return false;

            if (!TryConvertRegAddToByteArrIndex(registerAddress, out int byteArrayIndex))
                return false;

            //int offset = AusyDataManager.WriteValue(modbusArea, byteArrayIndex, floatValue);
            //if (offset == byteArrayIndex)
            //    return false;

            if (!AusyDataManager.WriteValue(modbusArea, ref byteArrayIndex, floatValue))
                return false;

            return true;
        }

        #endregion Lettura scrittura float

        #region Scrittura di un array di ushort

        /// <summary>
        /// Scrive un array di ushort nella mappa modbus a partire dall'indirizzo specificato.
        /// L'indirizzo deve essere già diminuito dell'offset 40001.
        /// </summary>
        /// <param name="registerAddress">L'indirizzo a partire dal quale si scrive l'array di ushort</param>
        /// <param name="usArray">L'array di ushort da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteUshortArray(ushort registerAddress, ushort[] usArray)
        {
            //Prima di tutto vedo se l'array che devo scrivere entra nella mappa modbus o
            //mi farebbe sforare dalla mappa. Se sfora esco senza fare la scrittura.
            int fieldRegisterLength = usArray.Length;
            if (registerAddress + fieldRegisterLength > lastRegisterAddress)
                return false;

            if (!TryConvertRegAddToByteArrIndex(registerAddress, out int byteArrayIndex))
                return false;

            //int offset = 0;
            for (int i = 0; i < usArray.Length; i++)
            {

                //offset = AusyDataManager.WriteValue(modbusArea, byteArrayIndex, usArray[i]);
                //if (offset == byteArrayIndex)
                //    return false;
                //byteArrayIndex = offset;

                if (!AusyDataManager.WriteValue(modbusArea, ref byteArrayIndex, usArray[i]))
                    return false;
            }

            return true;
        }

        #endregion Scrittura di un array di ushort

        #region Scrittura di un array di uint

        /// <summary>
        /// Scrive un array di uint nella mappa modbus a partire dall'indirizzo specificato.
        /// L'indirizzo deve essere già diminuito dell'offset 40001.
        /// </summary>
        /// <param name="registerAddress">L'indirizzo a partire dal quale si scrive l'array di uint</param>
        /// <param name="uiArray">L'array di uint da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteUintArray(ushort registerAddress, uint[] uiArray)
        {
            //Prima di tutto vedo se l'array che devo scrivere entra nella mappa modbus o
            //mi farebbe sforare dalla mappa. Se sfora esco senza fare la scrittura.
            int fieldRegisterLength = uiArray.Length * 2;
            if (registerAddress + fieldRegisterLength > lastRegisterAddress)
                return false;

            if (!TryConvertRegAddToByteArrIndex(registerAddress, out int byteArrayIndex))
                return false;

            //int offset = 0;
            for (int i = 0; i < uiArray.Length; i++)
            {

                //offset = AusyDataManager.WriteValue(modbusArea, byteArrayIndex, uiArray[i]);
                //if (offset == byteArrayIndex)
                //    return false;
                //byteArrayIndex = offset;

                if (!AusyDataManager.WriteValue(modbusArea, ref byteArrayIndex, uiArray[i]))
                    return false;
            }

            return true;
        }

        #endregion Scrittura di un array di uint

        #region Scrittura di un array di uint

        /// <summary>
        /// Scrive un array di float nella mappa modbus a partire dall'indirizzo specificato.
        /// L'indirizzo deve essere già diminuito dell'offset 40001.
        /// </summary>
        /// <param name="registerAddress">L'indirizzo a partire dal quale si scrive l'array di float</param>
        /// <param name="floatArray">L'array di float da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteFloatArray(ushort registerAddress, float[] floatArray)
        {
            //Prima di tutto vedo se l'array che devo scrivere entra nella mappa modbus o
            //mi farebbe sforare dalla mappa. Se sfora esco senza fare la scrittura.
            int fieldRegisterLength = floatArray.Length * 2; //Ogni float sono 2 registri
            if (registerAddress + fieldRegisterLength > lastRegisterAddress)
                return false;

            if (!TryConvertRegAddToByteArrIndex(registerAddress, out int byteArrayIndex))
                return false;

            //int offset = 0;
            for (int i = 0; i < floatArray.Length; i++)
            {

                //offset = AusyDataManager.WriteValue(modbusArea, byteArrayIndex, floatArray[i]);
                //if (offset == byteArrayIndex)
                //    return false;
                //byteArrayIndex = offset;

                if (!AusyDataManager.WriteValue(modbusArea, ref byteArrayIndex, floatArray[i]))
                    return false;
            }

            return true;
        }

        #endregion Scrittura di un array di float

        #region Scrittura di un array di records composti da un ushort ed un uint

        /// <summary>
        /// Consente di scrivere dei record composti da un ushort ed un uint.
        /// Comodo in Ausy per la scrittura delle coppie (Azione-Ritardo) nella mappa modbus
        /// del pacchetto "Setup eventi". Consente di minimizzare l'accesso alle mappe modbus.
        /// </summary>
        /// <param name="registerAddress">L'indirizzo a cui fare la scrittura</param>
        /// <param name="usUiRecors">L'array di record</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteUshortUintRecordsArray(ushort registerAddress, (ushort usValue, uint uiValue)[] usUiRecors)
        {
            //Prima di tutto vedo se l'array che devo scrivere entra nella mappa modbus o
            //mi farebbe sforare dalla mappa. Se sfora esco senza fare la scrittura.
            int fieldRegisterLength = usUiRecors.Length * 3;
            if (registerAddress + fieldRegisterLength > lastRegisterAddress)
                return false;

            if (!TryConvertRegAddToByteArrIndex(registerAddress, out int byteArrayIndex))
                return false;

            for (int i = 0; i < usUiRecors.Length; i++)
            {
                if (!AusyDataManager.WriteValue(modbusArea, ref byteArrayIndex, usUiRecors[i].usValue))
                    return false;

                if (!AusyDataManager.WriteValue(modbusArea, ref byteArrayIndex, usUiRecors[i].uiValue))
                    return false;
            }

            return true;
        }

        #endregion Scrittura di un array di records composti da un ushort ed un uint



        //private bool TryConvertHrRegAddToByteArrIndex(ushort registerAddress, out int byteArrayIndex)
        //{
        //    byteArrayIndex = -1;

        //    if (registerAddress < AusyObjectInfo.HRBaseAddress)
        //        return false;

        //    byteArrayIndex = (registerAddress - AusyObjectInfo.HRBaseAddress - baseRegisterAddress) * 2;
        //    return byteArrayIndex >= 0;
        //}

        /// <summary>
        /// Converte l'indirizzo modbus di un registro della mappa nell'indice dell'array di bytes su cui 
        /// è memorizzata la mappa modbus.
        /// L'indirizzo deve essere già diminuito dell'offset 40001.
        /// </summary>
        /// <param name="registerAddress">L'indirizzo del registro già diminuito dell'offset 40001.</param>
        /// <param name="byteArrayIndex">l'indice dell'array di bytes su cui  è memorizzata la mappa modbus</param>
        /// <returns>
        /// <list type="bullet">
        /// <item>
        /// <description>false se l'indirizzo richiesto non è presente nella mappa</description>
        /// </item>
        /// <item>
        /// <description>true in caso di successo</description>
        /// </item>
        /// </list>
        /// </returns>
        private bool TryConvertRegAddToByteArrIndex(ushort registerAddress, out int byteArrayIndex)
        {
            byteArrayIndex = -1;
            if ((registerAddress > lastRegisterAddress) || (registerAddress < baseRegisterAddress))
                return false;

            byteArrayIndex = (registerAddress - baseRegisterAddress) * 2;
            return byteArrayIndex >= 0;
        }

        ///// <summary>
        ///// Converte l'indice dell'array di bytes su cui è memorizzata la mappa modbus nell'indirizzo modbus del registro
        ///// L'indirizzo restituito è già stato diminuito dell'offset 40001.
        ///// </summary>
        ///// <param name="byteArrayIndex">L'indice nell'array di bytes</param>
        ///// <param name="registerAddress">L'indirizzo modbus restituito</param>
        ///// <returns>true in caso di successo, false in caso di fallimento</returns>
        //private bool TryConvertByteArrIndexToRegAdd(int byteArrayIndex, out ushort registerAddress)
        //{
        //    registerAddress = ushort.MaxValue;
        //    if (byteArrayIndex < 0)
        //        return false;

        //    if (byteArrayIndex % 2 != 0)
        //        return false;

        //    registerAddress = (ushort)(baseRegisterAddress + (byteArrayIndex / 2));
        //    return true;
        //}

        ///// <summary>
        ///// Verifica sw a mappa contiene l'indirizzo specificato
        ///// </summary>
        ///// <param name="registerAddress">L'indirizzo da ricercare nella mappa</param>
        ///// <returns></returns>
        //public bool ContainsAddress(ushort registerAddress)
        //{
        //    return (registerAddress >= baseRegisterAddress) && (registerAddress <= lastRegisterAddress);
        //}

        /// <summary>
        /// Legge dalla mappa modbus un certo numero di registri a partire dall'indirizzo specificato.
        /// L'indirizzo deve essere già diminuito dell'offset 40001.
        /// </summary>
        /// <param name="registerAddress">L'indirizzo a partire dal quale si devono leggere i registri</param>
        /// <param name="numbOfRequestedRegisters">Il numero di registri da leggere</param>
        /// <param name="buffer">Il buffer che contiene i registri letti</param>
        /// <returns>
        /// <list type="bullet">
        /// <item>
        /// <description>false se la mappa non contiene tutti registri da leggere</description>
        /// </item>
        /// <item>
        /// <description>true in caso di successo</description>
        /// </item>
        /// </list>
        /// </returns>
        public bool TryGetRegisters(ushort registerAddress, ushort numbOfRequestedRegisters, out byte[] buffer)
        {
            buffer = new byte[numbOfRequestedRegisters * 2];

            //Questo impedisce le letture parziali. 
            //Nel caso in cui arriva una richiesta di lettura che non può essere esaudita i casi sono due: 
            //1) Nella documentazione manca una pate di mappa modbus, e quindi devo contattare Ausy
            //2) Ho implementato male la mappa modbus e siamo di fronte ad un bug da correggere.
            //è bene che questa cosa venga segnalata, pertanto in caso di lettura che non può essere completata
            //si restituisce errore.
            if (registerAddress + numbOfRequestedRegisters - 1 > lastRegisterAddress)
                return false;

            if (!TryConvertRegAddToByteArrIndex(registerAddress, out int byteArrayIndex))
                return false;

            //Calcolo il numero di registri da inviare evitando di sforare la mappa
            ushort numbOfAnsweredRegister = registerAddress + numbOfRequestedRegisters - 1 <= lastRegisterAddress ? numbOfRequestedRegisters : (ushort)(numbOfRequestedRegisters - registerAddress);
            buffer = new byte[numbOfAnsweredRegister * 2];
            Array.Copy(modbusArea, byteArrayIndex, buffer, 0, buffer.Length);
            return true;
        }

        /// <summary>
        /// Esegue il dump della mappa modbus
        /// </summary>
        public void Dump()
        {
            int address = baseRegisterAddress + 40001;
            StringBuilder sb = new StringBuilder();
            sb.Append(System.Environment.NewLine);
            sb.Append($"Ausy object id: {objectId}, Base register address: {address} Area registers length {areaRegisterLength}, Last register address: {lastRegisterAddress + 40001}{System.Environment.NewLine}");

            int index = 0;
            int lineLength = 0;
            byte[] line;
            while (index < modbusArea.Length)
            {
                address = address + lineLength / 2;
                lineLength = Math.Min(10, modbusArea.Length - index);
                line = new byte[lineLength];
                Array.Copy(modbusArea, index, line, 0, lineLength);
                index += lineLength;
                //sb.Append($"{address}: {StringByteHelper.ByteArrayToString(line)}{System.Environment.NewLine}");
                sb.Append($"{address}: {StringByteHelper.ByteArrayToModbusRegisters(line)}{System.Environment.NewLine}");
            }

            LoggerManager.Debug(sb.ToString());
        }
    }


    public class ModbusMapsManager
    {
        private readonly ModbusMap[] maps;

        public ModbusMapsManager()
        {
            maps = new ModbusMap[5];
        }

        /// <summary>
        /// Creaa le mappe necessarie per i comandi di configurazione canali ed ingressi digitali.
        /// Prima di crearle verifica che non siano già sta state crerate in precedenza.
        /// Le mappe create con questo metodo sono le seguenti:
        /// "Setup canali", "Setup Soglie", "Connection delay", "Isteresi" e "Setup eventi"
        /// </summary>
        public void CreateMapsForChannelConfig()
        {
            CreateSetupCanaliArea();
            CreateSetupSoglieArea();
            CreateConnectionDealayArea();
            CreateIsteresiArea();
            CreateSetupEventiArea();
        }


        #region Metodi di creazione delle aree modbus per i comandi

        private void CreateSetupCanaliArea()
        {
            //Area di 50 registri da 40321 a 40345 compresi
            if (maps[0] == null)
                maps[0] = new ModbusMap(AusyObjectID.ChannelSetup, 320, 25);
        }

        private void CreateSetupSoglieArea()
        {
            //Area di 40 registri da 40385 a 40424 compresi
            if (maps[1] == null)
                maps[1] = new ModbusMap(AusyObjectID.Thresholds, 384, 40);
        }

        private void CreateConnectionDealayArea()
        {
            //Area di 50 registri da 40257 a 40306 compresi
            if (maps[2] == null)
                maps[2] = new ModbusMap(AusyObjectID.ConnectionDelay, 256, 50);
        }

        private void CreateIsteresiArea()
        {
            //Area di 24 registri da 40449 a 40472 compresi
            if (maps[3] == null)
                maps[3] = new ModbusMap(AusyObjectID.Isteresi, 448, 24);
        }

        private void CreateSetupEventiArea()
        {
            //Area di 111 registri da 41349 a 41459 compresi
            if (maps[4] == null)
                maps[4] = new ModbusMap(AusyObjectID.SetupEvents, 1348, 111);
        }

        #endregion Metodi di creazione delle aree modbus per i comandi


        #region Metodi di lettura e scrittura dalle mappe

        /// <summary>
        /// Recupera la mappa modbus contenente l'indirizzo specificato.
        /// L'indirizzo deve essere già diminuito dell'offset 40001.
        /// </summary>
        /// <param name="registerAddress">L'indirizzo da ricercare all'interno delle mappe</param>
        /// <param name="currMap"></param>
        /// <returns>true se esiste una mappa contenente l'indirizzo specificato, false in caso contrario</returns>
        private bool GetModbusMap(ushort registerAddress, out ModbusMap currMap)
        {
            currMap = maps.FirstOrDefault(map => (map.baseRegisterAddress <= registerAddress) && (map.lastRegisterAddress >= registerAddress));
            return currMap != null;
        }

        #region Write ushort

        /// <summary>
        /// Scrittura di un ushort nella mappa modbus all'indirizzo associato al campo specificato
        /// </summary>
        /// <param name="fieldId">L'identificativo del campo a cui scrivere il valore</param>
        /// <param name="uiValue">Il valore da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteUshort(AusyFieldID fieldId, ushort registerValue)
        {
            if (!AusyObjectInfo.TryGetLogicalField(fieldId, out AusyLogicalField logicalField))
                return false;

            ushort registerAddress = logicalField.fieldRegisterAddress;
            return WriteUshort(registerAddress, registerValue);
        }

        /// <summary>
        /// Scrittura di un ushort nella mappa modbus all'indirizzo specificato
        /// </summary>
        /// <param name="registerAddress">Indirizzo del registro a cui scrivere il valore. 
        /// Un eventuale offset di 40001 deve essere già stato sottratto</param>
        /// <param name="floatValue">Il valore da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteUshort(ushort registerAddress, ushort registerValue)
        {
            if (!GetModbusMap(registerAddress, out ModbusMap currMap))
                return false;

            return currMap.WriteUshort(registerAddress, registerValue);
        }

        #endregion Write ushort


        #region Read ushort

        /// <summary>
        /// Lettura di un ushort dal campo specificato
        /// </summary>
        /// <param name="fieldId">L'identificativo del campo da leggere</param>
        /// <param name="usValue">Il valore letto dal registro</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool ReadUshort(AusyFieldID fieldId, out ushort usValue)
        {
            usValue = ushort.MaxValue;
            if (!AusyObjectInfo.TryGetLogicalField(fieldId, out AusyLogicalField logicalField))
                return false;

            ushort registerAddress = logicalField.fieldRegisterAddress;
            return ReadUshort(registerAddress, out usValue);
        }

        /// <summary>
        /// Lettura di un ushort nella mappa modbus all'indirizzo specificato
        /// </summary>
        /// <param name="registerAddress">Indirizzo del registro a cui scrivere il valore. 
        /// Un eventuale offset di 40001 deve essere già stato sottratto</param>
        /// <param name="usValue">Il valore letto dal registro</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        private bool ReadUshort(ushort registerAddress, out ushort usValue)
        {
            usValue = ushort.MaxValue;

            if (!GetModbusMap(registerAddress, out ModbusMap currMap))
                return false;

            return currMap.ReadUshort(registerAddress, out usValue);
        }

        #endregion Read ushort


        #region Write uint

        /// <summary>
        /// Scrittura di un uint nella mappa modbus all'indirizzo associato al campo specificato
        /// </summary>
        /// <param name="fieldId">L'identificativo del campo a cui scrivere il valore</param>
        /// <param name="uiValue">Il valore da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteUshort(AusyFieldID fieldId, uint uiValue)
        {
            if (!AusyObjectInfo.TryGetLogicalField(fieldId, out AusyLogicalField logicalField))
                return false;

            ushort registerAddress = logicalField.fieldRegisterAddress;
            return WriteUint(registerAddress, uiValue);
        }

        /// <summary>
        /// Scrittura di un uint nella mappa modbus all'indirizzo specificato
        /// </summary>
        /// <param name="registerAddress">Indirizzo del registro a cui scrivere il valore. 
        /// Un eventuale offset di 40001 deve essere già stato sottratto</param>
        /// <param name="floatValue">Il valore da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteUint(ushort registerAddress, uint uiValue)
        {
            if (!GetModbusMap(registerAddress, out ModbusMap currMap))
                return false;

            return currMap.WriteUint(registerAddress, uiValue);
        }

        #endregion Write uint


        #region Write float

        /// <summary>
        /// Scrittura di un float nella mappa modbus all'indirizzo associato al campo specificato
        /// </summary>
        /// <param name="fieldId">L'identificativo del campo a cui scrivere il valore</param>
        /// <param name="floatValue">Il valore da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteFloat(AusyFieldID fieldId, float floatValue)
        {
            if (!AusyObjectInfo.TryGetRegisterAddress(fieldId, out ushort registerAddress))
                return false;

            return WriteFloat(registerAddress, floatValue);
        }

        /// <summary>
        /// Scrittura di un float nella mappa modbus all'indirizzo specificato
        /// </summary>
        /// <param name="registerAddress">Indirizzo del registro a cui scrivere il valore. 
        /// Un eventuale offset di 40001 deve essere già stato sottratto</param>
        /// <param name="floatValue">Il valore da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteFloat(ushort registerAddress, float floatValue)
        {
            if (!GetModbusMap(registerAddress, out ModbusMap currMap))
                return false;

            return currMap.WriteFloat(registerAddress, floatValue);
        }

        #endregion Write float


        #region Write array of ushort

        /// <summary>
        /// Scrive un array di ushort nella mappa modbus a partire dall'indirizzo associato al campo specificato
        /// </summary>
        /// <param name="fieldId">L'identificativo del campo a partire dal quale si scrive l'array</param>
        /// <param name="usArray">L'array di ushort da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteUshortArray(AusyFieldID fieldId, ushort[] usArray)
        {
            if (!AusyObjectInfo.TryGetRegisterAddress(fieldId, out ushort registerAddress))
                return false;

            if (!GetModbusMap(registerAddress, out ModbusMap currMap))
                return false;

            return currMap.WriteUshortArray(registerAddress, usArray);
        }

        #endregion Write array of ushort

        #region Write array of uint

        /// <summary>
        /// Scrive un array di uint nella mappa modbus a partire dall'indirizzo associato al campo specificato
        /// </summary>
        /// <param name="fieldId">L'identificativo del campo a partire dal quale si scrive l'array</param>
        /// <param name="uiArray">L'array di uint da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteUintArray(AusyFieldID fieldId, uint[] uiArray)
        {
            if (!AusyObjectInfo.TryGetRegisterAddress(fieldId, out ushort registerAddress))
                return false;

            if (!GetModbusMap(registerAddress, out ModbusMap currMap))
                return false;

            return currMap.WriteUintArray(registerAddress, uiArray);
        }

        #endregion Write array of uint

        #region Write array of float

        /// <summary>
        /// Scrive un array di float nella mappa modbus a partire dall'indirizzo associato al campo specificato
        /// </summary>
        /// <param name="fieldId">L'identificativo del campo a partire dal quale si scrive l'array</param>
        /// <param name="fieldId">L'array di float da scrivere</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteFloatArray(AusyFieldID fieldId, float[] floatArray)
        {
            if (!AusyObjectInfo.TryGetRegisterAddress(fieldId, out ushort registerAddress))
                return false;

            if (!GetModbusMap(registerAddress, out ModbusMap currMap))
                return false;

            return currMap.WriteFloatArray(registerAddress, floatArray);
        }

        #endregion Write array of float


        #region Write array of records composed by an ushort and an uint

        /// <summary>
        /// Consente di scrivere dei record composti da un ushort ed un uint.
        /// Comodo in Ausy per la scrittura delle coppie (Azione-Ritardo) nella mappa modbus
        /// del pacchetto "Setup eventi". Consente di minimizzare l'accesso alle mappe modbus.
        /// </summary>
        /// <param name="fieldId">L'identificativo del campo a partire dal quale si inizia la scrittura</param>
        /// <param name="usUiRecors">L'array di records</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool WriteUshortUintRecordsArray(AusyFieldID fieldId, (ushort usValue, uint uiValue)[] usUiRecors)
        {
            if (!AusyObjectInfo.TryGetRegisterAddress(fieldId, out ushort registerAddress))
                return false;

            if (!GetModbusMap(registerAddress, out ModbusMap currMap))
                return false;

            return currMap.WriteUshortUintRecordsArray(registerAddress, usUiRecors);
        }

        #endregion Write array of records composed by an ushort and an uint


        #region Update bitmask

        /// <summary>
        /// Modifica il campo specificato facendo l'or bit a bit con il valore passato.
        /// </summary>
        /// <param name="fieldId">L'identificativo del campo da aggiornare</param>
        /// <param name="registerBitmaskValue">Il valore con cui fare l'or bit a bit del contenuto del campo</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        public bool BitMaskUpdateUshort(AusyFieldID fieldId, ushort registerBitmaskValue)
        {
            if (!AusyObjectInfo.TryGetRegisterAddress(fieldId, out ushort registerAddress))
                return false;

            return BitMaskUpdateUshort(registerAddress, registerBitmaskValue);
        }

        /// <summary>
        /// Modifica il registro all'indirizzo specificato facendo l'or bit a bit con il valore passato.
        /// </summary>
        /// <param name="registerAddress">L'indirizzo del registro che deve essere modificato</param>
        /// <param name="registerBitmaskValue">Il valore con cui fare l'or bit a bit del contenuto del registro</param>
        /// <returns>true in caso di successo, false in caso di fallimento</returns>
        private bool BitMaskUpdateUshort(ushort registerAddress, ushort registerBitmaskValue)
        {
            if (!GetModbusMap(registerAddress, out ModbusMap currMap))
                return false;

            //Indirizzo della documentazione diminuito di 40001
            return currMap.BitMaskUpdateUshort(registerAddress, registerBitmaskValue);
        }

        #endregion Update bitmask

        #endregion Metodi di lettura e scrittura dalle mappe

        /// <summary>
        /// Legge dalla mappa modbus un certo numero di registri a pertire dal campo specificato
        /// </summary>
        /// <param name="ausyObjectID">Il campo a partire dal quale si leggono i registri</param>
        /// <param name="numbOfRequestedRegisters">Il numero di registri da leggere</param>
        /// <param name="buffer">Il buffer che contiene i registri letti</param>
        /// <returns>
        /// <list type="bullet">
        /// <item>
        /// <description>false se la mappa non contiene tutti registri da leggere</description>
        /// </item>
        /// <item>
        /// <description>true in caso di successo</description>
        /// </item>
        /// </list>
        /// </returns>
        public bool TryGetRegisters(AusyObjectID ausyObjectID, ushort numbOfRequestedRegisters, out byte[] buffer)
        {
            buffer = new byte[numbOfRequestedRegisters * 2];
            if (!AusyObjectInfo.TryGetLogicalObject(ausyObjectID, out AusyLogicalObject logicalObject))
                return false;

            ushort registerAddress = logicalObject.fieldRegisterAddress;

            //Qui recupero la mappa dall'indirizzo, potrei anche recuperarla dall'oggetto, ma
            //è molto meglio recuperarla dall'indirizzo.
            //L'oggetto indica l'indirizzo del primo registro ndella mappa, quindi, se il meter fa una richiesta di lettura
            //al primo indirizzo della mappa posso utilizzare la richerca per oggetto.
            //La ricerca per indirizzo è più generica: trova la mappa che contiena l'indirizzo specificato, quindi funziona
            //anche se il meter fa una richiesta ad un indirizzo della mappa che non è relativo al primo registro.
            //Per questo conviene sempre utilizzare la ricerca per indirizzo.
            //
            //In fin dei conti l'oggetto nella mappa non serve se non per capire, in fase di debug
            //a quale si fa riferimento. 
            if (!GetModbusMap(registerAddress, out ModbusMap currMap))
                return false;

            //Si restituisce false se la mappa non contiene tutti registri da leggere.
            if (!currMap.TryGetRegisters(registerAddress, numbOfRequestedRegisters, out byte[] tmpBuffer))
                return false;

            buffer = tmpBuffer;
            return true;
        }

        /// <summary>
        /// Esegue il dump della mappa modbus specificata dall'identificativo dell'oggetto
        /// </summary>
        /// <param name="ausyObjectID">L'identificativo dell'oggetto che consente di individuare la mappa</param>
        public void ModbusMapDump(AusyObjectID ausyObjectID)
        {
            if (!AusyObjectInfo.TryGetRegisterAddress(ausyObjectID, out ushort registerAddress))
            {
                LoggerManager.Warn($"Map for object {ausyObjectID} not found");
                return;
            }

            if (!GetModbusMap(registerAddress, out ModbusMap currMap))
            {
                LoggerManager.Warn($"Map for address {registerAddress} not found");
                return;
            }

            currMap.Dump();
        }
    }


    public enum BandIndex
    {
        LL = 0,
        L = 1,
        N = 2,
        H = 3,
        HH = 4
    }

    public enum ThreshodlIndex
    {
        LL_L = 0,
        L_N = 1,
        N_H = 2,
        H_HH = 3,
    }

    public enum ChannelId
    {
        CanalePressione1 = 0,
        CanalePressione2 = 1,
        CanaleTemperatura = 2,
        IngressoDIN_D1_HF1 = 3,
        IngressoDIN_D2_HF2 = 4,
        IngressoDIN_N1 = 5,
        IngressoDIN_N2 = 6,
        IngressoDIN_D1 = 7,
        IngressoDIN_D2 = 8,
    }

    public class AusyCommand : BaseCommandFromMDM
    {
        public Guid Ticket { get; set; }

        public List<AusyCommandPacket> ausyCmdPackets { get; set; }
        public List<CommandWordMask> commandWordMasks { get; set; }

        public AusyCommand(List<AusyCommandPacket> ausyCmdPackets, List<CommandWordMask> commandWordMasks)
        {
            this.ausyCmdPackets = ausyCmdPackets;
            this.commandWordMasks = commandWordMasks;
        }
    }

    public class AusyCommandPacket
    {
        public readonly AusyObjectID objectID;
        public byte[] modbusBytes;
        public bool sentToDevice { get; set; }

        public AusyCommandPacket(AusyObjectID objectID, byte[] modbusBytes)
        {
            this.objectID = objectID;
            this.modbusBytes = modbusBytes;
            sentToDevice = false;
        }

        public AusyCommandPacket(AusyObjectID objectID)
        {
            this.objectID = objectID;
            sentToDevice = false;
        }
    }

    public class AusyCommandRecord
    {
        public readonly AusyCommandPacket ausyCommandPacket;
        public readonly CommandWordMask commandWordMask;

        public AusyCommandRecord(AusyCommandPacket ausyCommandPacket, CommandWordMask commandWordMask)
        {
            this.ausyCommandPacket = ausyCommandPacket;
            this.commandWordMask = commandWordMask;
        }
    }
}
