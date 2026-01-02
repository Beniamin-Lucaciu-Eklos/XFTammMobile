using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class ExplorerDL_Socket_Rx_Strategy : FIO_ECU_Socket_Rx_Strategy
    {
        #region Constructor

        public ExplorerDL_Socket_Rx_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new FIO_ECUDataManager(TimeZoneHelper.OFG_STANDARD_GAS, (TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DST != DSTValue.Disabled); // Il FIO non gestisce il DST nei LOG, per il resto sì!
            ValidSamplePeriods = new List<TimeSpan>();
            //ValidSamplePeriods.Add(TimeSpan.FromHours(1));
            ValidSamplePeriods.Add(TimeSpan.FromMinutes(15));
            ValidSamplePeriods.Add(TimeSpan.FromDays(1));
            //Eventi/Allarmi
            EventLogSet = FIO1EventLogSet;
            AlarmLogSet = FIO1AlarmLogSet;
        }

        #endregion

        #region Public Method

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
#if MAXDEBUG
            LoggerManager.Debug("ID {0} - Begin of strategy", anagrafica.IDTLT);
#endif
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.FIOECU);
            bool someDataCollected = false; //Qui viene indicata la presenza di nuovi dati disponibili
            try
            {
                sr.IDTLT = anagrafica.IDTLT; //<-- Riempire subito questo campo altrimenti il FileStore si arrabbia in fase di scrittura del file se lo trova vuoto
                sr.CommMode = communicationMode;

                sr.AUX = GetDeviceComposition(); //---------------------- Configurazione del dispositivo
                ((FIOECUConf)sr.CurrentDeviceConfiguration).DeviceComposition = sr.AUX;
                anagrafica.Parameters.parameters.AUX = sr.AUX;

                if (((FIOECUConf)sr.CurrentDeviceConfiguration).DeviceComposition == null)
                    return sr;

                LoggerManager.Info("ID {0} - ECU1 availability: {1}", sr.IDTLT, _Protocol.IsECU1Available);

                AskForPeriodicData(sr, ref someDataCollected);  //------------------------------------------------------------ Config & Infos

                sr.MeterInfo.ClockDisplacement = AskForClock(sr.DiagnosticInformation).TotalSeconds;  //----------------------------------------- Clock
                AskForDiagnostica(sr);   //------------------------------------------------------------------------------------- DiagnosticInformation
                AskForDbases(sr, ref someDataCollected);   //------------------------------------------------------------------------ Letture
                AskForEvents(sr, ref someDataCollected);   //------------------------------------------------------------------------- Eventi
                AskForAlarms(sr, ref someDataCollected);   //------------------------------------------------------------------------ Allarmi
                //In fase di Post Process viene creata una strategia di supporto ai dati FAST

                someDataCollected |= SendCommands(sr, new ExplorerDLCommandsFromMDM());   //------------------------------------ Comandi

                if ((!someDataCollected) && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
                {
                    LoggerManager.Info("ID {0} - No new data acquired", anagrafica.IDTLT);
                    sr.CommunicationResult = MeterCommunicationResult.OK_OK;
                }
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info("ID {0} - Terminating strategy: {1}", anagrafica.IDTLT, ex.Message);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", ex, anagrafica.IDTLT, ex.Message);
                if (sr.CommunicationResult == MeterCommunicationResult.OK_OK && executeResult == MeterCommunicationResult.OK_OK)
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding; //quale altro result assegnare?
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error("ID {0} - Strategy terminated for {1}", anagrafica.IDTLT, executeResult);
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        #endregion

        #region Protected Method

        #region Configurazione

        protected override string GetDeviceComposition()
        {
            _Protocol.ValidateFioConfiguration(anagrafica.IDTLT, "0;0;;12453336;");
            return "0;0;;12453336;";
        }

        #endregion

        #region Diagnostica

        protected override bool AskForDiagnostica(IStrategyResult sr)
        {
            LoggerManager.Info("ID {0} - Asking for diagnostic", anagrafica.IDTLT);
            bool bAllDone = false;
            try
            {
                if (executeResult != MeterCommunicationResult.OK_OK)
                {
                    LoggerManager.Debug("ID {0} - Skipping procedure for {1}", sr.IDTLT, executeResult);
                    return bAllDone;
                }

                //ECUx: registro 229 + registro 203 dello slave FIO-ECU System Database per un totale di (16+8) 24 bit (pag 8 e pag 29)
                bAllDone |= StoreObject(new FioMnemonicObject(FIOObjectId.StatusECU, FIOChannel.Line1), sr);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", ex, anagrafica.IDTLT, ex.Message);
            }
            return bAllDone;
        }

        #endregion

        #region Periodic data

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("ID {0} - No periodic meter information gathered from Explored device", anagrafica.IDTLT);
        }

        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("ID {0} - AskForMeterConfigurationParameters", anagrafica.IDTLT);
            try
            {
                if (executeResult != MeterCommunicationResult.OK_OK)
                {
                    LoggerManager.Debug("ID {0} - Skipping procedure for {1}", sr.IDTLT, executeResult);
                    return;
                }
                bResultFilled |= StoreObject(new FioMnemonicObject(FIOObjectId.VersioneFirmware, FIOChannel.Line1), sr);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", ex, anagrafica.IDTLT, ex.Message);
            }
        }

        #endregion

        #region Clock

        /// <summary>
        /// Recupero sfasamenti dell'orologio EXPLORER_DL
        /// </summary>
        /// <returns>Lista con un solo sfasamento</returns>
        protected override List<TimeSpan> ReadClocks()
        {
            List<TimeSpan> ldtResult = new List<TimeSpan>();
            TimeSpan tsResult;
            DateTime singleClock;
            try
            {
                tsResult = TimeSpan.Zero;
                singleClock = ReadClock(FIOObjectId.ClockGet, FIOChannel.Line1);
                if (singleClock != DateTime.MinValue)
                {
                    tsResult = _DataManager.BaseTime.ConvertDeviceToUTC(singleClock) - DateTime.UtcNow;
                }
                ldtResult.Add(tsResult);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - ReadClocks exception {1}", ex, anagrafica.IDTLT, ex.Message);
            }
            return ldtResult;
        }

        /// <summary>
        /// Sincronizzazione dell'orologio
        /// </summary>
        /// <returns>True se non ci sono stati malfunzionamenti</returns>
        protected override bool WriteClocks()
        {
            LoggerManager.Debug("ID {0} - Setting clock", anagrafica.IDTLT);
            bool bResult = false;
            try
            {
                bResult &= WriteClock(new FioMnemonicObject(FIOObjectId.ClockSet, FIOChannel.Line1));
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - WriteClocks exception {1}", ex, anagrafica.IDTLT, ex.Message);
            }
            return bResult;
        }

        #endregion

        #region DBase

        protected override bool AskForDbases(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Info("ID {0} - AskForDbases", anagrafica.IDTLT);
            bool bAllDone = false;
            BufferCacheDbHelper logHelper;
            bResultFilled = false;
            try
            {
                logHelper = new BufferCacheDbHelper(sr.IDTLT, _Protocol, FioLogParameters.vartabTemplateEXPLORER);
                //Il FIO1 ha bisogno di leggere i parametri di linearizzazione perché memorizza nei log solo i valori UInt riportati dal sensore
                StoreObject(new FioMnemonicObject(FIOObjectId.Rec_Analog_In, FIOChannel.Line1), sr);
                bAllDone &= AskDBase(FIOChannel.Line1, ref bResultFilled, FIOModule.ECU1, logHelper);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - AskForDbases exception {1}", ex, anagrafica.IDTLT, ex.Message);
            }
            return bAllDone;
        }

        #endregion

        #region Events

        protected override bool AskForGenericEvents(FIOObjectId[] objSet, IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Info("ID {0} - AskForGenericEvents", anagrafica.IDTLT);
            bool bError = false;
            EventLogHelper LogHelper;
            int nEventi;

            try
            {
                LogHelper = new EventLogHelper(FIOChannel.Line1, objSet);
                nEventi = AskForGenericEvents(LogHelper, sr, true, 0);
                UpdateGenericEventsRequestResult(nEventi, ref bResultFilled, ref bError);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - AskForGenericEvents exception {1}", ex, anagrafica.IDTLT, ex.Message);
            }

            return bError;
        }

        #endregion

        #region EndSession

        //Con l'interprete personalizzato non c'è bisogno di questo override
        //public override void EndSession()
        //{
        //    try
        //    {
        //        LoggerManager.Debug("ID {0} - Sending command END_DATA_COMMUNICATION", anagrafica.IDTLT);
        //        ActivateCommand(new FioMnemonicObject(FIOObjectId.END_DATA_COMMUNICATION));

        //        LoggerManager.Info("ID {0} - End session", anagrafica.IDTLT);
        //        baseProtocol.EndSession(true);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - Exception ending session: {1}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        #endregion

        #endregion
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class ExplorerDLCommandsFromMDM : CommandsFromMDM<FioObjectReport>
    {
        /// <summary>
        /// Esegue la ricerca della stringa Key per verificare se corrisponde ad un Comando implementato, in caso affermativo effettua il
        /// parse dei parametri e prepara la lista di messaggi da inviare per l'esecuzione della richiesta.
        /// In caso di anomalia viene riportato il valore 'null' e la variabile ErrorMessage contiene la descrizione dell'anomalia.
        /// </summary>
        /// <param name="sKey">Comando da implementare</param>
        /// <param name="value">Stringa di parametri</param>
        /// <returns>Se il comando e i parametri sono validi riporta la lista dei messaggi</returns>
        protected override List<FioObjectReport> Encode(MdmCommand CommandCode, string value)
        {
            int iParameterRequired = -1;
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.FIOECU_PATROL:          //FIOECU_PATROL: ushort Freq, ushort Calls, ushort Interval, ushort Day, ushort Hour, ushort Minute
                        iParameterRequired = 6;
                        if (sValues.Length == 6)
                        {
                            ushort usFrequency = ushort.Parse(sValues[0]);
                            ushort usCalls = ushort.Parse(sValues[1]);
                            ushort usInterval = ushort.Parse(sValues[2]);
                            ushort usDay = ushort.Parse(sValues[3]);
                            ushort usHour = ushort.Parse(sValues[4]);
                            ushort usMinute = ushort.Parse(sValues[5]);
                            return Command_Patrol(usFrequency, usCalls, usInterval, usDay, usHour, usMinute);
                        }
                        break;
                    case MdmCommand.FIOECU_DIGITALDEFAULSTATUS:
                        iParameterRequired = 4;
                        if (sValues.Length == 4)
                        {
                            bool bStatus_DI1 = (ushort.Parse(sValues[0]) != 0);
                            bool bStatus_DI2 = (ushort.Parse(sValues[1]) != 0);
                            bool bStatus_DI3 = (ushort.Parse(sValues[2]) != 0);
                            bool bStatus_DI4 = (ushort.Parse(sValues[3]) != 0);
                            return Command_DigitalInputDefaultStatus(bStatus_DI1, bStatus_DI2, bStatus_DI3, bStatus_DI4);
                        }
                        break;
                    case MdmCommand.FIOECU_ANALOGINPUTS_1:
                    case MdmCommand.FIOECU_ANALOGINPUTS_2:
                    case MdmCommand.FIOECU_ANALOGINPUTS_3:
                    case MdmCommand.FIOECU_ANALOGINPUTS_4:
                    case MdmCommand.FIOECU_ANALOGINPUTS_5:
                    case MdmCommand.FIOECU_ANALOGINPUTS_6:
                        iParameterRequired = 23;
                        if (sValues.Length == 23)
                        {
                            float[] Levels = new float[7];
                            bool[] Alarms = new bool[7];
                            bool[] Events = new bool[7];
                            ushort InputNumber = (ushort)((ushort.Parse(sValues[0]) - 1) % 6);        //Numero di ingresso analogico
                            ushort VarTabIndex = (ushort)(((ushort.Parse(sValues[1]) - 1) % 36) + 1); //Indice della grandezza controllata (fissi a Pd, Pu, T/%, Qa, Qb, Qc per il FIO1)
                            for (int i = 0; i < 7; i++)
                            {
                                Levels[i] = float.Parse(sValues[2 + i].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);   //LevelFLS
                            }
                            for (int i = 0; i < 7; i++)
                            {
                                Alarms[i] = (ushort.Parse(sValues[9 + i]) != 0);
                            }
                            for (int i = 0; i < 7; i++)
                            {
                                Events[i] = (ushort.Parse(sValues[16 + i]) != 0);
                            }
                            return Command_AnalogInput(InputNumber, VarTabIndex, Levels, Alarms, Events);
                        }
                        break;
                    default:
                        return base.Encode(CommandCode, value);
                }
            }
            catch (Exception ex)
            {
                //Log errore nel parsing
                ErrorMessage = string.Format("Exception parsing command '{0}': {1}", CommandCode, ex.ToString());
                return null;
            }
            ErrorMessage = string.Format("Wrong number of parameters for '{0}' command: provided {1} instead of {2}", CommandCode, sValues.Length, iParameterRequired);
            return null;
        }

        //Implementazione di comandi
        protected List<FioObjectReport> Command_DigitalInputDefaultStatus(bool StatusInput1, bool StatusInput2, bool StatusInput3, bool StatusInput4)
        {
            UInt16 usStatusWord = 0;
            if (StatusInput1)
                usStatusWord |= 0x8000;
            if (StatusInput2)
                usStatusWord |= 0x4000;
            if (StatusInput3)
                usStatusWord |= 0x2000;
            if (StatusInput4)
                usStatusWord |= 0x1000;

            //CompleteObject co = new CompleteObject(FIOObjectId.DigIActiveLevel, _Interpreter);
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.DigIActiveLevel, FIOChannel.Line1);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            //AddCompleteCommand(spObj, FIO_ECUDataManager.FIOFormatValue(usStatusWord), lObjectReports);
            lObjectReports.Add(new FioObjectReport(spObj, FIO_ECUDataManager.FIOFormatValue(usStatusWord)));

            return lObjectReports;
        }
        protected List<FioObjectReport> Command_AnalogInput(ushort InputNumber, ushort VarTabIndex, float[] Levels, bool[] Alarms, bool[] Events)
        {
            List<byte> lbyBodyMessage = new List<byte>();
            lbyBodyMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(VarTabIndex));
            int iAlarmWord = 0,
                iEventWord = 0;
            for (int i = 0; i < 7; i++)
            {
                lbyBodyMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(Levels[i]));
                iAlarmWord = (iAlarmWord << 1) | ((Alarms[i]) ? 1 : 0);
                iEventWord = (iEventWord << 1) | ((Events[i]) ? 1 : 0);
            }
            //Purtroppo la maschera è leggermente diversa, occorre spostare il bit0 in fondo (b6)
            UInt16 usAlarmWord = (UInt16)((iAlarmWord >> 1) | (((iAlarmWord & 1) != 0) ? 0x40 : 0));
            UInt16 usEventWord = (UInt16)((iEventWord >> 1) | (((iEventWord & 1) != 0) ? 0x40 : 0));
            lbyBodyMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usEventWord));
            lbyBodyMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usAlarmWord));

            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            //CompleteObject co = new CompleteObject(FIOObjectId.Rec_All_Ai, _Interpreter);             //Comando 1 (comprensivo di attivazione)

            FIOObjectId[] RecAlls = new FIOObjectId[] { FIOObjectId.Rec_All_Ai1, FIOObjectId.Rec_All_Ai2, FIOObjectId.Rec_All_Ai3,
                                                        FIOObjectId.Rec_All_Ai4, FIOObjectId.Rec_All_Ai5, FIOObjectId.Rec_All_Ai6 };

            FioMnemonicObject spObj = new FioMnemonicObject(RecAlls[InputNumber], FIOChannel.Line1);
            lObjectReports.Add(new FioObjectReport(spObj, lbyBodyMessage.ToArray()));                 //Inserimento in lista di Comando/Corpo
            return lObjectReports;
        }

        //Implementazione VIRTUALE di comandi
        protected virtual List<FioObjectReport> Command_Patrol(ushort usFrequency, ushort usCalls, ushort usInterval, ushort usDay, ushort usHour, ushort usMinute)
        {
            //Viene usato il solo parmatero *** usFrequency ***

            //Per l'explorerDL non è possibile specificare l'ora esatta di risveglio ma solo questa tabella [PM_TAB]
            //0 disabled
            //M Once per month (day 1) at time OFG + OFS
            //G Once per day at time OFG + OFS
            //D Twice a day at time OFG + OFS e OFG + 12 + OFS
            //X = 1, 2, 3, 4, 6, 8, 12, 24 Once every x hour at minute :00
            //Q Once every 15 days ( days 1-15-28) at time OFG + OFS
            //Con OFG fissato in MasterTable:225 e OFS in AlarmDatabase:249

            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.ParPatrolsExplorer, FIOChannel.Line1);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            lObjectReports.Add(new FioObjectReport(spObj, FIO_ECUDataManager.FIOFormatValue(usFrequency)));
            return lObjectReports;
        }

        //Implementazione OVERRIDE di comandi di: 'CommandsFromMDM'
        protected override List<FioObjectReport> Command_RAW(string sAddress, string sPayload)
        {
            List<FioObjectReport> listaComandi = new List<FioObjectReport>();
            FioLogicalObject loID = FIO_ECUDataManager.ParseLogicalAddress(sAddress);   //Modulo.Progressivo.Tipo.Registro
            if (loID == null)
            {
                ErrorMessage = string.Format("Invalid address for the device: '{0}'", sAddress);
                return null;
            }
            byte[] byPayload = FIO_ECUDataManager.ParsePayload(sPayload);                   //Valore <--Tassativo in esadecimale, multiplo di 4, da qui si deduce la lunghezza della trasmissione
            if (byPayload == null)
            {
                ErrorMessage = "Invalid payload for the device";
                return null;
            }
            FioObjectReport objectReport = new FioObjectReport(new FioMnemonicObject(FIOObjectId.RAW, FIOChannel.Default, loID.EncodeDeviceInfo()), byPayload);
            listaComandi.Add(objectReport);
            return listaComandi;
        }
        protected override List<FioObjectReport> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            if (tipo.ToUpper() != "GPRS")
            {
                ErrorMessage = string.Format("'{0}' type not implemented for FIO device (only 'GPRS')", tipo);
                return null;
            }
            //CompleteObject co = new CompleteObject(FIOObjectId.ParSacAddress, _Interpreter);
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.ParSacAddress, FIOChannel.Line1);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            List<byte> lbyFullMessage = new List<byte>(8);
            lbyFullMessage.Add((byte)'I');
            lbyFullMessage.Add((byte)'P');
            System.Net.IPAddress address;
            if (!System.Net.IPAddress.TryParse(indirizzo, out address))
            {
                ErrorMessage = string.Format("Invalid IP address {0}", indirizzo);
                return null;
            }
            lbyFullMessage.AddRange(address.GetAddressBytes());
            if (porta != 0)
            {
                lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(porta));
            }
            lObjectReports.Add(new FioObjectReport(spObj, lbyFullMessage.ToArray()));
            return lObjectReports;
        }
        //Nel caso dell'explorer potrebbe eservire per far svegliare il modem per accettare chiamate GSM, ma il SAC Terranova, x ora, non le effettua
    }
}
