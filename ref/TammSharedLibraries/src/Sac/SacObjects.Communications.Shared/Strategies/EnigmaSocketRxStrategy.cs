#define disableAllTheOthers
using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using Tsm.TShield;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.Strategies
{
    public class EnigmaSocketRxStrategy : BaseStrategy
    {
        protected EnigmaSocketProtocol protocol
        {
            get { return ((EnigmaSocketProtocol)baseProtocol); }
        }

        public EnigmaDataManager enigmaDataManager;
        public EnigmaDeviceType deviceType;

        public TimeZoneHelper.Zone remoteZoneCode;
        public TimeZoneHelper.Zone deviceZoneCode;

        public EnigmaSocketRxStrategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            deviceZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ; //Solo per il Next
            BaseDataMan = null;
            enigmaDataManager = new EnigmaDataManager(anagrafica.OFGC, remoteZoneCode, remoteZoneCode);
            deviceType = EnigmaDeviceType.NXT;
        }


        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            //Qui non posso creare una nuova StrategyResult perchè l'ho già creata nel protocollo
            //per estrarre i dati della anagrafica
            if (protocol.sResult == null)
                return null;

            IStrategyResult sr = protocol.sResult;
            //Lasciando questa istruzione, nel caso in cui si vada a salvare la strategyResult di un apparato
            //non censito l'IDTLT, è uguale all'IDTLT impostato nella anagrafica di default, ossia l'indirizzo 
            //IP da cui arriva la chiamata. Secondo richiesta di Alberto.
            sr.IDTLT = anagrafica.IDTLT;
            //In realtà non sarebbe necessario impostare qui il communication mode con il valore che viene dal SessionManager.
            //Per Drone e Next la strategyResult viene creata nel protocollo socket perchè è necessario salvare le informazioni 
            //che vengono raccolte nella identification. Il communication mode viene impostato nel protocollo Socket direttamente
            //a primary.
            sr.CommMode = communicationMode;
            if (deviceType != ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).deviceType)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Device type mismatch: known device type is {deviceType} and device type from device is {((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).deviceType}");
            }
            try
            {
                sr.InternalInfo = new EnigmaExtraInfo();
                ((EnigmaExtraInfo)sr.InternalInfo).OfgSpan = new TimeSpan(anagrafica.OFGC, 0, 0);
                ((EnigmaExtraInfo)sr.InternalInfo).RemoteZoneByte = (byte)remoteZoneCode;
                ((EnigmaExtraInfo)sr.InternalInfo).DeviceZoneByte = (byte)deviceZoneCode;

                //Utilizzo il campo ADDR della anagrafica per leggere l'ultima diagnostica scaricata per il dispositivo.
                //La vecchia diagnostica mi sarà necessaria nella generazione degli eventi sulla base della diagnostica 
                //letta nella chiamata corrente. 
                ushort oldDiag = 0;
                if (string.IsNullOrEmpty(anagrafica.ADDR))
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} Missing value for old diagnostic word. Event generation will start from clean diagnostic word");
                }
                else if (!ushort.TryParse(anagrafica.ADDR, out oldDiag))
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} Invalid value {anagrafica.ADDR} for old diagnostic word. Event generation will start from clean diagnostic word");
                }
                sr.InternalInfo.DiagnosticaRidotta = oldDiag;

                //Richiedo la diagnostica per ottenere lo stato dell'apparato. Mi serve per decidere se chiedere la cartolina.
                if (!AskForEnigmaStruct(EnigmaStructID.Diagnostic, sr))
                    return null;

                if (!sr.CurrentDeviceConfiguration.DeviceStatus.HasValue)
                    return null;

                if ((anagrafica.KPDR == "DEFAULT") || (sr.CurrentDeviceConfiguration.DeviceStatus == 0))
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} Device status: {sr.CurrentDeviceConfiguration.DeviceStatus}");
                    ExecuteEnrollment(sr);
                    return sr;
                }

                LoggerManager.Debug($"ID {sr.IDTLT} Starting strategy");

                ClockHandler clock = CreateClockHandler();
                ((ClockHandlerEnigma)clock).currentStrategyResult = sr;
                clock.AdjustClock(sr, ClockHandler.AdjustPolicy.IfNeededLimited, true);

                //Lettura dei log giornalieri
                AskForDailyLog(sr);

                CommandsFromMDM<EnigmaCmdData> currCmdDecoder = CreateCommandDecoder();
                SendCommands(sr, currCmdDecoder);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Exception: {ex.Message}", ex);
                sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
            }
            return sr;
        }

        public void ExecuteEnrollment(IStrategyResult sr)
        {
            //Aggiorno il clock
            LoggerManager.Debug($"ID {sr.IDTLT} Clock set");
            ClockHandler clock = CreateClockHandler();
            ((ClockHandlerEnigma)clock).currentStrategyResult = sr;
            if (!clock.SetClock())
            {
                //Se non riesco ad aggiornare il clock vado avanti lo stesso.
                //Non metto NACK alla cartolina.
                LoggerManager.Error("Warning: clock not set");
            }

            //Metto il device in stato normale. Solo se non lo è già! 
            //STATO:   0 -> da configurare,    1 -> normale,   2 -> maintenance,   3 -> fault
            BUSINESS_CARD_ANSWER answer = BUSINESS_CARD_ANSWER.ACK;
            if (sr.CurrentDeviceConfiguration.DeviceStatus == 0)
            {
                //Qui devo fare un cambio di stato: funzione Exec struttura 0x21
                LoggerManager.Debug($"ID {sr.IDTLT} Status change to configured");
                ActionChangeStatus acs = (ActionChangeStatus)EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.ActionChangeStatus, deviceType);
                acs.SetValue(EnigmaObject.NewDeviceStatus, 0, (byte)EnigmaDeviceStatus.Normal); //0  da configurare, 1 normale, 2 maintenance, 3 fault
                if (!ExecEnigmaAction(acs))
                {
                    LoggerManager.Error("Error in changing device status");
                    answer = BUSINESS_CARD_ANSWER.NACK;
                }
            }

            LoggerManager.Debug($"ID {sr.IDTLT} Ask for SyncroStruct");
            if (!AskForEnigmaStruct(EnigmaStructID.SyncroStruct, sr))
                return;

            //Tutti questi dati aggiuntivi sono necessari affinchè la cartolina sia correttamente processata
            sr.BusinessCard.ReceivingMode = BusinessCardCommMode.GPRS;
            sr.BusinessCard.FirmwareVersion = sr.MeterInfo.VF;
            sr.BusinessCard.TelephoneNumber = string.Empty; //OPE08 file TCS test fase 2_20171207.xlsx

            //Aggiorno l'answer con il risultato del cambio di stato. 
            //Prima, quando il cambio di stato era successivo alla richiesta di cartolina aggiornavo il campo answer in base al 
            //risultato del comando di cambio di stato. Faccio lo stesso anche adesso che il cambio di stato viene prima della
            //richiesta della cartolina
            sr.BusinessCard.DEV_ANSWER = answer;

            LoggerManager.Debug($"ID {sr.IDTLT} Ask for Modem configuration"); //Per recuperare il numero di telefono
            if (!AskForEnigmaStruct(EnigmaStructID.ConfigModemStart, sr))
                return;

            sr.BusinessCard.TelephoneNumber = sr.CurrentDeviceConfiguration.SimData.TelephoneNumber;
        }


        public virtual bool ReadMissionsOnCmd(IStrategyResult sr, DateTime dtStart, DateTime dtEnd, MissionType missionType)
        {
            if (!ReadPreliminaryMissionInfo(sr, dtStart, dtEnd, missionType))
                return false;

            return (AskForMissionsLogs(sr, dtStart, dtEnd, missionType));
        }

        protected bool ReadPreliminaryMissionInfo(IStrategyResult sr, DateTime dtStart, DateTime dtEnd, MissionType missionType)
        {
            IEnumerable<EnigmaStructID> configStructures;
            IEnumerable<EnigmaStructID> summaryStructures;

            //Carico le liste delle strutture da leggere
            PreliminaryMissionInfoStructstoAsk(sr, missionType, out configStructures, out summaryStructures);

            //Leggo le configurazioni delle missioni
            foreach (EnigmaStructID structId in configStructures)
            {
                LoggerManager.Info($"ID {sr.IDTLT} Searching active missions: asking for structure: {structId} -- 0x{(byte)structId:x2}");
                if (!AskForEnigmaStruct(structId, sr))
                    return false;
            }

            int channel;
            if (missionType == MissionType.Continuous)
            {
                foreach (EnigmaStructID structId in summaryStructures)
                {
                    channel = structId - EnigmaStructID.LogContChannel1Summary + 1;
                    LoggerManager.Info($"ID {sr.IDTLT} Continuous log summaries: asking for channel {channel} summary: {structId} -- 0x{(byte)structId:x2}");
                    //if (!AskForContLogSummary((byte)channel, dtStart, dtEnd, sr))
                    if (!AskForContLogSummary(structId, dtStart, dtEnd, sr))
                        return false;
                }

                foreach (ushort sector in (sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).NxtContLogSectors)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} Found continuous log records in sector {sector}");
                }
            }

            if (missionType == MissionType.Statistic)
            {
                foreach (EnigmaStructID structId in summaryStructures)
                {
                    channel = structId - EnigmaStructID.LogStatChannel1Summary + 1;
                    LoggerManager.Info($"ID {sr.IDTLT} Statistic log summaries: asking for channel {channel} summary: {structId} -- 0x{(byte)structId:x2}");
                    //if (!AskForStatLogSummary((byte)channel, dtStart, dtEnd, sr))
                    if (!AskForStatLogSummary(structId, dtStart, dtEnd, sr))
                        return false;
                }

                foreach (ushort sector in (sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).NxtStatLogSectors)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} Found statistic log records in sector {sector}");
                }
            }

            return true;
        }

        private void PreliminaryMissionInfoStructstoAsk(IStrategyResult sr, MissionType missionType, out IEnumerable<EnigmaStructID> configStructures, out IEnumerable<EnigmaStructID> summaryStructures)
        {
            List<EnigmaStructID> configStructs = new List<EnigmaStructID>();
            List<EnigmaStructID> summaryStructs = new List<EnigmaStructID>();
            DumpMissionStatus(sr);

            if ((sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).MissionsState != null)
            {
                MissionStatus currChannelStatus;
                for (byte i = 0; i < (sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).MissionsState.x.Length; i++)
                {
                    currChannelStatus = (MissionStatus)(sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).MissionsState.x[i];
                    if (missionType == MissionType.Continuous)
                    {
                        if ((currChannelStatus.HasFlag(MissionStatus.LogContClosed)) || (currChannelStatus.HasFlag(MissionStatus.LogContRunning)) || (currChannelStatus.HasFlag(MissionStatus.LogContPageReady)))
                        {
                            byte bStructId = (byte)(((byte)EnigmaStructID.LogContChannel1Summary) + i);
                            if (Enum.IsDefined(typeof(EnigmaStructID), bStructId))
                            {
                                LoggerManager.Debug($"ID {sr.IDTLT} Adding struct {((EnigmaStructID)bStructId)} to get preliminary Info");
                                summaryStructs.Add((EnigmaStructID)bStructId);
                            }

                            //Attenzione!! per il NEXT non devo richiedere la configurazione dei log quando leggo un log continuo.
                            //Riesco a ricavare tutte le informazioni dalla trama
                            //bStructId = (byte)(((byte)EnigmaStructID.MissionsLogEContGroup1) + (byte)(i / 4));
                            //if (Enum.IsDefined(typeof(EnigmaStructID), bStructId))
                            //{
                            //    LoggerManager.Debug("ID {0} Adding struct {1} to get preliminary Info", anagrafica.IDTLT, ((EnigmaStructID)bStructId).ToString());
                            //    configStructures.Add((EnigmaStructID)bStructId);
                            //}
                        }
                    }
                    if (missionType == MissionType.Statistic)
                    {
                        if ((currChannelStatus.HasFlag(MissionStatus.LogStatClosed)) || (currChannelStatus.HasFlag(MissionStatus.LogStatRunning)) || (currChannelStatus.HasFlag(MissionStatus.LogStatPageReady)))
                        {
                            byte bStructId = (byte)(((byte)EnigmaStructID.LogStatChannel1Summary) + i);
                            if (Enum.IsDefined(typeof(EnigmaStructID), bStructId))
                            {
                                LoggerManager.Debug($"ID {anagrafica.IDTLT} Adding struct {(EnigmaStructID)bStructId} to get preliminary Info");
                                summaryStructs.Add((EnigmaStructID)bStructId);
                            }

                            bStructId = (byte)(((byte)EnigmaStructID.MissionsLogEStatGroup1) + (byte)(i / 4));
                            if (Enum.IsDefined(typeof(EnigmaStructID), bStructId))
                            {
                                LoggerManager.Debug($"ID {anagrafica.IDTLT} Adding struct {(EnigmaStructID)bStructId} to get preliminary Info");
                                configStructs.Add((EnigmaStructID)bStructId);
                            }
                        }
                    }
                }
            }
            summaryStructures = summaryStructs.Distinct();
            configStructures = configStructs.Distinct();
        }


        private void DumpMissionStatus(IStrategyResult sr)
        {
            // Esempio A2 = 10100010  
            //              ||||||||_  Non usato
            //              |||||||__  Abilitato al log su questo canale
            //              ||||||___  Missione di registrazione di log esteso continuo sul canale con almeno una pagina nuova di log non inviata su nessuna seriale
            //              |||||_____ Missione di registrazione di log esteso continuo conclusa sul canale
            //              ||||______ Missione di registrazione di log esteso continuo in corso sul canale
            //              |||_______ Missione di registrazione di log esteso statistico sul canale con almeno una pagina nuova di log non inviata su nessuna seriale
            //              ||________ Missione di registrazione di log esteso statistico conclusa sul canale
            //              |_________ Missione di registrazione di log esteso statistico in corso sul canale


            for (int channel = 0; channel < 12; channel++)
            {
                byte channelStatus = (sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).MissionsState.x[channel];
                //Stampo lo stato del canale solo se è diversi da 0
                if ((MissionStatus)channelStatus != 0)
                {
                    int mask = 1;
                    string flags = string.Empty;
                    for (int i = 0; i < 8; i++)
                    {
                        if ((channelStatus & mask) > 0)
                        {
                            flags = flags + ((MissionStatus)mask).ToString() + "-";
                        }
                        mask = mask << 1;
                    }
                    if (!string.IsNullOrEmpty(flags))
                        flags = flags.Substring(0, flags.Length - 1);
                    LoggerManager.Info($"ID {anagrafica.IDTLT} Channel {channel + 1}: status {channelStatus}: {flags}");
                }
            }
        }


        public bool AskForDailyLog(IStrategyResult sr)
        {
            //Secondo la nuova politica, quando mi chiama un apparato in stato non configurato devo chiedere la cartolina, rimettere
            //l'orario e passarlo in stato configurato. Quindi, quando arrivo qui il device è sicuramente in stato configurato. 

            DateTime DataInizioLog = GetTimestampToBeginLogRequest(OutType.Canale1);
            DateTime DataFineLog = DateTime.Now.Date; //Data di fine: la mezzanotte di oggi (ieri sera)
            //Se il device chiama dopo che l'operatore ha processato la cartolina ma prima che il SACService abbia aggiornato il PDRStore
            //il device non è presente nel PDRStore, ma viene identificato lo stesso perchè, grazie metodo sacServiceControlAnagraficaLookup
            //viene trovato nell'MDM. In tal caso però non è ancora presente nella TraceMeasureLastTime perciò la DataInizioLog viene impostata
            //a DTI.
            //DataFineLog invece resta impostata a "ieri sera" perciò in tal caso accade che DataInizioLog è alla mezzanotte di ieri, ma anche
            //DataFineLog è alla mezzanotte di ieri. Quindi l'istante di inizio e fine richiesta coincidono. La richiesta è destinata a fallire,
            //e anche se non fallisce di sicuro non porta dati. Non devo fare la richiesta.
            //Per tale motivo aggiungo il seguente controllo.
            if (DateTime.Compare(DataInizioLog, DataFineLog) >= 0)
                return true;

            LoggerManager.Debug($"ID {sr.IDTLT} Asking daily log from {DataInizioLog} to {DataFineLog}");
            return AskForDailyLog(3, DataInizioLog, DataFineLog, sr);
        }

        //Usato per la richiesta su comando
        public virtual bool AskForMissionsLogs(IStrategyResult sr, DateTime dtStart, DateTime dtEnd, MissionType missionType)
        {
            if ((sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).MissionsState != null)
            {
                MissionStatus currChannelStatus;
                DateTime dateStart = dtStart;
                DateTime dateEnd = dtEnd;
                for (int i = 0; i < (sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).MissionsState.x.Length; i++)
                {
                    currChannelStatus = (MissionStatus)(sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).MissionsState.x[i];
                    if (missionType == MissionType.Continuous)
                    {
                        if ((currChannelStatus.HasFlag(MissionStatus.LogContClosed)) || (currChannelStatus.HasFlag(MissionStatus.LogContRunning)) || (currChannelStatus.HasFlag(MissionStatus.LogContPageReady)))
                        {
                            //Qui potrei verificare il risultato della chiamata e restituire false, ma bloccherei la lettura dei canali successivi
                            if (!AskForContLog((byte)(i + 1), dateStart, dateEnd, sr))
                            {
                                //return false;
                            }
                        }
                    }
                    if (missionType == MissionType.Statistic)
                    {
                        if ((currChannelStatus.HasFlag(MissionStatus.LogStatClosed)) || (currChannelStatus.HasFlag(MissionStatus.LogStatRunning)) || (currChannelStatus.HasFlag(MissionStatus.LogStatPageReady)))
                        {
                            //Qui potrei verificare il risultato della chiamata e restituire false, ma bloccherei la lettura dei canali successivi
                            if (!AskForStatLog((byte)(i + 1), dateStart, dateEnd, sr))
                            {
                                //return false;
                            }
                        }
                    }
                }
            }
            return true;
        }

        protected virtual ClockHandler CreateClockHandler()
        {
            return new ClockHandlerEnigma(this);
        }

        protected virtual CommandsFromMDM<EnigmaCmdData> CreateCommandDecoder()
        {
            return new NXTCommandsFromMDM(this);
        }


        public override void End()
        {
            protocol.EndSession(false);
        }

        public override void OffLineExecute(IStrategyResult sr)
        {
            if (sr.SamplesList.Any())
            {
                // Da verificare
                StrategyHelper.UpdateTmLastTimeWithSamples(anagrafica, sr, true);
            }

            //Nel punto in cui estraggo la CTC non ho accesso alla anagrafica e a KPDR
            //Devo aggiungerlo in post process
            if (sr.CTCList.Count > 0)
            {
                UpdateCtc(sr.CTCList);
            }

            EnigmaDumper ed = EnigmaDumper.GetDumper(((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).deviceType);
            if (ed != null)
            {
                ed.PrintChannelsConf(sr);
                ed.PrintMissionsConf(sr);
                ed.DumpMissionsLogs(sr);
            }

            if (string.IsNullOrEmpty(sr.AUX))
                anagrafica.Parameters.parameters.AUX = sr.AUX;
        }

        //Nel punto in cui estraggo la CTC non ho accesso alla anagrafica e a KPDR
        //Devo aggiungerlo in post process
        private void UpdateCtc(IEnumerable<CTC> ctcList)
        {
            foreach (CTC ctc in ctcList)
                ctc.KPDR = anagrafica.KPDR;
        }

        private DateTime GetTimestampToBeginLogRequest(OutType physicalQuantity)
        {
            //DateTime DataInizioLog = TraceMeasuresLastTime.Instance.GetLastTimestampReadFromLog(anagrafica.KPDR, physicalQuantity);
            DateTime DataInizioLog = anagrafica.Parameters.GetLastTimestampReadFromLog(physicalQuantity);

            if (DataInizioLog < anagrafica.DTI)
                return anagrafica.DTI;  //Per esplicita richiesta di Fiorentini devo chiedere da DTI

            //In TraceMeasureLastTime c'è l'ultimo giorno letto, io devo chiedere a partire dal successivo.
            //Tuttavia, è possibile che il log giornaliero non parta dalla mezzanotte: potrebbe esserci stato un comando di configurazione canale 
            //che causa la chiusura della pagina log corrente e l'apertura di una nuova. Quindi la nuova pagina potrebbe partire da un orario  
            //diverso dalla mezzanotte. Quando poi vado a recuperare dalla traceMeasureLastTime reupero un orario che è diverso dalla mezzanotte. 
            //Se faccio addDays(1) avrò come data di partenza un orario diverso dalla mezzanotte, il Drone mi risponde con il primo log disponibile
            //successivo all'orario di inizio richiesta e quindi salto un giorno.
            //Per ovviare a tutto questo meto "Date" nella riga sottostante.
            return DataInizioLog.Date.AddDays(1);
        }


        public bool AskForEnigmaObject(EnigmaObject enigmaObject, byte channel, IStrategyResult sr)
        {
            return protocol.AskForEnigmaObject(enigmaObject, channel, sr);
        }

        public bool AskForEnigmaStruct(EnigmaStructID enigmaStructId, IStrategyResult sr)
        {
            return protocol.AskForEnigmaStruct(enigmaStructId, sr);
        }

        private bool AskForDailyLog(byte requestMode, DateTime startDate, DateTime endDate, IStrategyResult sr)
        {
            return protocol.AskForDailyLog(requestMode, startDate, endDate, sr);
        }

        private bool AskForStatLog(byte channel, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        {
            return protocol.AskForStatLog(channel, startDate, endDate, sr);
        }

        private bool AskForContLog(byte channel, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        {
            return protocol.AskForContLog(channel, startDate, endDate, sr);
        }

        //private bool AskForStatLogSummary(byte channel, DateTime? startDate, DateTime? endDate, StrategyResult sr)
        //{
        //    return protocol.AskForStatLogSummary(channel, startDate, endDate, sr);
        //}

        private bool AskForStatLogSummary(EnigmaStructID strutcID, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        {
            return protocol.AskForStatLogSummary(strutcID, startDate, endDate, sr);
        }

        //private bool AskForContLogSummary(byte channel, DateTime? startDate, DateTime? endDate, StrategyResult sr)
        //{
        //    return protocol.AskForContLogSummary(channel, startDate, endDate, sr);
        //}

        private bool AskForContLogSummary(EnigmaStructID strutcID, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        {
            return protocol.AskForContLogSummary(strutcID, startDate, endDate, sr);
        }


        protected bool WriteEnigmaStructure(EnigmaStructure es, IStrategyResult sr)
        {
            return protocol.WriteEnigmaStructure(es, sr);
        }

        protected bool ExecEnigmaAction(EnigmaStructure es, IStrategyResult sr)
        {
            return protocol.ExecEnigmaAction(es, sr);
        }

        public bool ExecEnigmaAction(EnigmaStructure es)
        {
            return protocol.ExecEnigmaAction(es, SacApplication.Current.CreateStrategyResult());
        }

        public bool ExecUploadFirmwareAction(EnigmaStructure es, IStrategyResult sr)
        {
            return protocol.ExecUploadFirmwareAction(es, sr);
        }

        public override void Terminate()
        {
            throw new NotImplementedException();
        }


        protected bool SendCommands(IStrategyResult sr, CommandsFromMDM<EnigmaCmdData> CommandEncoder)
        {
            bool bAllDone = false;
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                bAllDone = true;
                try
                {
                    //Devo eseguire i comandi di catodica secondo la propedeuticità dei comandi stessi.
                    //Ad esempio il comando di configurazione canale deve essere eseguito prima del comando di configurazione missione.
                    //Il comando di configurazione modem deve essere eseguito prima del comando di configurazione canale, etc etc.
                    //Purtroppo non so se i comandi mi vengono raccolti sotto un ticket o meno, pertanto non posso decidere se 
                    //fare l'ordinamento dei comandi prima di raggrupparli per ticket o dopo averli raggruppati per ticket.
                    //Per risolvere il problema NON raggruppo i comandi per ticket e li eseguo secondo la priorità dettata dal tipo di comando.

                    //Escludo tutti i comandi per cui la stringa contenuta nella chiave non è un MDMCommand
                    commands = commands.FindAll(cmd => ((NXTCommandsFromMDM)CommandEncoder).IsAValidCommand(cmd)).ToList();

                    //Ordino i restanti comandi per priorità e poi, a pari priorità, per data
                    commands = commands.OrderBy(cmd => ((NXTCommandsFromMDM)CommandEncoder).GetCommandPriority(cmd)).ThenBy(cmd => cmd.DataRichiesta).ToList();
                    foreach (StrategyCommand sc in commands)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT} Command {sc.Key} with ticket {sc.Ticket}");

                        MeterCommandResult mcr = new MeterCommandResult();
                        mcr.DataExe = enigmaDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
                        mcr.Ticket = sc.Ticket;
                        mcr.Esito = StatoComando.Ok;

                        //Qui dovrei ordinare i comandi in modo che, se nella lista dei comandi c'è il comando di configurazione del canale 
                        //ed il comando di configurazione di una missione, venga inviato per primo il comando di configurazione del canale.

                        List<EnigmaCmdData> commandsData = CommandEncoder.Encode(sc);
                        //Qui devo ordinare in modo che i comandi di procedura vengano eseguiti per primi. Ma come faccio?
                        //commandsData = (List < EnigmaCmdData > )commandsData.OrderBy(ecd => ecd.procedureCommand);

                        //Intercetto gli errori di decodifica del comando
                        if (commandsData != null)
                        {
                            //Il comando è stato decodificato correttamente. Lo invio.
                            if (!SendSingleCommand(sr, commandsData, mcr))
                            {
                                LoggerManager.Warn($"ID {sr.IDTLT} Error executing command {sc.Key} with ticket {mcr.Ticket}");
                                executeResult = MeterCommunicationResult.OK_OK;
                                mcr.Esito = StatoComando.Ko;
                            }
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {sr.IDTLT} Ticket: {mcr.Ticket} Command: {sc.Key} Decoding error: {CommandEncoder.ErrorMessage}");
                            executeResult = MeterCommunicationResult.OK_OK;
                            mcr.Esito = StatoComando.Ko;
                        }

                        sr.CommandResults.Add(mcr);
                        if ((mcr.Esito == StatoComando.Ok) || (mcr.Esito == StatoComando.InProgress))
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} Commit command {sc.Key} with ticket {mcr.Ticket}");
                        }
                        else
                        {
                            bAllDone = false;
                            LoggerManager.Warn($"ID {sr.IDTLT} Reject command {sc.Key} with ticket {mcr.Ticket}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($"ID {sr.IDTLT} Exception executing commands: {ex.Message}");
                }
                if (sr.CommandResults.Any())
                    availableCommands.SetResult(sr.CommandResults);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT} Skipping procedure for communication error ({executeResult})");
            }
            return bAllDone;
        }


        protected bool SendSingleCommand(IStrategyResult sr, List<EnigmaCmdData> commandsData, MeterCommandResult mcr)
        {
            bool esito = true;
            try
            {
                for (int i = 0; esito == true && i < commandsData.Count; i++)
                {
                    if (!commandsData[i].ProcedureCommand)
                    {
                        //qui in qualche modo devo gestire l'esito della scrittura
                        if (EnigmaObjectInfo.GetFunctionForStruct(commandsData[i].StructType) == EnigmaFunction.Execute)
                        {
                            if (!ExecEnigmaAction(commandsData[i].StructToSend, sr))
                            {
                                executeResult = MeterCommunicationResult.NOK_RejectedRequest;
                                mcr.Esito = StatoComando.Ko;
                                esito = false;
                            }
                        }
                        else if (EnigmaObjectInfo.GetFunctionForStruct(commandsData[i].StructType) == EnigmaFunction.UploadFirmware)
                        {
                            if (!ExecUploadFirmwareAction(commandsData[i].StructToSend, sr))
                            {
                                executeResult = MeterCommunicationResult.NOK_RejectedRequest;
                                mcr.Esito = StatoComando.Ko;
                                esito = false;
                            }
                        }
                        else
                        {
                            if (!WriteEnigmaStructure(commandsData[i].StructToSend, sr))
                            {
                                executeResult = MeterCommunicationResult.NOK_RejectedRequest;
                                mcr.Esito = StatoComando.Ko;
                                esito = false;
                            }
                        }
                    }
                    else
                    {
                        mcr.Esito = ExecuteProcedureCommand(commandsData[i], sr);
                        if (mcr.Esito == StatoComando.Ko)
                        {
                            esito = false;
                        }
                    }
                }
            }
            catch (Exception e) //Potrebbe essere una TSMException
            {
                LoggerManager.Error($"ID {sr.IDTLT} Exception executing SAC commands: {e.Message}");
                esito = false;
            }
            return esito;
        }

        protected virtual StatoComando ExecuteProcedureCommand(EnigmaCmdData commandData, IStrategyResult sr)
        {
            if (!commandData.ProcedureCommand)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Invalid procedure command");
                return StatoComando.Ko;
            }

            StatoComando esito = StatoComando.Ok;
            switch (commandData.MdmCommand)
            {
                case MdmCommand.PC_LOG_READ:
                    ReadLogCmdDataStruct lds = (ReadLogCmdDataStruct)commandData.ProcedureData;
                    if (!ReadMissionsOnCmd(sr, lds.DtStart, lds.DtEnd, lds.LogType))
                        esito = StatoComando.Ko;
                    break;

                default:
                    LoggerManager.Error($"ID {sr.IDTLT} Invalid command {commandData.MdmCommand}");
                    esito = StatoComando.Ko;
                    break;
            }
            return esito;
        }
    }


    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                              C O M M A N D S    N E X T                                            ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class NXTCommandsFromMDM : CommandsFromMDM<EnigmaCmdData>
    {
        public EnigmaDeviceType deviceType;

        protected EnigmaSocketRxStrategy activeStrategy;
        public NXTCommandsFromMDM(EnigmaSocketRxStrategy activeStrategy)
        {
            deviceType = EnigmaDeviceType.NXT;
            this.activeStrategy = activeStrategy;
        }

        public bool IsAValidCommand(StrategyCommand sc)
        {
            MdmCommand commandCode;
            try
            {
                commandCode = (MdmCommand)Enum.Parse(typeof(MdmCommand), sc.Key, true);
            }
            catch (ArgumentException)
            {
                LoggerManager.Warn($"Command unknown: {sc.Command}:{sc.Key}({sc.Value})");
                return false;
            }
            return true;
        }

        public int GetCommandPriority(StrategyCommand sc)
        {
            //Non metto la chiamata al parse in un blocco try catch. Se facessi il catch della eccezione
            //qui dentro non saprei quale valore assegnare alla priorità. 
            //Chiamo questo metodo quando sono sicuro che il comando sia effettivamente un MDMCommand.
            //Per fare questa verifica uso il metodo isAValidCommand.

            int prio = 255;
            MdmCommand commandCode = (MdmCommand)Enum.Parse(typeof(MdmCommand), sc.Key, true);

            //Più BASSO è prio e più ALTA è la priorità comandi
            //il valore di prio va da 0 a 255;

            switch (commandCode)
            {
                case MdmCommand.MODEMCONFIG:
                    prio = 1;
                    break;

                case MdmCommand.PC_CHANNEL:
                    prio = 2;
                    break;

                case MdmCommand.PC_LOG:
                    prio = 3;
                    break;

                case MdmCommand.FRMW:
                case MdmCommand.Download:
                case MdmCommand.Firmware:
                    prio = 255;
                    break;

                default:
                    prio = 250;
                    break;
            }

            return prio;
        }


        protected override List<EnigmaCmdData> Encode(MdmCommand CommandCode, string value)
        {
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.RIFTEL10:
                        return Command_RifTel(sValues, 1);

                    case MdmCommand.RIFTEL20:
                        return Command_RifTel(sValues, 2);

                    case MdmCommand.GPRSAPN:    //string APN; string USN; string PWD
                        if (sValues.Length == 3)
                        {
                            return Command_Apn(sValues[0], sValues[1], sValues[2]);
                        }
                        break;

                    case MdmCommand.GPRSCONFIG:
                        return Command_GPRSConfig(sValues);

                    case MdmCommand.RIFTELP:
                        return Command_GSMSSMSConfig(sValues);

                    case MdmCommand.PC_CHANNEL:
                        //Comando di configurazione di UN SINGOLO CANALE
                        return Command_AllCHANNELSConfig(value);

                    case MdmCommand.MODEMCONFIG:
                        return CommandModemConfig(sValues);

                    case MdmCommand.PC_LOG:
                        return Command_LOGConfig(sValues);

                    case MdmCommand.RILT:
                        return Command_SENDSYNCRO(sValues);

                    case MdmCommand.PC_LOG_READ:
                        return Command_LOGRead(sValues);

                    default:
                        return base.Encode(CommandCode, value);
                }
            }
            catch (Exception ex)
            {
                //Log errore nel parsing
                ErrorMessage = $"Exception parsing command '{CommandCode}': {ex}";
                return null;
            }
            return null;
        }

        //Questo dovrebbe essere protected. Messo public solo per il metodo di test.
        public virtual List<EnigmaCmdData> Command_RifTel(string[] values, int index)
        {
            if ((index < 1) || (index > 2))
            {
                ErrorMessage = $"'{index}' invalid index (only 1 or 2 can be used)";
                return null;
            }

            if (values.Length != 3)
            {
                ErrorMessage = "Malformed command";
                return null;
            }

            string type = values[0];
            if (type.ToUpper() == "GPRS")
            {
                return Command_RifTel_GPRS(values, index);
            }

            if ((type.ToUpper() == "GSM") || (type.ToUpper() == "SMS"))
            {
                return Command_RifTel_GSM_SMS(values, index);
            }

            ErrorMessage = "Malformed command";
            return null;
        }

        //Questo dovrebbe essere protected. Messo public solo per il metodo di test.
        public virtual List<EnigmaCmdData> Command_Apn(string apn, string user, string passw)
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData = new EnigmaCmdData();
            cmdData.StructType = EnigmaStructID.ConfigGPRS;
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);

            ((GprsCommunicationStructure)cmdData.StructToSend).QGprsConnectionParams.Value = ApnDataToByteArray(apn, user, passw);
            ((GprsCommunicationStructure)cmdData.StructToSend).QGprsConnectionParams.Q = TShieldFieldQualifier.Update;

            retVal.Add(cmdData);
            return retVal;
        }

        public List<EnigmaCmdData> Command_GPRSConfig(string[] values)
        {
            //Il comando permette di configurare indirizzo primario, indirizzo di backup ed APN
            //Il protocollo è opzionale
            //Anche l'APN è opzionale: in caso di APN vuoto si usa l'APN di default per la SIM usata
            //esempio: 
            //1.2.3.4;5001;TCP;11.22.33.44;5002;UDP;ibox.tim.it;username;password 
            if (values.Length != 9)
            {
                ErrorMessage = "Malformed command";
                return null;
            }

            //Potrei voler configurare solo il primario, il secondario o l'APN
            //Devo considerare ognuno di questi blocchi come un unico parametro
            //che potrebbe esserci o no.

            //Attenzione!! Una stringa in cui tutti i parametri sono vuoti è accettabile!!
            //Vuol dire che voglio configurare solo l'APN e che l'APN è vuoto

            IPAddress primaryIpAddress = null;
            ushort? primaryPort = null;
            string primaryProto = null;
            string[] primaryParams = new string[3];
            Array.Copy(values, 0, primaryParams, 0, 3);
            if (!ValidateIpParameters(primaryParams, out primaryIpAddress, out primaryPort, out primaryProto))
            {
                ErrorMessage = "Error in primary destination parameters configuration";
                return null;
            }


            IPAddress backupIpAddress = null;
            ushort? backupPort = null;
            string backupProto = null;
            string[] backupParams = new string[3];
            Array.Copy(values, 3, backupParams, 0, 3);
            if (!ValidateIpParameters(backupParams, out backupIpAddress, out backupPort, out backupProto))
            {
                ErrorMessage = "Error in backup destination parameters configuration";
                return null;
            }

            string[] apnParams = new string[3];
            Array.Copy(values, 6, apnParams, 0, 3);

            string apn = apnParams[0];
            string userName = apnParams[1];
            string password = apnParams[2];

            int maxApnParamsLen = 59;
            if ((apn.Length + userName.Length + password.Length) > maxApnParamsLen)
            {
                ErrorMessage = $"Gpra APN, user name and password are longer than {maxApnParamsLen} characters";
                return null;
            }

            //Qui devo decidere se posso ammettere un APN vuoto. Nella documentazione si dice che se nel Drone si inserisce
            //un APN vuoto il device usa l'APN di default per l'operatore della SIM usata. Da prove fatte invece abbiamo
            //visto che se si usa un APN vuoto il device non chiama più.

            //Non verifico il formato dell'APN: è ammessa anche una stringa vuota

            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData = new EnigmaCmdData();
            cmdData.StructType = EnigmaStructID.ConfigGPRS;
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);


            //Indirizzo IP primario
            if (primaryIpAddress != null) //Se è nullo vuol dire che mancava tutta la configurazione del primario
            {
                ((GprsCommunicationStructure)cmdData.StructToSend).QGprsPrimaryClientNumber.Value =
                    GprsRifTelToByteArray(primaryIpAddress, (ushort)primaryPort, primaryProto);
                ((GprsCommunicationStructure)cmdData.StructToSend).QGprsPrimaryClientNumber.Q = TShieldFieldQualifier.Update;
            }

            //Indirizzo IP di backup
            if (backupIpAddress != null) //Se è nullo vuol dire che mancava tutta la configurazione del backup
            {
                ((GprsCommunicationStructure)cmdData.StructToSend).QGprsBackupClientNumber.Value =
                    GprsRifTelToByteArray(backupIpAddress, (ushort)backupPort, backupProto);
                ((GprsCommunicationStructure)cmdData.StructToSend).QGprsBackupClientNumber.Q = TShieldFieldQualifier.Update;
            }

            //APN
            ((GprsCommunicationStructure)cmdData.StructToSend).QGprsConnectionParams.Value = ApnDataToByteArray(apn, userName, password);
            ((GprsCommunicationStructure)cmdData.StructToSend).QGprsConnectionParams.Q = TShieldFieldQualifier.Update;

            retVal.Add(cmdData);
            return retVal;
        }

        public virtual bool ConfigParamsCheck(string[] values, int len)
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
                ErrorMessage = "No parameters to configure";
                return false;
            }
            return true;
        }

        public virtual List<EnigmaCmdData> Command_GSMSSMSConfig(string[] values)
        {
            if (!ConfigParamsCheck(values, 5))
                return null;

            //Se anche uno solo dei numeri di telefono non vuoti è invalido non eseguo il comando
            if (values.Any(tn => ((!string.IsNullOrEmpty(tn)) && (!SimDataHelper.IsAValidTelNumber(tn)))))
            {
                ErrorMessage = "Not all numbers are valid";
                return null;
            }

            //Preparo il comando
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData = new EnigmaCmdData();
            cmdData.StructType = EnigmaStructID.ConfigTelNumDataSms;
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);

            //Qui è inutile controllare se il numero è valido perchè ho modificato il controllo a monte:
            //Se anche uno solo dei numeri di telefono presenti non è valido non invio il comando
            if ((!string.IsNullOrEmpty(values[0])) /*&& (EnigmaHelper.isAValidTelNumber(values[0]))*/)
            {
                ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QPrimaryDataClientNumber.Value = Encoding.ASCII.GetBytes(values[0]);
                ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QPrimaryDataClientNumber.Q = TShieldFieldQualifier.Update;
            }

            if ((!string.IsNullOrEmpty(values[1])) /*&& (EnigmaHelper.isAValidTelNumber(values[1]))*/)
            {
                ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QBackupDataClientNumber.Value = Encoding.ASCII.GetBytes(values[1]);
                ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QBackupDataClientNumber.Q = TShieldFieldQualifier.Update;
            }

            if ((!string.IsNullOrEmpty(values[2])) /*&& (EnigmaHelper.isAValidTelNumber(values[2]))*/)
            {
                ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QSmaMainClientNumber.Value = Encoding.ASCII.GetBytes(values[2]);
                ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QSmaMainClientNumber.Q = TShieldFieldQualifier.Update;
            }

            if ((!string.IsNullOrEmpty(values[3])) /*&& (EnigmaHelper.isAValidTelNumber(values[3]))*/)
            {
                ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QSmsAlarmsClientNumber.Value = Encoding.ASCII.GetBytes(values[3]);
                ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QSmsAlarmsClientNumber.Q = TShieldFieldQualifier.Update;
            }

            if ((!string.IsNullOrEmpty(values[4])) /*&& (EnigmaHelper.isAValidTelNumber(values[4]))*/)
            {
                ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QSmsPostcardsClientNumber.Value = Encoding.ASCII.GetBytes(values[4]);
                ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QSmsPostcardsClientNumber.Q = TShieldFieldQualifier.Update;
            }

            retVal.Add(cmdData);
            return retVal;
        }

        //Numero di telefono della SIM 0  (+391122334455)

        //PIN 1  (1234)

        //4 codici di ROAMING di 5 bytes ciascuno 2-3-4-5    (12345;56789;23456;67890)

        //numero massimo di accensioni del mondem in una giornata 6  (100)
        //Numero massimo di minuti di accensione modem 7             (300)

        //strategia di aggancio (da 1 a 5) 8                          (3)  

        //strategia di accensione (da 0 a 31) 9                       (1)
        //Minuti di ritardo: (Max 1439) 10                         (1200) 
        //Numero tentativi GPRS primario (max 15) 11                  (3)
        //Numero tentativi GPRS backup  (max 15)  12                  (3)
        //Numero tentativi GSM dati  (max 15)     13                  (2)
        //Numero tentativi GSM backup  (max 15)   14                  (2)
        //Numero tentativi SMS principale  (max 15) 15                (4)

        //Weekly windows 1 byte  16                                 (127) 
        //Ora acensione modem                                        (12) 
        //Minuto acensione modem                                     (30) 
        //Numero tentativi GPRS primario (max 15) 11                  (4)
        //Numero tentativi GPRS backup  (max 15)  12                  (5)
        //Numero tentativi GSM dati  (max 15)     13                  (6)
        //Numero tentativi GSM backup  (max 15)   14                  (7)
        //Numero tentativi SMS principale  (max 15) 15                (8)

        //Esempio: 
        //"+391122334455;1234;12345;56789;23456;67890;100;300;3;1;1200;3;3;2;2;4;127;12;30;4;5;6;7;8"
        public virtual List<EnigmaCmdData> CommandModemConfig(string[] values)
        {
            if (!ConfigParamsCheck(values, 24))
                return null;

            //Mi piacerebbe fare prima tutte le verifiche di validità e poi riempire la struttura, ma 
            //nel caso dei numeri la verifica della validità equivale al parsing della stringa, perciò 
            //Mano a mano che verifico la validità riempio anche i campi della struttura.

            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData = new EnigmaCmdData();
            cmdData.StructType = EnigmaStructID.ConfigModemStart;
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);

            int index = 0;
            //Numero di telefono della SIM (index = 0)
            //Se è vuoto lo salto, ma se non è vuoto prima di inserirlo devo verificare la validità.
            //Se non è valido blocco tutto il comando
            if (!string.IsNullOrEmpty(values[index]))
            {
                if ((SimDataHelper.IsAValidTelNumber(values[index])))
                {
                    ((ModemConfigurationStructureNxt)cmdData.StructToSend).QSimPhoneNumber.Value = Encoding.ASCII.GetBytes(values[index]);
                    ((ModemConfigurationStructureNxt)cmdData.StructToSend).QSimPhoneNumber.Q = TShieldFieldQualifier.Update;
                }
                else
                {
                    ErrorMessage = $"Invalid telephone number {values[index]}";
                    return null;
                }
            }
            index++;


            //PIN SIM (index = 1)
            //Se è vuoto lo salto, ma se non è vuoto prima di inserirlo devo verificare la validità.
            //Se non è valido blocco tutto il comando
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (SimDataHelper.IsAValidPIN(values[index]))
                {
                    ((ModemConfigurationStructureNxt)cmdData.StructToSend).QSimPin.Value = Encoding.ASCII.GetBytes(values[index]);
                    ((ModemConfigurationStructureNxt)cmdData.StructToSend).QSimPin.Q = TShieldFieldQualifier.Update;
                }
                else
                {
                    ErrorMessage = $"Invalid PIN {values[index]}";
                    return null;
                }
            }
            index++;


            //Codici di roaming: non utilizzati nel Drone (indici 2, 3, 4, 5)
            //Ammetto che uno o più codici di roaming non ci siano. Possono mancare anche tutti.
            string[] roamingCodesValues = new string[4];
            Array.Copy(values, index, roamingCodesValues, 0, roamingCodesValues.Length);
            index = index + roamingCodesValues.Length;
            byte[] tmpBa;
            //Se non è presente nemmeno un codice di roaming non aggiorno il blocco
            if (!roamingCodesValues.All(par => string.IsNullOrEmpty(par)))
            {
                tmpBa = RoamingCodesToByteArray(roamingCodesValues);
                if (tmpBa == null)
                    return null;

                ((ModemConfigurationStructureNxt)cmdData.StructToSend).QTelephoneOperatorsRoamingCodes.Value = tmpBa;
                ((ModemConfigurationStructureNxt)cmdData.StructToSend).QTelephoneOperatorsRoamingCodes.Q = TShieldFieldQualifier.Update;
            }

            //Codici di blocco del modem
            string[] blockCodesValues = new string[2];
            Array.Copy(values, index, blockCodesValues, 0, blockCodesValues.Length);
            index = index + blockCodesValues.Length;
            if (!blockCodesValues.All(par => string.IsNullOrEmpty(par)))
            {
                tmpBa = BlockCodesToByteArray(blockCodesValues);
                if (tmpBa == null)
                    return null;

                ((ModemConfigurationStructureNxt)cmdData.StructToSend).QBlockCodes.Value = tmpBa;
                ((ModemConfigurationStructureNxt)cmdData.StructToSend).QBlockCodes.Q = TShieldFieldQualifier.Update;
            }

            //Strategia di aggancio: non utilizzata nel Drone (index 8)
            if (!string.IsNullOrEmpty(values[index]))
            {
                Func<byte, bool> errorCondition = b => b > 5;
                byte? tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for hung up strategy", errorCondition);
                if (tmpByte == null)
                    return null;

                ((ModemConfigurationStructureNxt)cmdData.StructToSend).QGsmNetworkCouplingStrategy.Value = (byte)tmpByte;
                ((ModemConfigurationStructureNxt)cmdData.StructToSend).QGsmNetworkCouplingStrategy.Q = TShieldFieldQualifier.Update;
            }
            else
            {
                index++;
            }


            //Strategia di accensione (index 9)
            string[] powerOnStrategyValues = new string[7];
            Array.Copy(values, index, powerOnStrategyValues, 0, powerOnStrategyValues.Length);
            index = index + powerOnStrategyValues.Length;
            if (!powerOnStrategyValues.All(par => string.IsNullOrEmpty(par)))
            {
                tmpBa = PowerOnStrategyToByteArray(powerOnStrategyValues);
                if (tmpBa == null)
                    return null;

                //if (tmpBa.Any(channelStatus => channelStatus != 0))
                ((ModemConfigurationStructureNxt)cmdData.StructToSend).QPowerOnStrategyAtEndOfMetrologicalDay.Value = tmpBa;
                ((ModemConfigurationStructureNxt)cmdData.StructToSend).QPowerOnStrategyAtEndOfMetrologicalDay.Q = TShieldFieldQualifier.Update;
            }

            //Finestre settimanali
            string[] weeklyWindowsValues = new string[8];
            Array.Copy(values, index, weeklyWindowsValues, 0, weeklyWindowsValues.Length);
            index = index + weeklyWindowsValues.Length;
            if (!weeklyWindowsValues.All(par => string.IsNullOrEmpty(par)))
            {
                tmpBa = WeeklyWindowsToByteArray(weeklyWindowsValues);
                if (tmpBa == null)
                    return null;

                ((ModemConfigurationStructureNxt)cmdData.StructToSend).QWeeklyWindows.Value = tmpBa;
                ((ModemConfigurationStructureNxt)cmdData.StructToSend).QWeeklyWindows.Q = TShieldFieldQualifier.Update;
            }

            retVal.Add(cmdData);
            return retVal;
        }


        public List<EnigmaCmdData> Command_AllCHANNELSConfig(string value)
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            List<EnigmaCmdData> tmpList = new List<EnigmaCmdData>();
            //Deve arrivare una stringa composta dalle configurazionei di 12 canali
            string[] channelsStrings = value.Split('|');

            if (channelsStrings.Length != 12)
            {
                ErrorMessage = "Malformed command";
                return null;
            }

            //Se non è presente nemmeno un parametro non invio il comando
            if (channelsStrings.All(par => string.IsNullOrEmpty(par)))
            {
                ErrorMessage = "No parameters to configure";
                return null;
            }

            string[] values;
            foreach (string channelString in channelsStrings)
            {
                values = channelString.Split(';');

                //Se non è presente nemmeno un parametro non invio il comando
                if (!values.All(par => string.IsNullOrEmpty(par)))
                {
                    tmpList = Command_SingleCHANNELConfig(values);
                    if (tmpList == null)
                        return null;
                    retVal.AddRange(tmpList);
                }
            }

            bool singleFrame = true;
            if (singleFrame)
                retVal = SingleFrameCmdDataList(retVal);

            return retVal;
        }


        public virtual List<EnigmaCmdData> Command_SingleCHANNELConfig(string[] values)
        {
            //Dati di configurazione di un singolo canale

            //00 - Numero di canale

            //01 - Valore di attivazione: 1 byte > 0 se attivo.
            //02 - Intervallo di campionamento: 2 bytes 
            //03 - Millisecondi di attesa: 2 bytes
            //04 - Enumerativo con frequenza di campionamento: 2 bytes (compreso tra 0 e 8)
            //05 - Numero di campioni da mediare: 2 bytes (compreso tra 1 e 120) e 0xFFFF
            //06 - Attivazione allarmi: 1 byte (valori 0,1,2)
            //07 - Numero di secondi fuori range: 2 bytes
            //08 - Soglia minima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata 
            //09 - Isteresi soglia minima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata 
            //10 - Portata massima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata 
            //11 - Isteresi portata massima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata 
            //12 - Numero di secondi di attesa allarme: 1 byte (compreso tra 1 e 240)

            //Esempio:
            //5;1;7500;3500;7;110;1;1200;20,55;0,8;120,55;1,2;240

            if (!ConfigParamsCheck(values, 13))
                return null;

            ////Estraggo il numero di canale
            //int index = 0;
            //Func<byte, bool> errorCondition = channelStatus => ((channelStatus < 1) || (channelStatus > 12));
            //byte? tmpByte = stringToByteWithCheck(values, ref index, "Invalid value {0} for channel number", errorCondition, false);
            //if (tmpByte == null)
            //    return null;
            //byte channelNumber = (byte)tmpByte;

            //Estraggo l'array dei numeri di canale
            //1,2,3
            int index = 0;
            byte[] channels = ParseChannelsArray(values[index++]);
            if (channels == null)
            {
                ErrorMessage = "Invalid value for channel number";
                return null;
            }

            //Leggo il valore di abilitazione del canale
            byte channelActivation;
            if (!byte.TryParse(values[index], out channelActivation))
            {
                ErrorMessage = $"Invalid value {values[index]} for activation";
                return null;
            }

            //Estraggo i parametri di configurazione del canale
            ChannelConfigStruct channelConfiguration = null;
            if (channelActivation == 0)
            {
                channelConfiguration = GetChannelDisactiveStruct();
            }
            else
            {
                //Separo i parametri nei due blocchi distinti indicati dai qualificatori
                string[] channConfParams = new string[12];
                Array.Copy(values, 1, channConfParams, 0, channConfParams.Length);
                if (!GetChannelConfStruct(channConfParams, out channelConfiguration))
                {
                    //Il messaggio di errore è già stato scritto nell metodo che estrae l'array di bytes
                    return null;
                }
            }

            return GetChanConfCmdDataList(channels, channelConfiguration);
        }



        //00 - Tipo di log (1 statistico 2 continuo)
        //01 - Numeri di canale
        //02 - Abilitazione log: (1 byte) possibili valori 0, 1
        //03 - Time stamp di attivazione: (4 bytes) aaaaMMggHHmm Millennium time (numero di secondi dal 1/1/2000) time: oppure 0xFFFFFFFF
        //     Nel Drone il timestamp è espresso in Unix time  (numero di secondi dal 1/1/1970)
        //   - Numero di campioni per pagina (1 byte) (max 60). NON USATO NEL DRONE (Se scrivo qualcosa viene messo a 0xFF
        //04 - Ore per la riattivazione (3 bytes)
        //05 - Sampling seconds (2 bytes)
        //06 - Timestamp di fine missione: (4 bytes) aaaaMMggHHmm Millennium time (numero di secondi dal 1/1/2000) time: oppure 0xFFFFFFFF

        //esempio:
        //"1;1,2,5;1;201709072300;200;5;201711072300"

        public virtual List<EnigmaCmdData> Command_LOGConfig(string[] values)
        {
            if (!ConfigParamsCheck(values, 7))
                return null;

            int index = 0;
            //Estraggo il tipo di log (1 statistico 2 continuo)
            Func<byte, bool> errorCondition = b => (b != 1) && (b != 2);
            byte? tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for log type ", errorCondition, false);
            if (tmpByte == null)
                return null;

            string[] logConfValues = new string[values.Length - 1];
            Array.Copy(values, 1, logConfValues, 0, logConfValues.Length);

            if (tmpByte == 1)
            {
                //log statistico
                return Command_LOGESTATConfig(logConfValues);
            }
            else
            {
                //log continuo
                return Command_LOGECONTConfig(logConfValues);
            }
        }


        //00 - Numeri di canale
        //01 - Abilitazione log: (1 byte) possibili valori 0, 1
        //02 - Time stamp di attivazione: (4 bytes) aaaaMMggHHmm Millennium time (numero di secondi dal 1/1/2000) time: oppure 0xFFFFFFFF
        //     Nel Drone il timestamp è espresso in Unix time  (numero di secondi dal 1/1/1970)
        //   - Numero di campioni per pagina (1 byte) (max 60). NON USATO NEL DRONE (Se scrivo qualcosa viene messo a 0xFF
        //03 - Ore per la riattivazione (3 bytes)
        //04 - Sampling seconds (2 bytes)
        //05 - Timestamp di fine missione: (4 bytes) aaaaMMggHHmm Millennium time (numero di secondi dal 1/1/2000) time: oppure 0xFFFFFFFF

        //esempio:
        //"1,2,5;1;201709072300;200;5;201711072300"

        public virtual List<EnigmaCmdData> Command_LOGESTATConfig(string[] values)
        {
            if (!ConfigParamsCheck(values, 6))
                return null;

            //Estraggo l'array dei numeri di canale
            //1,2,3
            int index = 0;
            byte[] channels = ParseChannelsArray(values[index]);
            if (channels == null)
            {
                ErrorMessage = $"Invalid value {values[index]} for channel number";
                return null;
            }
            index++;

            //Qui controllo se sto annullando la campagna o meno. Avrei potutto farlo subito, 
            //ma se lo faccio qui non devo modificare nuovamente il codice nel caso in cui
            //si decida di usare due comandi diversi per il log.
            Func<byte, bool> errorCondition = b => (b != 0) && (b != 1);
            byte? tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for channel enabling", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte logEnabled = (byte)tmpByte;

            MissionsLogEStatConfChannel channelConf = null;
            if (logEnabled == 1)
                channelConf = ParseValuesToStatConf(values);
            else
                channelConf = GetDisabStatConf();

            if (channelConf == null)
            {
                return null;
            }

#if disableAllTheOthers
            return ConfigStatLogsAndDisableUnconfigured(channels, channelConf);
#else
            return configStatLogs(channels, channelConf);
#endif
        }


        //00 - Numeri di canale
        //01 - Abilitazione log: (1 byte) possibili valori 0, 1
        //02 - Time stamp di attivazione: (4 bytes) aaaaMMggHHmm Millennium time (numero di secondi dal 1/1/2000) time: oppure 0xFFFFFFFF
        //     Nel Drone il timestamp è espresso in Unix time  (numero di secondi dal 1/1/1970)
        //   - Numero di campioni per pagina (1 byte) (max 60). NON USATO NEL DRONE (Se scrivo qualcosa viene messo a 0xFF
        //03 - Ore per la riattivazione (3 bytes)
        //04 - Sampling seconds (2 bytes)
        //ATTENZIONE!!! a seguito di una segnalazione il significato di questo parametro è stato modificato per il DRONE.
        //Adesso indica ogni quanti campioni del canale viene inserito il campione nel log. Ad esempio: posso configurare 
        //il canale in modo che campioni ogni 2 secondi e posso configurare il log per prendere un campione per ogni 3 campioni 
        //emessi dal canale: in pratica il log avrebbe un tempo di campionamento di 2 x 3 = 6 secondi.
        //05 - Timestamp di fine missione: (4 bytes) aaaaMMggHHmm Millennium time (numero di secondi dal 1/1/2000) (Unix time nel Drone)
        // oppure 0xFFFFFFFF per l missioni continue

        //esempio:
        //"1,2,5;1;201709072300;200;5;201711072300"

        public virtual List<EnigmaCmdData> Command_LOGECONTConfig(string[] values)
        {
            if (!ConfigParamsCheck(values, 6))
                return null;

            //Estraggo l'array dei numeri di canale
            //1,2,3
            int index = 0;
            byte[] channels = ParseChannelsArray(values[index]);
            if (channels == null)
            {
                ErrorMessage = $"Invalid value {values[index]} for channel number";
                return null;
            }
            index++;

            //Qui controllo se sto annullando la campagna o meno. Avrei potutto farlo subito, 
            //ma se lo faccio qui non devo modificare nuovamente il codice nel caso in cui
            //sui decida di usare due comandi diversi per i due tipi di log 
            Func<byte, bool> errorCondition = b => (b != 0) && (b != 1);
            byte? tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for channel enabling", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte logEnabled = (byte)tmpByte;

            MissionsLogEContConfChannel channelConf = null;
            if (logEnabled == 1)
                channelConf = ParseValuesToContConf(values);
            else
                channelConf = GetDisabContConf();

            if (channelConf == null)
            {
                return null;
            }

#if disableAllTheOthers
            return ConfigContLogsAndDisableUnconfigured(channels, channelConf);
#else
            return configContLogs(channels, channelConf);
#endif
        }

        public virtual List<EnigmaCmdData> Command_SENDSYNCRO(string[] values)
        {
            if (!ConfigParamsCheck(values, 1))
                return null;

            int index = 0;
            Func<byte, bool> errorCondition = b => !Enum.IsDefined(typeof(SyncroReason), b);
            byte? tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for syncro reason", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte syncroReason = (byte)tmpByte;

            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData;

            cmdData = new EnigmaCmdData();
            cmdData.StructType = EnigmaStructID.ActionSendSyncro;
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);

            ((ActionSendSyncroStruct)cmdData.StructToSend).SetValue(EnigmaObject.SyncroReason, 0, syncroReason);

            retVal.Add(cmdData);
            return retVal;
        }

        public List<EnigmaCmdData> Command_LOGRead(string[] values)
        {
            if (!ConfigParamsCheck(values, 3))
                return null;

            int index = 0;
            //Data di start
            if (string.IsNullOrEmpty(values[index]))
            {
                ErrorMessage = "Missing parameter";
                return null;
            }

            //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
            //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
            //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
            //l'orario in ZipTime che è in orario remoto. 
            DateTime? dtStart = StringToDateTimeRemoteToDevice(values[index]);
            if (!dtStart.HasValue)
            {
                ErrorMessage = $"Wrong value {values[index]}";
                return null;
            }
            index++;


            //Data di end
            if (string.IsNullOrEmpty(values[index]))
            {
                ErrorMessage = "Missing parameter";
                return null;
            }

            //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
            //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
            //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
            //l'orario in ZipTime che è in orario remoto. 
            DateTime? dtEnd = StringToDateTimeRemoteToDevice(values[index]);
            if (!dtEnd.HasValue)
            {
                ErrorMessage = $"Wrong value {values[index]}";
                return null;
            }
            index++;


            Func<byte, bool> errorCondition = b => !Enum.IsDefined(typeof(MissionType), b);
            byte? tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for log type", errorCondition, false);
            if (tmpByte == null)
                return null;
            MissionType missionType = (MissionType)tmpByte;

            //Preparo la struttura contenente i dati del comando
            ReadLogCmdDataStruct lds = new ReadLogCmdDataStruct();
            lds.DtStart = dtStart.Value;
            lds.DtEnd = dtEnd.Value;
            lds.LogType = missionType;

            //Preparo la lista da restituire
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData = new EnigmaCmdData();
            cmdData.ProcedureCommand = true;
            cmdData.MdmCommand = MdmCommand.PC_LOG_READ;
            cmdData.ProcedureData = lds;
            retVal.Add(cmdData);

            return retVal;
        }

        #region Configurazione GPRS

        private List<EnigmaCmdData> Command_RifTel_GPRS(string[] values, int index)
        {
            //Controllo già fatto nel chiamante
            //if((index < 1) || (index > 2))
            //{
            //    ErrorMessage = string.Format("'{0}' invalid index (only 1 or 2 can be used)", index);
            //    return null;
            //}

            string type = values[0];
            if (type.ToUpper() != "GPRS")
            {
                ErrorMessage = $"'{type}' Invalid type";
                return null;
            }

            string strIPAddr = values[1];
            IPAddress ipAddress;
            if (!IPAddress.TryParse(strIPAddr, out ipAddress))
            {
                ErrorMessage = $"Invalid IP address {strIPAddr}";
                return null;
            }

            string strPort = values[2];
            ushort port;
            if (!UInt16.TryParse(values[2], out port))
            {
                ErrorMessage = $"Invalid port {strPort}";
                return null;
            }

            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData = new EnigmaCmdData();
            cmdData.StructType = EnigmaStructID.ConfigGPRS;
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);

            switch (index)
            {
                case 1:
                    ((GprsCommunicationStructure)cmdData.StructToSend).QGprsPrimaryClientNumber.Value = GprsRifTelToByteArray(ipAddress, port, null);
                    ((GprsCommunicationStructure)cmdData.StructToSend).QGprsPrimaryClientNumber.Q = TShieldFieldQualifier.Update;
                    break;
                case 2:
                    ((GprsCommunicationStructure)cmdData.StructToSend).QGprsBackupClientNumber.Value = GprsRifTelToByteArray(ipAddress, port, null);
                    ((GprsCommunicationStructure)cmdData.StructToSend).QGprsBackupClientNumber.Q = TShieldFieldQualifier.Update;
                    break;
            }

            //Nel protocollo si dice che per non scrivere il valore bisognerebbe mettere il qualificatore a 0, ma basta anche 
            //un valore diverso da "Update" ('>').

            retVal.Add(cmdData);
            return retVal;
        }

        protected virtual byte[] GprsRifTelToByteArray(IPAddress ipAddress, ushort porta, string protocol)
        {
            byte[] ipAdd = ipAddress.GetAddressBytes();
            byte[] port = BitConverter.GetBytes(porta);
            Array.Reverse(port);
            byte[] newValue = new byte[7]; //4 bytes per l'indirizzo, 2 per la porta, uno per il protocollo
            Array.Copy(ipAdd, 0, newValue, 0, ipAdd.Length);
            Array.Copy(port, 0, newValue, ipAdd.Length, port.Length);
            if ((!string.IsNullOrEmpty(protocol)) && (protocol.ToUpper() == "UDP"))
            {
                newValue[6] = 1; //Verificare che il valore sia giusto
            }
            return newValue;
        }

        protected virtual byte[] ApnDataToByteArray(string apn, string user, string passw)
        {
            //Se l'APN è vuoto mando un array di bytes in cui il primo byte è 0.
            //In tal caso il device userà l'APN di default per l'operatore della SIM 
            byte[] newValue = new byte[59];

            int destinationIndex = 0;
            if (!string.IsNullOrEmpty(apn))
            {
                //Inserisco l'APN
                byte[] tmp = Encoding.ASCII.GetBytes(apn);
                Array.Copy(tmp, 0, newValue, destinationIndex, tmp.Length);
                destinationIndex = tmp.Length + 1;

                if (!string.IsNullOrEmpty(user))
                {
                    //Inserisco lo user
                    tmp = Encoding.ASCII.GetBytes(user);
                    Array.Copy(tmp, 0, newValue, destinationIndex, tmp.Length);
                    destinationIndex = destinationIndex + tmp.Length + 1;

                    //Solo se c'è lo user verifico anche la presenza della password
                    if (!string.IsNullOrEmpty(passw))
                    {
                        tmp = Encoding.ASCII.GetBytes(passw);
                        Array.Copy(tmp, 0, newValue, destinationIndex, tmp.Length);
                        //destinationIndex = destinationIndex + tmp.Length + 1;
                    }
                }
            }
            return newValue;
        }

        protected virtual bool ValidateIpParameters(string[] values, out IPAddress ipAddress, out ushort? port, out string proto)
        {
            ipAddress = null;
            port = null;
            proto = null;
            if (values.Length != 3)
            {
                return false;
            }

            //Se sono tutte stringhe nulle va bene: restituisco tutti null.
            if (values.All(tn => string.IsNullOrEmpty(tn)))
            {
                return true;
            }

            if (!IPAddress.TryParse(values[0], out ipAddress))
            {
                return false;
            }

            ushort myPort;
            if (!UInt16.TryParse(values[1], out myPort))
            {
                return false;
            }
            port = myPort;

            //L'unico caso in cui deve ritornare false è quando il protocollo è presente ed è diverso da TCP e UDP
            //Se il protocollo non c'è va bene: si usa TCP. Questo perchè nella documentazione v2.14 si dice che 
            //L'unico protocollo possibie è il TCP mentre nel documento di analisi si dice che è ammesso anche l'UDP
            if ((!string.IsNullOrEmpty(values[2])) && (values[2].ToUpper() != "TCP") && (values[2].ToUpper() != "UDP"))
            {
                return false;
            }
            proto = values[2];
            return true;
        }


        private List<EnigmaCmdData> Command_RifTel_GSM_SMS(string[] values, int index)
        {
            if (!SimDataHelper.IsAValidTelNumber(values[1]))
            {
                ErrorMessage = $"'{values[1]}' Invalid telephone number";
                return null;
            }

            //Quando ci sono 2 argomenti è GSM o SMS
            if (values[0].ToUpper() == "GSM")
            {
                return Command_RifTel_GSM(values, index);
            }

            if (values[0].ToUpper() == "SMS")
            {
                return Command_RifTel_SMS(values, index);
            }

            ErrorMessage = string.Format("'{0}' Invalid type", values[0].ToUpper());
            return null;
        }


        private List<EnigmaCmdData> Command_RifTel_GSM(string[] values, int index)
        {
            string type = values[0];
            if (type.ToUpper() != "GSM")
            {
                ErrorMessage = string.Format("'{0}' Invalid type", type);
                return null;
            }

            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData = new EnigmaCmdData();
            cmdData.StructType = EnigmaStructID.ConfigTelNumDataSms;
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);

            switch (index)
            {
                case 1:
                    ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QPrimaryDataClientNumber.Value = Encoding.ASCII.GetBytes(values[1]);
                    ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QPrimaryDataClientNumber.Q = TShieldFieldQualifier.Update;
                    break;
                case 2:
                    ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QBackupDataClientNumber.Value = Encoding.ASCII.GetBytes(values[1]);
                    ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QBackupDataClientNumber.Q = TShieldFieldQualifier.Update;
                    break;
            }

            retVal.Add(cmdData);
            return retVal;
        }

        protected virtual List<EnigmaCmdData> Command_RifTel_SMS(string[] values, int index)
        {
            string type = values[0];
            if (type.ToUpper() != "SMS")
            {
                ErrorMessage = string.Format("'{0}' Invalid type", type);
                return null;
            }

            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData = new EnigmaCmdData();
            cmdData.StructType = EnigmaStructID.ConfigTelNumDataSms;
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);

            switch (index)
            {
                case 1:
                    ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QSmaMainClientNumber.Value = Encoding.ASCII.GetBytes(values[1]);
                    ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QSmaMainClientNumber.Q = TShieldFieldQualifier.Update;
                    break;
                case 2:
                    ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QSmsAlarmsClientNumber.Value = Encoding.ASCII.GetBytes(values[1]);
                    ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QSmsAlarmsClientNumber.Q = TShieldFieldQualifier.Update;

                    ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QSmsPostcardsClientNumber.Value = Encoding.ASCII.GetBytes(values[1]);
                    ((DataAndSmsPhoneNumbersStructure)cmdData.StructToSend).QSmsPostcardsClientNumber.Q = TShieldFieldQualifier.Update;
                    break;
            }

            retVal.Add(cmdData);
            return retVal;
        }

        #endregion

        #region Configurazione MODEM

        protected byte[] RoamingCodesToByteArray(string[] values)
        {
            int index = 0;
            byte[] roamingCodes = new byte[20];
            //Posso ammettere che questo blocco non venga configurato quindi posso ammettere che tutti i parametri siano vuoti
            //Se sono tutte stringhe nulle va bene: restituisco tutti null.
            if (values.All(v => string.IsNullOrEmpty(v)))
            {
                return roamingCodes;
            }

            //Se almeno un argomento non è vuoto ci devono essere tutti
            if (values.Any(s => string.IsNullOrEmpty(s)))
            {
                ErrorMessage = "Missing parameter";
                return null;
            }

            byte[] singleCode;
            for (int i = 0; i < 4; i++)
            {
                singleCode = new byte[4];
                //if (!string.IsNullOrEmpty(values[index]))
                {
                    if (SimDataHelper.IsAValidRoamingCode(values[index]))
                    {
                        singleCode = Encoding.ASCII.GetBytes((values[index]));
                    }
                    else
                    {
                        ErrorMessage = $"Invalid roaming code {values[index]}";
                        return null;
                    }
                    Array.Copy(singleCode, 0, roamingCodes, singleCode.Length * i, singleCode.Length);
                }
                index++;
            }
            return roamingCodes;
        }

        protected byte[] BlockCodesToByteArray(string[] values)
        {
            byte[] blockCodes = new byte[4];
            //Attenzione: il il primo byte di questo array è il numero corrente di accensioni del modem.
            //Non lo conosco e metto 0. Vorrà dire che questo comando riazzererà il numero di accensioni del modem giornaliere
            //Numero massimo di accensioni del mondem in una giornata. (index 6)

            //Posso ammettere che questo blocco non venga configurato quindi posso ammettere che tutti i parametri siano vuoti
            //Se sono tutte stringhe nulle va bene: restituisco tutti null.
            if (values.All(v => string.IsNullOrEmpty(v)))
            {
                return blockCodes;
            }


            //Se almeno un argomento non è vuoto ci devono essere tutti
            if (values.Any(s => string.IsNullOrEmpty(s)))
            {
                ErrorMessage = "Missing parameter";
                return null;
            }

            int index = 0;
            byte tmpByte;
            if (!byte.TryParse(values[index], out tmpByte))
            {
                ErrorMessage = $"Invalid value {values[index]} for max number of modem starts";
                return null;
            }
            index++;
            //Qui metto blockCodes[1] proprio per lasciare a 0 il primo byte dell'array che è il numero corrente
            blockCodes[1] = tmpByte;


            //Numero massimo di minuti di accensione del mondem in una giornata. (index 7)
            ushort tmpUs;
            if (!ushort.TryParse(values[index], out tmpUs))
            {
                ErrorMessage = $"Invalid value {values[index]} for max number of minutes";
                return null;
            }
            index++;

            byte[] tmpBa = BitConverter.GetBytes(tmpUs);
            Array.Reverse(tmpBa);
            Array.Copy(tmpBa, 0, blockCodes, 2, 2);

            return blockCodes;
        }

        protected byte[] PowerOnStrategyToByteArray(string[] values)
        {
            byte[] powerOnStrategy = new byte[12];

            //Posso ammettere che questo blocco non venga configurato quindi posso ammettere che tutti i parametri siano vuoti
            //Se sono tutte stringhe nulle va bene: restituisco tutti null.
            if (values.All(v => string.IsNullOrEmpty(v)))
            {
                return powerOnStrategy;
            }

            //Se almeno un argomento non è vuoto ci devono essere tutti
            if (values.Any(s => string.IsNullOrEmpty(s)))
            {
                ErrorMessage = "Missing parameter";
                return null;
            }

            int index = 0;
            //Strategia di accensione del modem a fine giornata metrologica
            Func<byte, bool> errorCondition = b => (b > 31) && (b != 0xFF);
            byte? tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for power on strategy", errorCondition, false);
            if (tmpByte == null)
                return null;
            powerOnStrategy[0] = (byte)tmpByte;

            //Minuti di ritardo (index 10)
            byte[] tmpBa = StringToUshortBa(values, ref index, "Invalid value {0} for bitmask", false);
            if (tmpBa == null)
                return null;
            Array.Copy(tmpBa, 0, powerOnStrategy, 1, 2);

            //Massimo numero di tentativi GPRS primario (index 11)
            errorCondition = b => b > 15;
            tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for max number of attempt to primary GPRS", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte maxGprsPrim = (byte)tmpByte;

            //Massimo numero di tentativi GPRS backup (index 12)
            tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for max number of attempt to backup GPRS", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte maxGprsBack = (byte)tmpByte;

            maxGprsPrim = (byte)(maxGprsPrim << 4);
            byte maxGprs = (byte)(maxGprsPrim | maxGprsBack);
            powerOnStrategy[3] = maxGprs;

            //Massimo numero di tentativi GSM dati (index 13)
            tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for max number of attempt to primary GSM", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte maxGsmPrim = (byte)tmpByte;

            //Massimo numero di tentativi GSM backup (index 14)
            tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for max number of attempt to backup GSM", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte maxGsmBack = (byte)tmpByte;

            maxGsmPrim = (byte)(maxGsmPrim << 4);
            byte maxGsm = (byte)(maxGsmPrim | maxGsmBack);
            powerOnStrategy[4] = maxGsm;

            //Massimo numero di tentativi SMS primario (index 15)
            tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for max number of attempt to backup GSM", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte maxSmsPrim = (byte)tmpByte;

            powerOnStrategy[5] = maxSmsPrim;


            ////Le sei strutture inviate per SMS
            //errorCondition = channelStatus => channelStatus > 0x90;
            //for (int i = 0; i < 6; i++)
            //{
            //    tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for structure ID", errorCondition, true);
            //    if (tmpByte == null)
            //        return null;
            //    PowerOnStrategy[6 + i] = (byte)tmpByte;
            //}

            return powerOnStrategy;
        }

        protected byte[] WeeklyWindowsToByteArray(string[] values)
        {
            byte[] weeklyWindows = new byte[12];

            //Posso ammettere che questo blocco non venga configurato quindi posso ammettere che tutti i parametri siano vuoti
            //Se sono tutte stringhe nulle va bene: restituisco tutti null.
            if (values.All(v => string.IsNullOrEmpty(v)))
            {
                return weeklyWindows;
            }

            //Se almeno un argomento non è vuoto ci devono essere tutti
            if (values.Any(s => string.IsNullOrEmpty(s)))
            {
                ErrorMessage = "Missing parameter";
                return null;
            }


            int index = 0;
            Func<byte, bool> errorCondition = b => (b > 127);
            byte? tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for weekly windows", errorCondition, false);
            if (tmpByte == null)
                return null;
            weeklyWindows[0] = (byte)tmpByte;


            //ora di accensione modem
            errorCondition = b => (b > 23);
            tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for power on hour", errorCondition, false);
            if (tmpByte == null)
                return null;
            weeklyWindows[1] = (byte)tmpByte;


            //minuti di accensione modem
            errorCondition = b => (b > 59);
            tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for power on minute", errorCondition, false);
            if (tmpByte == null)
                return null;
            weeklyWindows[2] = (byte)tmpByte;


            //Massimo numero di tentativi GPRS primario (index 11)
            errorCondition = b => b > 15;
            tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for max number of attempt to primary GPRS", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte maxGprsPrim = (byte)tmpByte;

            //Massimo numero di tentativi GPRS backup (index 12)
            tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for max number of attempt to backup GPRS", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte maxGprsBack = (byte)tmpByte;

            maxGprsPrim = (byte)(maxGprsPrim << 4);
            byte maxGprs = (byte)(maxGprsPrim | maxGprsBack);
            weeklyWindows[3] = maxGprs;

            //Massimo numero di tentativi GSM dati (index 13)
            tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for max number of attempt to primary GSM", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte maxGsmPrim = (byte)tmpByte;

            //Massimo numero di tentativi GSM backup (index 14)
            tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for max number of attempt to backup GSM", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte maxGsmBack = (byte)tmpByte;

            maxGsmPrim = (byte)(maxGsmPrim << 4);
            byte maxGsm = (byte)(maxGsmPrim | maxGsmBack);
            weeklyWindows[4] = maxGsm;

            //Massimo numero di tentativi SMS primario (index 15)
            tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for max number of attempt to backup GSM", errorCondition, false);
            if (tmpByte == null)
                return null;
            byte maxSmsPrim = (byte)tmpByte;

            weeklyWindows[5] = maxSmsPrim;

            //Gli ultimi 6 bytes contengono le 6 strutture da inviare via SMS, ma nel documento di analisi non se ne parla
            //Le sei strutture inviate per SMS
            //errorCondition = channelStatus => channelStatus > 0x90;
            //for (int i = 0; i < 6; i++)
            //{
            //    tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} for structure ID", errorCondition, true);
            //    if (tmpByte == null)
            //        return null;
            //    weeklyWindows[6 + i] = (byte)tmpByte;
            //}

            return weeklyWindows;
        }


        #endregion

        #region Configurazione canali

        protected virtual byte[] ParseChannelsArray(string channelsStr)
        {
            if (string.IsNullOrEmpty(channelsStr))
            {
                ErrorMessage = "Missing parameter";
                return null;
            }

            string[] channelsValues = channelsStr.Split(',', '.');
            if (channelsValues.Length > 12)
            {
                ErrorMessage = "Too many channels";
                return null;
            }

            channelsValues = channelsValues.Distinct().ToArray();
            List<byte> channelsList = new List<byte>();
            Func<byte, bool> errorCondition = b => ((b < 1) || (b > 12));
            byte? tmpByte;
            for (int index = 0; index < channelsValues.Length;)
            {
                tmpByte = StringToByteWithCheck(channelsValues, ref index, "Invalid value {0} for channel number", errorCondition, false);
                if (tmpByte == null)
                    return null;
                channelsList.Add((byte)tmpByte);
            }
            if (channelsList.Count == 0)
                return null;

            //channelsList = channelsList.Distinct().ToList();
            return channelsList.ToArray();
        }

        protected virtual bool GetChannelConfStruct(string[] values, out ChannelConfigStruct channelConfiguration)
        {
            int index = 0;
            channelConfiguration = new ChannelConfigStruct();
            channelConfiguration.deviceType = deviceType;

            //Il canale deve essere totalmente configurato quindi non può mancare nessun argomento.
            //L'ultimo argomento può essere anche vuoto
            for (int i = 0; i < values.Length; i++)
            {
                if ((string.IsNullOrEmpty(values[i])) && (i < values.Length - 1))
                {
                    ErrorMessage = "Missing parameter";
                    return false;
                }
            }

            //00 - Valore di attivazione: 1 byte > 0 se attivo.
            if (!byte.TryParse(values[index], out channelConfiguration.activation))
            {
                ErrorMessage = $"Invalid value {values[index]} for activation";
                return false;
            }
            index++;


            //01 - Intervallo di campionamento: 2 bytes 
            ushort tmpUs;
            if (!ushort.TryParse(values[index], out tmpUs))
            {
                ErrorMessage = $"Invalid value {values[index]} for sampling rate";
                return false;
            }
            index++;
            channelConfiguration.samplingInterval = tmpUs;


            //02 - Millisecondi di attesa: 2 bytes
            Func<ushort, bool> usErrorCondition = us => ((us > 500) && (us != 0xFFFF));
            ushort? tmpUsN = StringToUshortWithCheck(values, ref index, "Invalid value {0} for milliseconds to wait", usErrorCondition);
            if (tmpUsN == null)
                return false;
            channelConfiguration.millisBeforeSampling = (ushort)tmpUsN;

            //03 - Enumerativo con frequenza di campionamento: 2 bytes (compreso tra 0 e 8)
            //Nel Next non è un enumerativo ma è un valore che a da 1 a 500 che indica il numero di mmillisecondi di intervallo
            //Qui il parametro è un intervallo di tempo, nel Drone è un enumerativo che indica una frequenza
            //non aggiorno la usErrorCondition perché è uguale alla precedente
            tmpUsN = StringToUshortWithCheck(values, ref index, "Invalid value {0} for sampling rate", usErrorCondition);
            if (tmpUsN == null)
                return false;

            channelConfiguration.nxtSamplingRate = (ushort)tmpUsN;

            //04 - Numero di campioni da mediare: 2 bytes (compreso tra 1 e 120) e 0xFFFF
            usErrorCondition = us => ((us < 1) || ((us > 120) && (us != 0xFFFF)));
            tmpUsN = StringToUshortWithCheck(values, ref index, "Invalid value {0} for number of samples to use in average value", usErrorCondition);
            if (tmpUsN == null)
                return false;
            channelConfiguration.samplesForAverage = (ushort)tmpUsN;


            //05 - Attivazione allarmi: 1 byte (valori 0,1,2)
            byte? tmpByteNull;
            Func<byte, bool> byteErrorCondition = b => b > 2;
            tmpByteNull = StringToByteWithCheck(values, ref index, "Invalid value {0} for alarm activation", byteErrorCondition);
            if (tmpByteNull == null)
                return false;

            if (!(((byte[])(Enum.GetValues(typeof(AlarmActivation)))).ToList().Contains((byte)tmpByteNull)))
            {
                ErrorMessage = "Invalid value for alarm activation";
                return false;
            }
            channelConfiguration.alarmActivation = (AlarmActivation)tmpByteNull;


            //06 - Numero di secondi fuori range: 2 bytes
            if (!ushort.TryParse(values[index], out tmpUs))
            {
                ErrorMessage = $"Invalid value {values[index]} number of seconds out of range";
                return false;
            }
            index++;
            channelConfiguration.alarmDelay = tmpUs;

            /*
            float tmpf;
            //07 - Soglia minima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.minThresholdValue = 0;
            channelConfiguration.minThresholdActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');              
                if (!float.TryParse(values[index], out tmpf))
                {
                    ErrorMessage = string.Format("Invalid value {0} for minimum threshold", values[index]);
                    return false;
                }
                channelConfiguration.minThresholdValue = tmpf;
                channelConfiguration.minThresholdActivation = true;
            }
            index++;



            //08 - Isteresi soglia minima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.minThresholdHisteresys = 0;
            channelConfiguration.minThresholdHistActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                if (!float.TryParse(values[index], out tmpf))
                {
                    ErrorMessage = string.Format("Invalid value {0} for minimum threshold histeresys", values[index]);
                    return false;
                }
                channelConfiguration.minThresholdHisteresys = tmpf;
                channelConfiguration.minThresholdHistActivation = true;
            }
            index++;


            //09 - Portata massima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata 
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.maxThresholdValue = 0;
            channelConfiguration.maxThresholdActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                if (!float.TryParse(values[index], out tmpf))
                {
                    ErrorMessage = string.Format("Invalid value {0} for maximum threshold", values[index]);
                    return false;
                }
                channelConfiguration.maxThresholdValue = tmpf;
                channelConfiguration.maxThresholdActivation = true;
            }
            index++;


            //10 - Isteresi portata massima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata 
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.maxThresholdHisteresys = 0;
            channelConfiguration.maxThresholdHistActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                if (!float.TryParse(values[index], out tmpf))
                {
                    ErrorMessage = string.Format("Invalid value {0} for maximum threshold histeresys", values[index]);
                    return false;
                }
                channelConfiguration.maxThresholdHisteresys = tmpf;
                channelConfiguration.maxThresholdHistActivation = true;
            }
            index++;
            */

            float? tmpf;
            Func<float, bool> floatErrorCondition = f => ((f < -65504) || (f > 65504)); //range di applicabilità dei minifloat
            //07 - Soglia minima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.minThresholdValue = 0;
            channelConfiguration.minThresholdActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                tmpf = StringToFloatWithCheck(values, index, string.Format("Invalid value {0} for minimum threshold", values[index]), floatErrorCondition);
                if (tmpf == null)
                    return false;
                channelConfiguration.minThresholdValue = (float)tmpf;
                channelConfiguration.minThresholdActivation = true;
            }
            index++;

            //08 - Isteresi soglia minima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.minThresholdHisteresys = 0;
            channelConfiguration.minThresholdHistActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                tmpf = StringToFloatWithCheck(values, index, string.Format("Invalid value {0} for minimum threshold histeresys", values[index]), floatErrorCondition);
                if (tmpf == null)
                    return false;
                channelConfiguration.minThresholdHisteresys = (float)tmpf;
                channelConfiguration.minThresholdHistActivation = true;
            }
            index++;

            //09 - Portata massima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata 
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.maxThresholdValue = 0;
            channelConfiguration.maxThresholdActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                tmpf = StringToFloatWithCheck(values, index, string.Format("Invalid value {0} for maximum threshold", values[index]), floatErrorCondition);
                if (tmpf == null)
                    return false;
                channelConfiguration.maxThresholdValue = (float)tmpf;
                channelConfiguration.maxThresholdActivation = true;
            }
            index++;

            //10 - Isteresi portata massima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata 
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.maxThresholdHisteresys = 0;
            channelConfiguration.maxThresholdHistActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                tmpf = StringToFloatWithCheck(values, index, string.Format("Invalid value {0} for maximum threshold histeresys", values[index]), floatErrorCondition);
                if (tmpf == null)
                    return false;
                channelConfiguration.maxThresholdHisteresys = (float)tmpf;
                channelConfiguration.maxThresholdHistActivation = true;
            }
            index++;


            //11 - Numero di secondi di attesa allarme: 1 byte (compreso tra 1 e 240)
            //Nel NEXT non è usato
            channelConfiguration.alarmDeletionDelay = 0;

            return true;
        }

        protected virtual List<EnigmaCmdData> GetChanConfCmdDataList(byte[] channels, ChannelConfigStruct channelConfig)
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData;
            for (int i = 0; i < channels.Length; i++)
            {
                cmdData = new EnigmaCmdData();
                cmdData.StructType = (EnigmaStructID)((byte)EnigmaStructID.ConfigChannel1 + channels[i] - 1);
                cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);

                ((ChannelsConfigurationStructureNxt)cmdData.StructToSend).ChannelConfiguration = channelConfig;
                ((ChannelsConfigurationStructureNxt)cmdData.StructToSend).ChannelConfiguration.qualifier = TShieldFieldQualifier.Update;

                retVal.Add(cmdData);
            }
            return retVal;
        }



        protected virtual ChannelConfigStruct GetChannelDisactiveStruct()
        {
            ChannelConfigStruct retVal = new ChannelConfigStruct();

            retVal.deviceType = deviceType;

            //retValqualifier;
            retVal.activation = 0;
            retVal.samplingInterval = 1;
            retVal.millisBeforeSampling = 0;
            retVal.nxtSamplingRate = 1;
            retVal.samplesForAverage = 1;
            retVal.alarmActivation = 0;
            retVal.alarmDelay = 0;
            retVal.minThresholdActivation = false;
            retVal.minThresholdValue = 0xFFFF;
            retVal.minThresholdHistActivation = false;
            retVal.minThresholdHisteresys = 0xFFFF;
            retVal.maxThresholdActivation = false;
            retVal.maxThresholdValue = 0xFFFF;
            retVal.maxThresholdHistActivation = false;
            retVal.maxThresholdHisteresys = 0xFFFF;
            retVal.alarmDeletionDelay = 0;

            return retVal;
        }

        private bool ConvertSamplingIntervalToParamValue(ushort usValue)
        {
            if (usValue == 0)
                return true;

            if ((usValue >= 0) && (usValue <= 1800))
                return true;

            //Modifico il valore in modo da trasformare il numero di secondi nel valore del parametro da inviare al Next
            if (((usValue > 1800) && (usValue <= 64800) && (usValue % 1800 == 0)))
            {
                usValue = (ushort)(usValue / 1800 + 1800);
                return true;
            }

            return false;
        }

        protected virtual List<EnigmaCmdData> SingleFrameCmdDataList(List<EnigmaCmdData> cmdList)
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData;
            cmdData = new EnigmaCmdData();
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.ConfigReadingChannels, deviceType);
            int index = 0;
            foreach (EnigmaCmdData currCmdData in cmdList)
            {
                index = currCmdData.StructType - EnigmaStructID.ConfigChannel1;
                ((AllChannelsConfigurationStructureNxt)cmdData.StructToSend).Channels[index].ChannelConfiguration = ((ChannelsConfigurationStructureNxt)currCmdData.StructToSend).ChannelConfiguration;
            }
            retVal.Add(cmdData);
            return retVal;
        }

        #endregion

        #region Configurazione missioni


        protected virtual MissionsLogEStatConfChannel ParseValuesToStatConf(string[] values)
        {
            int index = 1; //il primo è già stato letto
            MissionsLogEStatConfChannel channelConf = new MissionsLogEStatConfChannel(deviceType);
            channelConf.qualifier = (byte)TShieldFieldQualifier.Update;

            //Attivazione canale
            Func<byte, bool> errorCondition = b => (b != 0) && (b != 1);
            byte? tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} channel enabling", errorCondition, false);
            if (tmpByte == null)
                return null;
            channelConf.logEnabled = (byte)tmpByte;

            //Time stamp di attivazione: (4 bytes) aaaaMMggHHmm oppure 999999999999
            string dateTimeString = values[index++];
            DateTime tmpDT;
            //Questo metodo viene chiamato solo nell'ambito della decodifica di una stringa di comando.
            //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
            //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
            //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
            //l'orario in ZipTime che è in orario remoto. 
            uint? tmpUi = StringToNumbOfSecondsRemoteToDevice(dateTimeString, out tmpDT, "Invalid value {0} for Unix time", false);
            if (tmpUi == null)
                return null;
            channelConf.activationDateTime = (uint)tmpUi;

            //Ore per la riattivazione
            if (string.IsNullOrEmpty(values[index]))
            {
                tmpUi = 0xFFFFFFFF;
                index++;
            }
            else
            {
                tmpUi = StringToUint(values, ref index, "Invalid value {0} for reactivation hours", false);
            }
            if (tmpUi == null)
                return null;
            channelConf.reActivationHours = (uint)tmpUi;

            //Sampling minutes: numero di minuti necessari a riempire una pagina:
            //Una pagina ha un solo record quindi questo coincide col numero di minuti necessario a calcolare un record statistico.
            ushort? tmpUs = StringToUshort(values, ref index, "Invalid value {0} for sampling minutes", false);
            if (tmpUs == null)
                return null;
            channelConf.samplingMinutes = (ushort)tmpUs;

            //Numero di pagine da riempire
            dateTimeString = values[index++];
            tmpUi = StringToNumbOfPagesStat(dateTimeString, tmpDT, channelConf.samplingMinutes, "Invalid value {0} for end registration parameter", false);
            if (tmpUi == null)
                return null;
            channelConf.endRegistration = (uint)tmpUi;

            return channelConf;
        }

        protected virtual MissionsLogEContConfChannel ParseValuesToContConf(string[] values)
        {
            int index = 1; //il primo è già stato letto
            MissionsLogEContConfChannel channelConf = new MissionsLogEContConfChannel(deviceType);
            channelConf.qualifier = (byte)TShieldFieldQualifier.Update;

            //Attivazione canale
            Func<byte, bool> errorCondition = b => (b != 0) && (b != 1);
            byte? tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} channel enabling", errorCondition, false);
            if (tmpByte == null)
                return null;
            channelConf.logEnabled = (byte)tmpByte;

            //Time stamp di attivazione: (4 bytes) aaaaMMggHHmm oppure 999999999999
            string dateTimeString = values[index++];
            DateTime dtStart;
            //Questo metodo viene chiamato solo nell'ambito della decodifica di una stringa di comando.
            //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
            //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
            //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
            //l'orario in ZipTime che è in orario remoto. 
            uint? tmpUi = StringToNumbOfSecondsRemoteToDevice(dateTimeString, out dtStart, "Invalid value {0} for Unix time", false);
            if (tmpUi == null)
                return null;
            channelConf.activationDateTime = (uint)tmpUi;

            //Number of samples per page non arriva dalla interfaccia grafica e lo imposto io a 60
            channelConf.numberOfSamples = 60;

            //Ora per la riattivazione
            if (string.IsNullOrEmpty(values[index]))
            {
                tmpUi = 0xFFFFFF;
                index++;
            }
            else
            {
                Func<uint, bool> uiErrorCondition = ui => (ui > 0xFFFFFF);
                tmpUi = StringToUintWithCheck(values, ref index, "Invalid value {0} for reactivation hours", uiErrorCondition, false);
            }
            if (tmpUi == null)
                return null;
            channelConf.reActivationHours = (uint)tmpUi;

            //Sampling minutes
            ushort? tmpUs = StringToUshort(values, ref index, "Invalid value {0} for sampling minutes", false);
            if (tmpUs == null)
                return null;
            channelConf.samplingSeconds = (ushort)tmpUs;

            //Numero di pagine da riempire
            dateTimeString = values[index++];
            tmpUi = StringToNumbOfPagesCont(dateTimeString, dtStart, channelConf.samplingSeconds, "Invalid value {0} for end registration parameter", false);
            if (tmpUi == null)
                return null;
            channelConf.endRegistration = (uint)tmpUi;

            return channelConf;
        }

        private MissionsLogEStatConfChannel GetDisabStatConf()
        {
            MissionsLogEStatConfChannel retVal = new MissionsLogEStatConfChannel(deviceType);

            retVal.qualifier = (byte)TShieldFieldQualifier.Update;
            retVal.logEnabled = 0; //Disabilitato
            retVal.activationDateTime = 0xFFFFFFFF;
            retVal.reActivationHours = 0xFFFFFFFF;
            retVal.samplingMinutes = 0;
            retVal.endRegistration = 0;
            return retVal;
        }

        private MissionsLogEContConfChannel GetDisabContConf()
        {
            MissionsLogEContConfChannel retVal = new MissionsLogEContConfChannel(deviceType);

            retVal.qualifier = (byte)TShieldFieldQualifier.Update;
            retVal.logEnabled = 0; //Disabilitato
            retVal.activationDateTime = 0xFFFFFFFF;
            retVal.numberOfSamples = 0;
            retVal.reActivationHours = 0xFFFFFF;
            retVal.samplingSeconds = 0;
            retVal.endRegistration = 0;
            return retVal;
        }

        protected List<EnigmaCmdData> DisabAllContLogs()
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaStructure currStruct;
            EnigmaCmdData cmdData;
            for (byte i = (byte)(EnigmaStructID.MissionsLogEContGroup1); i <= (byte)(EnigmaStructID.MissionsLogEContGroup3); i++)
            {
                currStruct = EnigmaStructure.CreateEnigmaStructure((EnigmaStructID)i, deviceType);
                for (int j = 0; j < 4; j++)
                {
                    ((MissionsLogEContConfStructure)currStruct).channels[j] = GetDisabContConf();
                }
                cmdData = new EnigmaCmdData();
                cmdData.StructType = (EnigmaStructID)i;
                cmdData.StructToSend = currStruct;
                retVal.Add(cmdData);
            }
            return retVal;
        }

        protected List<EnigmaCmdData> DisabAllStatLogs()
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaStructure currStruct;
            EnigmaCmdData cmdData;
            for (byte i = (byte)(EnigmaStructID.MissionsLogEStatGroup1); i <= (byte)(EnigmaStructID.MissionsLogEStatGroup3); i++)
            {
                currStruct = EnigmaStructure.CreateEnigmaStructure((EnigmaStructID)i, deviceType);
                for (int j = 0; j < 4; j++)
                {
                    ((MissionsLogEStatConfStructure)currStruct).channels[j] = GetDisabStatConf();
                }
                cmdData = new EnigmaCmdData();
                cmdData.StructType = (EnigmaStructID)i;
                cmdData.StructToSend = currStruct;
                retVal.Add(cmdData);
            }
            return retVal;
        }

        protected List<EnigmaCmdData> ConfigStatLogs(byte[] channels, MissionsLogEStatConfChannel channelConf)
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();

            EnigmaStructID currentId;
            byte structIndex = 0;
            EnigmaStructure currStruct;
            EnigmaCmdData[] cmds;
            EnigmaCmdData cmdData;
            int channelIndex;
            foreach (byte channel in channels)
            {
                structIndex = (byte)((channel - 1) / 4);
                channelIndex = (channel - 1) % 4;
                currentId = (EnigmaStructID)((byte)EnigmaStructID.MissionsLogEStatGroup1 + structIndex);
                cmds = retVal.Where(ecd => ecd.StructType == currentId).ToArray();
                if ((cmds == null) || (cmds.Length == 0))
                {
                    currStruct = EnigmaStructure.CreateEnigmaStructure(currentId, deviceType);
                    ((MissionsLogEStatConfStructure)currStruct).channels[channelIndex] = channelConf.Clone();
                    cmdData = new EnigmaCmdData();
                    cmdData.StructType = currentId;
                    cmdData.StructToSend = currStruct;
                    retVal.Add(cmdData);
                }
                else if (cmds.Length == 1)
                {
                    currStruct = cmds[0].StructToSend;
                    ((MissionsLogEStatConfStructure)currStruct).channels[channelIndex] = channelConf.Clone();
                }
                else
                {
                    throw new Exception($"There are too many ({cmds.Length}) commands with same structure id {currentId}");
                }
            }
            return retVal;
        }

        protected List<EnigmaCmdData> ConfigContLogs(byte[] channels, MissionsLogEContConfChannel channelConf)
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();

            EnigmaStructID currentId;
            byte structIndex = 0;
            EnigmaStructure currStruct;
            EnigmaCmdData[] cmds;
            EnigmaCmdData cmdData;
            int channelIndex;
            foreach (byte channel in channels)
            {
                structIndex = (byte)((channel - 1) / 4);
                channelIndex = (channel - 1) % 4;
                currentId = (EnigmaStructID)((byte)EnigmaStructID.MissionsLogEContGroup1 + structIndex);
                cmds = retVal.Where(ecd => ecd.StructType == currentId).ToArray();
                if ((cmds == null) || (cmds.Length == 0))
                {
                    currStruct = EnigmaStructure.CreateEnigmaStructure(currentId, deviceType);
                    ((MissionsLogEContConfStructure)currStruct).channels[channelIndex] = channelConf.Clone();
                    cmdData = new EnigmaCmdData();
                    cmdData.StructType = currentId;
                    cmdData.StructToSend = currStruct;
                    retVal.Add(cmdData);
                }
                else if (cmds.Length == 1)
                {
                    currStruct = cmds[0].StructToSend;
                    ((MissionsLogEContConfStructure)currStruct).channels[channelIndex] = channelConf.Clone();
                }
                else
                {
                    throw new Exception($"There are too many ({cmds.Length}) commands with same structure id {currentId}");
                }
            }
            return retVal;
        }

        protected List<EnigmaCmdData> ConfigStatLogsAndDisableUnconfigured(byte[] channels, MissionsLogEStatConfChannel channelConf)
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            List<EnigmaCmdData> cmdList1 = new List<EnigmaCmdData>();
            List<EnigmaCmdData> cmdList2 = new List<EnigmaCmdData>();

            EnigmaStructID currentId;
            byte structIndex = 0;
            EnigmaStructure currStruct;
            EnigmaCmdData[] cmds;
            EnigmaCmdData cmdData;
            int channelIndex;
            for (byte channel = 1; channel <= 12; channel++)
            {
                structIndex = (byte)((channel - 1) / 4);
                channelIndex = (channel - 1) % 4;
                currentId = (EnigmaStructID)((byte)EnigmaStructID.MissionsLogEStatGroup1 + structIndex);
                cmds = cmdList1.Where(ecd => ecd.StructType == currentId).ToArray();
                if ((cmds == null) || (cmds.Length == 0))
                {
                    currStruct = EnigmaStructure.CreateEnigmaStructure(currentId, deviceType);
                    cmdData = new EnigmaCmdData();
                    cmdData.StructType = currentId;
                    cmdData.StructToSend = currStruct;
                    cmdList1.Add(cmdData);
                }
                else if (cmds.Length == 1)
                {
                    currStruct = cmds[0].StructToSend;
                }
                else
                {
                    throw new Exception($"There are too many ({cmds.Length}) commands with same structure id {currentId}");
                }

                if (channels.Contains(channel))
                {
                    ((MissionsLogEStatConfStructure)currStruct).channels[channelIndex] = channelConf.Clone();
                }
                else
                {
                    ((MissionsLogEStatConfStructure)currStruct).channels[channelIndex] = GetDisabStatConf();
                }
            }

            //Aggiungo i tre comandi per disabilitare tutti i log continui 
            cmdList1.AddRange(DisabAllContLogs());

            //Nella lista dei comandi metto prima quelli per disabilitare il log continui e poi quelli per abilitare gli statistici 
            retVal.AddRange(cmdList2);
            retVal.AddRange(cmdList1);

            return retVal;
        }


        protected List<EnigmaCmdData> ConfigContLogsAndDisableUnconfigured(byte[] channels, MissionsLogEContConfChannel channelConf)
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            List<EnigmaCmdData> cmdList1 = new List<EnigmaCmdData>();
            List<EnigmaCmdData> cmdList2 = new List<EnigmaCmdData>();

            EnigmaStructID currentId;
            byte structIndex = 0;
            EnigmaStructure currStruct;
            EnigmaCmdData[] cmds;
            EnigmaCmdData cmdData;
            int channelIndex;
            for (byte channel = 1; channel <= 12; channel++)
            {
                structIndex = (byte)((channel - 1) / 4);
                channelIndex = (channel - 1) % 4;
                currentId = (EnigmaStructID)((byte)EnigmaStructID.MissionsLogEContGroup1 + structIndex);
                cmds = cmdList1.Where(ecd => ecd.StructType == currentId).ToArray();
                if ((cmds == null) || (cmds.Length == 0))
                {
                    currStruct = EnigmaStructure.CreateEnigmaStructure(currentId, deviceType);
                    cmdData = new EnigmaCmdData();
                    cmdData.StructType = currentId;
                    cmdData.StructToSend = currStruct;
                    cmdList1.Add(cmdData);
                }
                else if (cmds.Length == 1)
                {
                    currStruct = cmds[0].StructToSend;
                }
                else
                {
                    throw new Exception($"There are too many ({cmds.Length}) commands with same structure id {currentId}");
                }

                if (channels.Contains(channel))
                {
                    ((MissionsLogEContConfStructure)currStruct).channels[channelIndex] = channelConf.Clone();
                }
                else
                {
                    ((MissionsLogEContConfStructure)currStruct).channels[channelIndex] = GetDisabContConf();
                }
            }

            //Aggiungo i tre comandi per disabilitare tutti i log continui 
            cmdList2.AddRange(DisabAllStatLogs());

            //Nella lista dei comandi metto prima quelli per disabilitare il log statistici e poi quelli per abilitare i continui
            retVal.AddRange(cmdList2);
            retVal.AddRange(cmdList1);

            return retVal;
        }

        #endregion

        #region Metodi di aiuto generici

        protected float? StringToFloatWithCheck(string[] values, int index, string errorMsg, Func<float, bool> errorCondition)
        {
            float retValue = 0;
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (!float.TryParse(values[index], out retValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }

                if (errorCondition(retValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            return retValue;
        }

        protected byte? StringToByte(string[] values, ref int index, string errorMsg)
        {
            byte retVal = 0;
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (!byte.TryParse(values[index], out retVal))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            index++;
            return retVal;
        }

        protected byte[] StringToUshortBa(string[] values, ref int index, string errorMsg, bool emptyStringAccepted)
        {
            //byte[] retVal = new byte[2];
            ushort usValue = 0;
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (!ushort.TryParse(values[index], out usValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            else
            {
                if (!emptyStringAccepted)
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            index++;

            byte[] retVal = BitConverter.GetBytes(usValue);
            Array.Reverse(retVal);
            return retVal;
        }

        protected ushort? StringToUshortWithCheck(string[] values, ref int index, string errorMsg, Func<ushort, bool> errorCondition)
        {
            ushort retValue = 0;
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (!ushort.TryParse(values[index], out retValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }

                if (errorCondition(retValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            index++;
            return retValue;
        }

        protected ushort? StringToUshort(string[] values, ref int index, string errorMsg, bool emptyStringAccepted)
        {
            ushort retValue = 0;
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (!ushort.TryParse(values[index], out retValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            else
            {
                if (!emptyStringAccepted)
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            index++;
            return retValue;
        }

        protected byte[] StringToUshortBaWithCheck(string[] values, ref int index, string errorMsg, Func<ushort, bool> errorCondition)
        {
            ushort usValue = 0;
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (!ushort.TryParse(values[index], out usValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }

                if (errorCondition(usValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            index++;
            byte[] retVal = BitConverter.GetBytes(usValue);
            Array.Reverse(retVal);
            return retVal;
        }

        protected byte? StringToByteWithCheck(string[] values, ref int index, string errorMsg, Func<byte, bool> errorCondition)
        {
            byte retValue = 0;
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (!byte.TryParse(values[index], out retValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }

                if (errorCondition(retValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            index++;
            return retValue;
        }

        protected byte? StringToByteWithCheck(string[] values, ref int index, string errorMsg, Func<byte, bool> errorCondition, bool emptyStringAccepted)
        {
            byte retValue = 0;
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (!byte.TryParse(values[index], out retValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }

                if (errorCondition(retValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            else
            {
                if (!emptyStringAccepted)
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            index++;
            return retValue;
        }

        protected uint? StringToUint(string[] values, ref int index, string errorMsg, bool emptyStringAccepted)
        {
            uint uiValue = 0;
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (!uint.TryParse(values[index], out uiValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            else
            {
                if (!emptyStringAccepted)
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            index++;
            return uiValue;
        }

        protected uint? StringToUintWithCheck(string[] values, ref int index, string errorMsg, Func<uint, bool> errorCondition, bool emptyStringAccepted)
        {
            uint uiValue = 0;
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (!uint.TryParse(values[index], out uiValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }

                if (errorCondition(uiValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            else
            {
                if (!emptyStringAccepted)
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            index++;
            return uiValue;
        }

        protected byte[] StringToUintBaWithCheck(string[] values, ref int index, string errorMsg, Func<uint, bool> errorCondition, bool emptyStringAccepted)
        {
            uint uiValue = 0;
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (!uint.TryParse(values[index], out uiValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }

                if (errorCondition(uiValue))
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            else
            {
                if (!emptyStringAccepted)
                {
                    ErrorMessage = string.Format(errorMsg, values[index]);
                    return null;
                }
            }
            index++;
            byte[] retVal = BitConverter.GetBytes(uiValue);
            Array.Reverse(retVal);
            return retVal;
        }

        //Riporta la conversione da stringa a dataTime.
        //Non apporta la correzione da remoto a device o da locale a device perchè potrebbe 
        //essere necessario uno o l'altro tipo di correzione secondo i casi.
        protected virtual DateTime? StringToDateTime(string dtString)
        {
            DateTime? retVal = null;
            if (dtString.Length != 12)
            {
                return null;
            }

            try
            {
                retVal = DateTime.ParseExact(dtString, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
            }
            catch
            {
                return null;
            }
            return retVal;
        }

        //Riporta la conversione da stringa a dataTime.
        //Apporta anche la correzione da remoto a device. Utile per i comandi.
        protected virtual DateTime? StringToDateTimeRemoteToDevice(string dtString)
        {
            DateTime? tmpDt = StringToDateTime(dtString);
            if (tmpDt.HasValue)
            {
                tmpDt = activeStrategy.enigmaDataManager.BaseTime.ConvertRemoteToDeviceTime(tmpDt.Value);
                if (tmpDt == DateTime.MinValue)
                {
                    tmpDt = null;
                }
            }
            return tmpDt;
        }



        protected virtual uint? StringToNumbOfSecondsRemoteToDevice(string dtString, out DateTime dt, string errorMsg, bool emptyStringAccepted)
        {
            uint uiValue = 0;
            dt = DateTime.MinValue;
            if (!string.IsNullOrEmpty(dtString))
            {
                if (dtString.StartsWith("9999"))
                {
                    return 0xFFFFFFFF;
                }

                //Questo metodo viene chiamato solo nell'ambito della decodifica di una stringa di comando.
                //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
                //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
                //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
                //l'orario in ZipTime che è in orario remoto.
                DateTime? tmpDt = StringToDateTimeRemoteToDevice(dtString);
                if (tmpDt.HasValue)
                {
                    dt = tmpDt.Value;
                }
                else
                {
                    ErrorMessage = string.Format(errorMsg, dtString);
                    return null;
                }

                //ATTENZIONE!! Nel NEXT non è uno UnixTime ma è uno ZipTime 
                //return (uint?)CalendarHelper.DateTimeToUnixTime(dt);

                DateTime refDateTime = new DateTime(2000, 01, 01);
                if (refDateTime > dt)
                    return null;

                return (uint?)(dt - refDateTime).TotalSeconds;
            }
            else
            {
                if (!emptyStringAccepted)
                {
                    ErrorMessage = string.Format(errorMsg, dtString);
                    return null;
                }
            }
            return uiValue;
        }


        private uint? StringToNumbOfPagesStat(string dtString, DateTime dtStart, ushort pageMinutes, string errorMsg, bool emptyStringAccepted)
        {
            uint pages = 0;
            if (!string.IsNullOrEmpty(dtString))
            {
                if (dtString.StartsWith("9999"))
                {
                    return 0xFFFFFFFF;
                }

                //Questo metodo viene chiamato solo nell'ambito della decodifica di una stringa di comando.
                //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
                //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
                //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
                //l'orario in ZipTime che è in orario remoto.
                DateTime? dtEnd = StringToDateTimeRemoteToDevice(dtString);
                if (!dtEnd.HasValue)
                {
                    ErrorMessage = string.Format(errorMsg, dtString);
                    return null;
                }

                double intervalMinutes = (dtEnd.Value - dtStart).TotalMinutes;
                pages = (ushort)(intervalMinutes / pageMinutes);
            }
            else
            {
                if (!emptyStringAccepted)
                {
                    ErrorMessage = string.Format(errorMsg, dtString);
                    return null;
                }
            }
            return pages;
        }

        private uint? StringToNumbOfPagesCont(string dtString, DateTime dtStart, ushort samplingSeconds, string errorMsg, bool emptyStringAccepted)
        {
            uint pages = 0;
            if (!string.IsNullOrEmpty(dtString))
            {
                if (dtString.StartsWith("9999"))
                {
                    return 0xFFFFFFFF;
                }

                //Questo metodo viene chiamato solo nell'ambito della decodifica di una stringa di comando.
                //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
                //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
                //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
                //l'orario in ZipTime che è in orario remoto. 
                DateTime? dtEnd = StringToDateTimeRemoteToDevice(dtString);
                if (!dtEnd.HasValue)
                {
                    ErrorMessage = string.Format(errorMsg, dtString);
                    return null;
                }

                double intervalSeconds = (dtEnd.Value - dtStart).TotalSeconds;
                double samples = intervalSeconds / samplingSeconds;
                double samplesPerPage = 60;
                pages = (ushort)(samples / samplesPerPage);
            }
            else
            {
                if (!emptyStringAccepted)
                {
                    ErrorMessage = string.Format(errorMsg, dtString);
                    return null;
                }
            }
            return pages;
        }

        #endregion
    }

    #region Classi per passare i parametri dei comandi di procedura

    public class ReadLogCmdDataStruct
    {
        public DateTime DtStart;
        public DateTime DtEnd;
        public MissionType LogType;
    }

    public class FirmwareCmdDataStruct
    {
        public string FirmwareFileName;
        public string FirmwareVersion;
        public byte[] FirmwareMac;
        public DateTime? ActivationDate;
        public StatoComando Esito;

        public FirmwareCmdDataStruct()
        {
            Esito = StatoComando.Ok;
            //firmwareMac = new byte[16];
        }
    }

    #endregion

    //Se serve anche nel DataManager deve essere spostata nell'ObjectInfo. Ma non credo che serva nel DataManager
    public class EnigmaCmdData : BaseCommandFromMDM
    {
        public EnigmaStructID StructType;
        public EnigmaStructure StructToSend;

        public bool ProcedureCommand = false;
        public MdmCommand MdmCommand;
        public object ProcedureData;
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                              C L O C K    H A N D L E R S                                          ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class ClockHandlerEnigma : ClockHandler
    {
        public ClockHandlerEnigma(EnigmaSocketRxStrategy ActiveStrategy) : base(ActiveStrategy) { }

        public IStrategyResult currentStrategyResult;

        public override bool ReadClockSyncroInfo(out TimeSpan TimeDifference, out TimeSpan NetLag, out ClockValue cv)
        {
            cv = null;
            IStrategyResult sr = currentStrategyResult ?? SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.Drone);
            DateTime UtcTimeOfSend = DateTime.UtcNow;
            //Richiedo l'orario richiedendo la struttura 
            if (!(ActiveStrategy as EnigmaSocketRxStrategy).AskForEnigmaObject(EnigmaObject.DateTime, 0, sr))
            {
                TimeDifference = NetLag = TimeSpan.Zero;
                return false;
            }
            DateTime UtcTimeOfReceive = DateTime.UtcNow;
            //L'ora riportata nella struttura "Stato del dispositivo" (0x62) è in UTC per il drone e locale per NEXT

            LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} Received clock (device): {sr.InternalInfo.clockValue.When}");
            DateTime remoteDateTime = ((EnigmaSocketRxStrategy)ActiveStrategy).enigmaDataManager.BaseTime.ConvertDeviceToRemoteTime(sr.InternalInfo.clockValue.When);
            TimeDifference = ((EnigmaSocketRxStrategy)ActiveStrategy).enigmaDataManager.BaseTime.ConvertRemoteToUTC(remoteDateTime) - UtcTimeOfReceive;
            NetLag = TimeSpan.FromTicks(Math.Min((UtcTimeOfReceive - UtcTimeOfSend).Ticks / 2, MAX_TICKS_FOR_LAG)); //Limito al massimo a 5 secondi la latenza introdotta dalla rete (non vorrei cattiva influenza dai retry)
            return true;
        }

        protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
        {

            double unix = EpochLibrary.Unix.FromDateTime(DateTime.UtcNow + NetLag);

            LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} Try to set time...");

            ActionSincroClockStruct ascs = (ActionSincroClockStruct)EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.ActionSincroClock, ((EnigmaSocketRxStrategy)ActiveStrategy).deviceType);
            // Attenzione che l'orario deve essere UTC per DK e locale per NEXT
            DateTime SyncroDateTime;

            DateTime RemoteDateTime = ((EnigmaSocketRxStrategy)ActiveStrategy).enigmaDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow + NetLag);
            SyncroDateTime = ((EnigmaSocketRxStrategy)ActiveStrategy).enigmaDataManager.BaseTime.ConvertRemoteToDeviceTime(RemoteDateTime);

            ascs.SetValue(EnigmaObject.CorrectYear, 0, (ushort)SyncroDateTime.Year);
            ascs.SetValue(EnigmaObject.CorrectMonth, 0, (byte)SyncroDateTime.Month);
            ascs.SetValue(EnigmaObject.CorrectDay, 0, (byte)SyncroDateTime.Day);
            ascs.SetValue(EnigmaObject.CorrectHour, 0, (byte)SyncroDateTime.Hour);
            ascs.SetValue(EnigmaObject.CorrectMinute, 0, (byte)SyncroDateTime.Minute);
            ascs.SetValue(EnigmaObject.CorrectSecond, 0, (byte)SyncroDateTime.Second);

            if ((ActiveStrategy as EnigmaSocketRxStrategy).ExecEnigmaAction(ascs))
            {
                LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} ... success! Clock: {SyncroDateTime}");
                return true;
            }

            return false;
        }
    }

    public class EnigmaDumper
    {
        protected EnigmaDeviceType deviceType;
        public EnigmaDumper(EnigmaDeviceType deviceType)
        {
            this.deviceType = deviceType;
        }

        public static EnigmaDumper GetDumper(EnigmaDeviceType deviceType)
        {
            switch (deviceType)
            {
                case EnigmaDeviceType.NXT:
                    return new EnigmaDumper(deviceType);

                case EnigmaDeviceType.DK:
                    return new EnigmaDumperDk(deviceType);
            }
            return null;
        }

        public void PrintChannelsConf(IStrategyResult sr)
        {
            string toDump = GetChannelConfString(sr);
            LoggerManager.Debug(toDump);
        }

        public virtual string GetChannelConfString(IStrategyResult sr)
        {
            if (((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).ChannelsConfiguration.Count == 0)
                return string.Empty;

            string[] strings = new string[] { "Channel", "Activation", "Sampling Interval", "Millis", "ADC Sampling Rate", "ADC Samples", "Alarm Activation", "Alarm Delay", "Min Th Act",
                "Min Th Val", "Min Th Hist Act", "Min Th Hist", "Max Th Act", "Max Th Val", "Max Th Hist Act", "Max Th Hist", "Alarm Del. Delay", "ADC Gain"};


            int[] maxLenths = new int[strings.Length];
            for (int i = 0; i < strings.Length; i++)
            {
                maxLenths[i] = Math.Max(maxLenths[i], strings[i].Length);
            }

            foreach (ChannelConfiguration cc in ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).ChannelsConfiguration)
            {
                maxLenths[0] = Math.Max(maxLenths[0], cc.channelNumber.ToString().Length);
                maxLenths[1] = Math.Max(maxLenths[1], cc.activation.ToString().Length);
                maxLenths[2] = Math.Max(maxLenths[2], cc.samplingInterval.ToString().Length);
                maxLenths[3] = Math.Max(maxLenths[3], cc.millisBeforeSampling.ToString().Length);
                maxLenths[4] = Math.Max(maxLenths[4], cc.samplingRate.ToString().Length);
                maxLenths[5] = Math.Max(maxLenths[5], cc.samplesForAverage.ToString().Length);
                maxLenths[6] = Math.Max(maxLenths[6], cc.alarmActivation.ToString().Length);
                maxLenths[7] = Math.Max(maxLenths[7], cc.alarmDelay.ToString().Length);
                maxLenths[8] = Math.Max(maxLenths[8], cc.minThresholdActivation.ToString().Length);
                maxLenths[9] = Math.Max(maxLenths[9], cc.minThresholdValue.ToString().Length);
                maxLenths[10] = Math.Max(maxLenths[10], cc.minThresholdHistActivation.ToString().Length);
                maxLenths[11] = Math.Max(maxLenths[11], cc.minThresholdHisteresys.ToString().Length);
                maxLenths[12] = Math.Max(maxLenths[12], cc.maxThresholdActivation.ToString().Length);
                maxLenths[13] = Math.Max(maxLenths[13], cc.maxThresholdValue.ToString().Length);
                maxLenths[14] = Math.Max(maxLenths[14], cc.maxThresholdHistActivation.ToString().Length);
                maxLenths[15] = Math.Max(maxLenths[15], cc.maxThresholdHisteresys.ToString().Length);
                maxLenths[16] = Math.Max(maxLenths[16], cc.alarmDeletionDelay.ToString().Length);
                maxLenths[17] = Math.Max(maxLenths[17], cc.adcGain.ToString().Length);
            }

            for (int i = 0; i < strings.Length; i++)
            {
                maxLenths[i] = maxLenths[i] + 3;
            }

            StringBuilder channelConfStatus = new StringBuilder();

            string header = Environment.NewLine;
            for (int i = 0; i < strings.Length; i++)
            {
                header += strings[i].PadRight(maxLenths[i]);
            }

            channelConfStatus.Append(header + Environment.NewLine);

            string line = string.Empty;

            foreach (ChannelConfiguration cc in ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).ChannelsConfiguration)
            {
                line = string.Empty;
                line = cc.channelNumber.ToString().PadRight(maxLenths[0]) +
                    (cc.activation == 0 ? "Disabled" : "Enabled").PadRight(maxLenths[1]) +
                    cc.samplingInterval.ToString().PadRight(maxLenths[2]) +
                    cc.millisBeforeSampling.ToString().PadRight(maxLenths[3]) +
                    cc.samplingRate.ToString().PadRight(maxLenths[4]) +
                    cc.samplesForAverage.ToString().PadRight(maxLenths[5]) +
                    cc.alarmActivation.ToString().PadRight(maxLenths[6]) +
                    cc.alarmDelay.ToString().PadRight(maxLenths[7]) +
                    cc.minThresholdActivation.ToString().PadRight(maxLenths[8]) +
                    cc.minThresholdValue.ToString().PadRight(maxLenths[9]) +
                    cc.minThresholdHistActivation.ToString().PadRight(maxLenths[10]) +
                    cc.minThresholdHisteresys.ToString().PadRight(maxLenths[11]) +
                    cc.maxThresholdActivation.ToString().PadRight(maxLenths[12]) +
                    cc.maxThresholdValue.ToString().PadRight(maxLenths[13]) +
                    cc.maxThresholdHistActivation.ToString().PadRight(maxLenths[14]) +
                    cc.maxThresholdHisteresys.ToString().PadRight(maxLenths[15]) +
                    cc.alarmDeletionDelay.ToString().PadRight(maxLenths[16]) +
                    cc.adcGain.ToString().PadRight(maxLenths[17]) +
                    Environment.NewLine;

                channelConfStatus.Append(line);
            }

            return channelConfStatus.ToString();
        }

        public virtual void PrintMissionsConf(IStrategyResult sr)
        {
            PrintMissionContConf((sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).Missions.Where(t => (t.MissionType == MissionType.Continuous)).ToList());
            PrintMissionStatConf((sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).Missions.Where(t => (t.MissionType == MissionType.Statistic)).ToList());
        }

        private void PrintMissionContConf(List<MissionConfiguration> lMC)
        {
            string statoMissione = GetMissionContConfString(lMC);
            LoggerManager.Debug(statoMissione);
        }

        private void PrintMissionStatConf(List<MissionConfiguration> lMC)
        {
            string statoMissione = GetMissionStatConfString(lMC);
            LoggerManager.Debug(statoMissione);
        }

        private string GetMissionContConfString(List<MissionConfiguration> lmc)
        {
            if ((lmc == null) || (lmc.Count == 0))
                return string.Empty;

            string[] strings = new string[] { "Channel", "Status", "Type", "Start", "End", "Reactivation", "Sampling", "Number of samples" };

            int[] maxLenths = new int[strings.Length];
            for (int i = 0; i < strings.Length; i++)
            {
                maxLenths[i] = Math.Max(maxLenths[i], strings[i].Length);
            }

            foreach (MissionConfiguration MC in lmc)
            {
                maxLenths[0] = Math.Max(maxLenths[0], MC.channelNumber.ToString().Length);
                maxLenths[1] = Math.Max(maxLenths[1], MC.Enable.ToString().Length);
                maxLenths[2] = Math.Max(maxLenths[2], MC.MissionType.ToString().Length);
                maxLenths[3] = Math.Max(maxLenths[3], MC.activationDateTime.HasValue ? (ConvertDateTimeToString(MC.activationDateTime.Value, deviceType) + " (UTC)").Length : "0xFFFFFFFF".Length);
                maxLenths[4] = Math.Max(maxLenths[4], MC.endRegistration.HasValue ? (ConvertDateTimeToString(MC.endRegistration.Value, deviceType) + " (UTC)").Length : "0x00000000".Length);
                maxLenths[5] = Math.Max(maxLenths[5], Reactivation(MC.reActivationHours).Length);
                maxLenths[6] = Math.Max(maxLenths[6], MC.sampling.ToString().Length);
                maxLenths[7] = Math.Max(maxLenths[7], MC.numberOfSamples.ToString().Length);
            }

            for (int i = 0; i < strings.Length; i++)
            {
                maxLenths[i] = maxLenths[i] + 3;
            }

            StringBuilder statoMissione = new StringBuilder();

            string header = Environment.NewLine;
            for (int i = 0; i < strings.Length; i++)
            {
                header += strings[i].PadRight(maxLenths[i]);
            }

            statoMissione.Append(header + Environment.NewLine);

            string line = string.Empty;

            foreach (MissionConfiguration mc in lmc)
            {
                line = string.Empty;
                line = mc.channelNumber.ToString().PadRight(maxLenths[0]) + mc.Enable.ToString().PadRight(maxLenths[1]) + mc.MissionType.ToString().PadRight(maxLenths[2]) +
                    (mc.activationDateTime.HasValue ? (ConvertDateTimeToString(mc.activationDateTime.Value, deviceType) + " (UTC)").PadRight(maxLenths[3]) : "0xFFFFFFFF".PadRight(maxLenths[3])) +
                    (mc.endRegistration.HasValue ? (ConvertDateTimeToString(mc.endRegistration.Value, deviceType) + " (UTC)").PadRight(maxLenths[4]) : "0x00000000".PadRight(maxLenths[4])) +
                    Reactivation(mc.reActivationHours).PadRight(maxLenths[5]) + mc.sampling.ToString().PadRight(maxLenths[6]) + mc.numberOfSamples.ToString().PadRight(maxLenths[6]) +
                    Environment.NewLine;

                statoMissione.Append(line);
            }
            return statoMissione.ToString();
        }

        public string GetMissionStatConfString(List<MissionConfiguration> lmc)
        {
            if ((lmc == null) || (lmc.Count == 0))
                return string.Empty;

            string[] strings = new string[] { "Channel", "Status", "Type", "Start", "End", "Reactivation", "Sampling" };

            int[] maxLenths = new int[strings.Length];
            for (int i = 0; i < strings.Length; i++)
            {
                maxLenths[i] = Math.Max(maxLenths[i], strings[i].Length);
            }

            foreach (MissionConfiguration mc in lmc)
            {
                maxLenths[0] = Math.Max(maxLenths[0], mc.channelNumber.ToString().Length);
                maxLenths[1] = Math.Max(maxLenths[1], mc.Enable.ToString().Length);
                maxLenths[2] = Math.Max(maxLenths[2], mc.MissionType.ToString().Length);
                maxLenths[3] = Math.Max(maxLenths[3], mc.activationDateTime.HasValue ? (ConvertDateTimeToString(mc.activationDateTime.Value, deviceType) + " (UTC)").Length : "0xFFFFFFFF".Length);
                maxLenths[4] = Math.Max(maxLenths[4], ((deviceType == EnigmaDeviceType.DK) ? (mc.endRegistration.HasValue ? (ConvertDateTimeToString(mc.endRegistration.Value, deviceType) + " (UTC)") : "0x00000000") : mc.endRegistration.ToString()).Length);
                maxLenths[5] = Math.Max(maxLenths[5], Reactivation(mc.reActivationHours).Length);
                maxLenths[6] = Math.Max(maxLenths[6], mc.sampling.ToString().Length);
            }

            for (int i = 0; i < strings.Length; i++)
            {
                maxLenths[i] = maxLenths[i] + 3;
            }

            StringBuilder statoMissione = new StringBuilder();

            string header = Environment.NewLine;
            for (int i = 0; i < strings.Length; i++)
            {
                header += strings[i].PadRight(maxLenths[i]);
            }

            statoMissione.Append(header + Environment.NewLine);

            string line = string.Empty;
            foreach (MissionConfiguration MC in lmc)
            {
                line = string.Empty;
                line = MC.channelNumber.ToString().PadRight(maxLenths[0]) + MC.Enable.ToString().PadRight(maxLenths[1]) + MC.MissionType.ToString().PadRight(maxLenths[2]) +
                    (MC.activationDateTime.HasValue ? (ConvertDateTimeToString(MC.activationDateTime.Value, deviceType) + " (UTC)").PadRight(maxLenths[3]) : "0xFFFFFFFF".PadRight(maxLenths[3])) +
                    ((deviceType == EnigmaDeviceType.DK) ? (MC.endRegistration.HasValue ? (ConvertDateTimeToString(MC.endRegistration.Value, deviceType) + " (UTC)") : "0x00000000") : MC.endRegistration.ToString()).PadRight(maxLenths[4]) +
                    Reactivation(MC.reActivationHours).PadRight(maxLenths[5]) + MC.sampling.ToString().PadRight(maxLenths[6]) + Environment.NewLine;
                statoMissione.Append(line);
            }
            return statoMissione.ToString();
        }

        public static string ConvertDateTimeToString(DateTime? dt, EnigmaDeviceType devType)
        {
            return dt?.ToString("dd/MM/yyyy - HH:mm:ss") ?? string.Empty;
        }

        public string Reactivation(uint udata)
        {
            if (udata == 0xFFFFFFFF)
                return "0xFFFFFFFF";
            else if (udata == 0xFFFFFF)
                return "0xFFFFFF";
            else
                return udata.ToString();
        }

        //Le due implementazioni nelle due classi NON sono identiche.
        //Anche se le CTC sono uguali nei due casi vengono incolonnate secondo quanto descritto nel documento dell'apparato. 
        public void DumpMissionsLogs(IStrategyResult sr)
        {
            string missionString = GetMissionLogsString(sr);
            LoggerManager.Debug($"ID {sr.IDTLT} {missionString}");
        }

        public virtual string GetMissionLogsString(IStrategyResult sr)
        {
            //uint seconds;
            //DateTime? dateTime;
            string line;
            byte[] data;
            StringBuilder sb = new StringBuilder();
            foreach (CTC currCtc in sr.CTCList)
            {
                uint i = 0;
                sb.AppendLine(Environment.NewLine);
                sb.AppendLine("Inizio CTC");
                sb.AppendLine($"CTC.DTIC: {currCtc.DTIC}");
                sb.AppendLine($"CTC.DTFC: {currCtc.DTFC}");

                if (currCtc.TYPS == LogMode.Statistic)
                {
                    data = new byte[19];
                    while (i < currCtc.DAT.Length)
                    {
                        Array.Copy(currCtc.DAT, i, data, 0, 19);
                        line = $"Data: {LogHelper.HexFormat(data)} ";
                        sb.AppendLine(line);
                        i += 19;
                    }
                }
                else
                {
                    uint len = 0;
                    while (i < currCtc.DAT.Length)
                    {
                        len = (uint)Math.Min(currCtc.DAT.Length - i, 120);
                        data = new byte[len];
                        Array.Copy(currCtc.DAT, i, data, 0, len);
                        line = $"Data: {LogHelper.HexFormat(data)} ";
                        sb.AppendLine(line);
                        i += len;
                    }
                }
                sb.AppendLine(string.Empty);
            }

            return sb.ToString();
        }
    }

}
