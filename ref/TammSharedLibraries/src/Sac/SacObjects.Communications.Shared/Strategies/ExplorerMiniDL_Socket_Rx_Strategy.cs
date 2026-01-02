using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Protocols.ModbusWrappers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{

    public class ExplorerMiniDL_Socket_Rx_Strategy : FIO2_Socket_Strategy
    {
        public class BufferCacheDbHelper_MINIDL : BufferCacheDbHelper2
        {
            //ATTENZIONE:
            public BufferCacheDbHelper_MINIDL(string HeadLog, FIO_ECUProtocol protocollo) //, FioLogParameters.VartabElement[] vte)
                : base(HeadLog, protocollo)
            {
                this.RegisterNumber_IQTY = 25;
                this.ParametersQuantity = 10;
                this.ParametersStartIndex = 30;
                this.AvailableParameters = FioLogParameters.vartabTemplate_MINIDL;
            }
        }

        #region Constructor

        public ExplorerMiniDL_Socket_Rx_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new MINIDL_DataManager(TimeZoneHelper.OFG_STANDARD_GAS, (TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DST != DSTValue.Disabled); // Il FIO non gestisce il DST nei LOG, per il resto sì!
            //DBase utilizzabili
            ValidSamplePeriods = new List<TimeSpan>();
            //Trovare un modo più efficace per configurare i log rates accettabili
            //ValidSamplePeriods.Add(TimeSpan.FromHours(1));
            ValidSamplePeriods.Add(TimeSpan.FromMinutes(15));
            ValidSamplePeriods.Add(TimeSpan.FromDays(1));
            ValidSamplePeriods.Add(TimeSpan.FromSeconds(30));
            //Eventi/Allarmi
            EventLogSet = FIO2EventLogSet;
            AlarmLogSet = FIO2AlarmLogSet;
            //Dimensioni finestre di raccolta allarmi
            REC_ALARMS_REGISTERS = 13;
            REC_ALARMS_FOR_WINDOW = 9;
        }

        #endregion Constructor

        #region Public Method

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.FIOECU);
            bool someDataCollected = false; //Qui viene indicata la presenza di nuovi dati disponibili
            try
            {
                sr.IDTLT = anagrafica.IDTLT; //<-- Riempire subito questo campo altrimenti il FileStore si arrabbia in fase di scrittura del file se lo trova vuoto                
                sr.CommMode = communicationMode;
                //sr.CommMode = SetAllamMode(communicationMode);

                sr.AUX = GetDeviceComposition(); //---------------------- Configurazione del dispositivo
                ((FIOECUConf)sr.CurrentDeviceConfiguration).DeviceComposition = sr.AUX;
                anagrafica.Parameters.parameters.AUX = sr.AUX;

                if (((FIOECUConf)sr.CurrentDeviceConfiguration).DeviceComposition == null)
                    return sr;

                CheckForSetup();
                someDataCollected |= SendCommands(sr, new ExplorerMINIDLCommandsFromMDM());   //-------------------------------------- Comandi
                sr.MeterInfo.ClockDisplacement = AskForClock(sr.DiagnosticInformation).TotalSeconds;  //------------------------------------------ Clock
                AskForPeriodicData(sr, ref someDataCollected);  //------------------------------------------------------------- Config & Infos
                // in slave2 203 e 214 so cosa ci è attaccato ai sensori 1 e 2 ...quindi se si tratta di temperatura o pressione
                //AskForDiagnostica(sr);   //------------------------------------------------------------------------------------- DiagnosticInformation
                AskForDbases(sr);   //------------------------------------------------------------------------------------------------ Letture
                AskForEvents(sr, ref someDataCollected);   //-------------------------------------------------------------------------- Eventi
                AskForAlarms(sr, ref someDataCollected);   //------------------------------------------------------------------------- Allarmi

                if (IsInitRequired && !SetupDevice())
                {
                    sr.CommunicationResult = MeterCommunicationResult.NOK_HostDisconnected;
                    return sr;
                }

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
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error("ID {0} - Strategy terminated for {1}", anagrafica.IDTLT, executeResult);
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        #endregion Public Method

        #region Protected Method

        #region Configurazione
        const bool SETUP_DONE = true;

        private void CheckForSetup()
        {
            if (IsInitRequired && !StrategyFreshInfoManager.Load(anagrafica.IDTLT).SetupDone)
            {
                if (SetupDevice())
                {
                    StrategyFreshInfoManager.Update(anagrafica.IDTLT, SETUP_DONE);
                }
                else
                {
                    throw new Exception("Setp failed");
                }
            }
        }
        //const string CONFIGURAZIONE_MINI_DL = "0;0;;123330456;";
        const string CONFIGURAZIONE_MINI_DL = "0;0;;12333456;";

        protected override string GetDeviceComposition()
        {
            _Protocol.ValidateFioConfiguration(anagrafica.IDTLT, CONFIGURAZIONE_MINI_DL);
            return CONFIGURAZIONE_MINI_DL;
        }

        protected bool SetupDevice()
        {
            //Configurazione di default dei LOG
            LoggerManager.Debug("ID {0} - Configuring device for first connection", anagrafica.IDTLT);
            // ora legale 
            if (anagrafica.DST == DSTValue.Europe)
            {
                LoggerManager.Debug("ID {0} - Setting DST", anagrafica.IDTLT);
                // Abilito il flag sul fio 
                UInt16 usTmp = 1;
                if (!WriteObject(new FioMnemonicObject(FIOObjectId.DayLightSaving), FIO_ECUDataManager.FIOFormatValue(usTmp)))
                {
                    LoggerManager.Warn("ID {0} - DST set failed", anagrafica.IDTLT);
                    // non esco continuo comunque a fare le configurazioni
                }
            }
            return SetInitParameters(FIOModule.FIO2, MiniDL_PRE_Setup); // mettere MiniDL_PRE_SetupEex per le grandezze tempo fuori soglia max e min 

        }

        readonly private static string[] MiniDL_PRE_Setup = new string[] {
            //es. sul X° slave di tipo Y, a partire dall'indirizzo Z, scrivere l'octet string: BB BB BB
            //X.Y.Z;BBBBB
            //LOG1
            "1.3.205;0004",                                                           //STOP LOGGING
            "1.3.205;0005",                                                           //ERASE LOGS
            //LOG2
            "2.3.205;0004",                                                           //STOP LOGGING
            "2.3.205;0005",                                                           //ERASE LOGS
            "2.3.214;038400010001",                                                   //Campionamento ogni 900 sec (15'), memoria ciclica, valori medi
            "2.3.219;00010002000A0000",                                               //Pu, Pd, Diag
            "2.3.205;0003",                                                           //START LOGGING
            //LOG3
            "3.3.205;0004",                                                           //STOP LOGGING
            "3.3.205;0005",                                                           //ERASE LOGS
        };
        readonly private static string[] MiniDL_PRE_SetupEx = new string[] {
            // aggiunte i tempi fuori soglia --Ha senso il log della Diagnostica ? 
            // OGGI NON E' usato ! tanto vale prenderla dalla master 226 ... una volta 
            // se serve da mettere nelal CTV ...non facile 
            //es. sul X° slave di tipo Y, a partire dall'indirizzo Z, scrivere l'octet string: BB BB BB
            //X.Y.Z;BBBBB
            //LOG1
            "1.3.205;0004",                                                           //STOP LOGGING
            "1.3.205;0005",                                                           //ERASE LOGS
            //LOG2
            "2.3.205;0004",                                                           //STOP LOGGING
            "2.3.205;0005",                                                           //ERASE LOGS
            "2.3.214;038400010001", //0060",                                          //Campionamento ogni 900 sec (15'), memoria ciclica, valori medi, [96 record <-> 24 ore]
            "2.3.219;00010002000A00060007000800090000",                               //G1, G2, Diag,TFSmaxG1 TFSminG1 TFSmaxG2 TFSminG2 - per noi Pu_15,P_15,StatoDispositivo,TimeOverMaxPu_15,TimeUnderMinPu_15,TimeOverMaxP_15,TimeUnderMinP_15,MiniDL_PRE_SetupEx
            "2.3.205;0003",                                                           //START LOGGING
            //LOG3
            "3.3.205;0004",                                                           //STOP LOGGING
            "3.3.205;0005",                                                           //ERASE LOGS
        };
        readonly private static string[] MiniDL_Setup = new string[] {
            //LOG1
            "1.3.205;0004",     //es. sul 1° slave di tipo 3, a partire dall'indirizzo 205, scrivere l'octet string: 00 04 STOP LOGGING
            "1.3.205;0005",                                                           //ERASE LOGS
            "1.3.214;001E00010001", //05A0",                                               //Campionamento ogni 30 sec, memoria ciclica, valori medi, [1440 record <-> 12 ore]
            "1.3.219;00010002000A00000000",                                           //Pu, Pd (T), Diag
            "1.3.205;0003",                                                           //START LOGGING
            //LOG2
            "2.3.205;0004",                                                           //STOP LOGGING
            "2.3.205;0005",                                                           //ERASE LOGS
            "2.3.214;038400010001", //0060",                                               //Campionamento ogni 900 sec (15'), memoria ciclica, valori medi, [96 record <-> 24 ore]
            //"2.3.219;000100020003000400050006000700080009000A",                     //Pu, Pd (T), TotVm, TotVb, Tot, TimeOverPu, TimeUnderPu, TimeOverPd, TimeUnderPd, Diag
            "2.3.219;000100020003000400050000",                                       //Pu, Pd (T), TotVm, TotVb, Tot, Diag
            "2.3.205;0003",                                                           //START LOGGING
            //LOG3
            "3.3.205;0004",                                                           //STOP LOGGING
            "3.3.205;0005",                                                           //ERASE LOGS
            "3.3.214;FFFF00010001", //0007",                                               //Campionamento ogni -1 sec (24h), memoria ciclica, valori medi, [7 record <-> 1 settimana]
            "3.3.219;0006000700080009000A0000",                                       //TimeOverPu, TimeUnderPu, TimeOverPd, TimeUnderPd, Diag
            "3.3.205;0003",                                                           //START LOGGING
            ////Event
            //"1.5.203;0001",                                                           //Memoria ciclica
            ////Ora gas
            //"1.1.225;0006"                                                            //Ore 06.00
            ////Status: IDLE
            ////"1.7.234;0000",
            ////"1.7.252;0001"
        };

        #endregion

        #region Diagnostica

        protected override bool AskForDiagnostica(IStrategyResult sr)
        {
            LoggerManager.Info("ID {0} - AskForDiagnostica", anagrafica.IDTLT);
            bool bAllDone = false;
            try
            {
                if (executeResult != MeterCommunicationResult.OK_OK)
                {
                    LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
                    return bAllDone;
                }
                bAllDone &= StoreObject(new FioMnemonicObject(FIOObjectId.Diagnostic, FIOChannel.Line1), sr);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - AskForDiagnostica exception {1}", ex, anagrafica.IDTLT, ex.Message);
            }
            return bAllDone;
        }

        #endregion

        //protected virtual bool AskForEvents(StrategyResult sr, ref bool bResultFilled)
        //{
        //    return AskForGenericEvents(EventLogSet, sr, ref bResultFilled);
        //}

        #region Periodic data

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
                return;
            }
            try
            {
                bResultFilled |= StoreObject(new FioMnemonicObject(FIOObjectId.AutonomiaBatterie), sr);
                bResultFilled |= StoreObject(new FioMnemonicObject(FIOObjectId.CampoGSM), sr);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - AskForMeterInformation exception {1}", ex, anagrafica.IDTLT, ex.Message);
            }
        }

        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
                return;
            }
            try
            {
                bResultFilled |= StoreObject(new FioMnemonicObject(FIOObjectId.VersioneFirmware, FIOChannel.Line1), sr);
                bResultFilled |= StoreObject(new FioMnemonicObject(FIOObjectId.GSM_PhoneNumber, FIOChannel.Line1), sr);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - AskForMeterConfigurationParameters exception {1}", ex, anagrafica.IDTLT, ex.Message);
            }
        }

        #endregion

        #region DBase
        //protected override bool AskForDbasesEx(StrategyResult sr, ref bool bResultFilled)
        //{
        //    ModbusListHelper helper = GetMinimumHelper();
        //    return ReadLogger(sr, helper);
        //}
        //protected override bool AskForDbases(StrategyResult sr, ref bool bResultFilled)
        //{
        //    BufferCacheDbHelper_MINIDL logHelper = new BufferCacheDbHelper_MINIDL(_Protocol.RemoteID, _Protocol);
        //    bool retVal =  AskDBase(FIOChannel.Line1, ref bResultFilled, FIOModule.FIO2, logHelper);
        //    ((MINIDL_DataManager)_DataManager).InsertLogsInVariableData(sr);
        //    _DataManager.ClearMeasuresContainer(); //Questo si può fare solo se siamo sicuri che non ci sono misure di tipo diverso di quelle del log
        //    return retVal;
        //}

        #endregion

        #region DBase on LastTime

        public class ModbusListHelper_MiniDL : ModbusListHelper
        {
            public ModbusListHelper_MiniDL(FIO_ECUProtocol protocollo, FIOChannel Canale, uint Progressivo) : base(protocollo, Canale, Progressivo)
            {
                VartabTemplate = FioLogParameters.vartabTemplate_MINIDL;
                //FioLogicalObject x = new FioLogicalObject(FIOModule.FIO2, Progressivo, FIODatabaseType.Logger, 0);
                //Valori in USO nel MiniDL
                CONFIG_REGISTERS = 27;
                PARAMETERS_QUANTITY = 10;
                CONFIG_PARAMETERS_START_INDEX = 17;
                //START_READ_WINDOW_POSITION = 1000;
                //RECORD_HEADER_REGISTERS = 3;
            }
        }
        static readonly TimeSpan periodo = TimeSpan.FromMinutes(15);

        protected override ModbusListHelper GetMinimumHelper()
        {
            LoggerManager.Debug("ID {0} - Looking for logger with sampling period of {1}", anagrafica.IDTLT, periodo);
            for (uint i = 1; i <= 3; i++)
            {
                ModbusListHelper_MiniDL helper = new ModbusListHelper_MiniDL(_Protocol, FIOChannel.Default, i);
                if (helper.SetupHelper() && helper.SamplingTime == periodo)
                {
                    LoggerManager.Info("ID {0} - Found Logger with sampling period of {1} on line {2}", anagrafica.IDTLT, periodo, i);
                    return helper;
                }
            }
            LoggerManager.Warn("ID {0} - Missing logger with sampling period of {1}", anagrafica.IDTLT, periodo);
            return null;
        }

        #endregion


        //#region Events

        //protected override bool AskForGenericEvents(FIOObjectId[] objSet, StrategyResult sr, ref bool bResultFilled)
        //{
        //    LoggerManager.Debug("ID {0} - AskForGenericEvents", anagrafica.IDTLT);
        //    bool bError = false;
        //    EventLogHelper LogHelper;
        //    int nEventi;

        //    try
        //    {
        //        LogHelper = new EventLogHelper(FIOChannel.Line1, objSet);
        //        nEventi = AskForGenericEvents(LogHelper, sr, true, 0);
        //        UpdateGenericEventsRequestResult(nEventi, ref bResultFilled, ref bError);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - AskForGenericEvents exception {1}", ex, anagrafica.IDTLT, ex.Message);
        //    }

        //    return bError;
        //}

        //#endregion

        //#region EndSession

        //Con l'interprete personalizzato non c'è bisogno di questo override
        // Scommentare per degrado dell device al secondo slot -> SMS
        //public override void EndSession()
        //{
        //    
        //    try
        //    {
        //        if (!IsCallingAlarm())
        //        {
        //            LoggerManager.Debug("ID {0} - Sending command END_DATA_COMMUNICATION", anagrafica.IDTLT);
        //            ActivateCommand(new FioMnemonicObject(FIOObjectId.END_DATA_COMMUNICATION));
        //        }
        //        else
        //        {
        //            LoggerManager.  Debug("ID {0} - Not Sending command END_DATA_COMMUNICATION to allow device to degrade ", anagrafica.IDTLT);
        //        }


        //        LoggerManager.Info("ID {0} - End session", anagrafica.IDTLT);
        //        baseProtocol.EndSession(true);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - Exception ending session: {1}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //#endregion

        #region PROVE_MLC

        //private void AskForEvents_TEST() {
        //    try
        //    {
        //        byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.EventRecord), 1);
        //        string tmp_Str = ASCIIEncoding.UTF8.GetString(rxBuffer).ToString();
        //        LoggerManager.Info("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
        //        LoggerManager.Info("ID {0} - AskForDest2 result : value {1}", anagrafica.IDTLT, tmp_Str);
        //        LoggerManager.Info("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");

        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Info("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
        //        LoggerManager.Error("ID {0} - AskForDest2 exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //        LoggerManager.Info("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
        //    }

        //}

        //    private void AskForDest2()
        //{
        //    try
        //    {
        //        byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.CallStrategyInfo2), 1);
        //        string tmp_Str = ASCIIEncoding.UTF8.GetString(rxBuffer).ToString();
        //        LoggerManager.Info("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
        //        LoggerManager.Info("ID {0} - AskForDest2 result : value {1}", anagrafica.IDTLT, tmp_Str);
        //        LoggerManager.Info("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");

        //        //byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.CallStrategyInfo1), 1);
        //        //string tmp_Str = ASCIIEncoding.UTF8.GetString(rxBuffer).ToString();
        //        //LoggerManager.Info("ID {0} - AskForDest1 result : {1} ", anagrafica.IDTLT, tmp_Str);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Info("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
        //        LoggerManager.Error("ID {0} - AskForDest2 exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //        LoggerManager.Info("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
        //    }
        //}

        //    private void WriteDest1()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - WriteDest1 INIZIO SCRITTURA COMANDO ---------- -------------------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");
        //        byte[] GSMNumero_Buffer = ASCIIEncoding.UTF8.GetBytes("00393280000000".PadRight(22,'\0'));
        //        byte[] txBuffer = new byte[24];
        //        txBuffer[0] = 0x00;
        //        txBuffer[1] = 0x03;
        //        for (int i = 0; i < GSMNumero_Buffer.Length; i++) {
        //            txBuffer[i + 2] = GSMNumero_Buffer[i];
        //        }

        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.CallStrategyInfo1), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} - WriteDest1 SCRITTURA ESEGUITA-------------------------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - WriteDest1 SCRITTURA FALLITA -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - WriteDest1 exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void AskForGdFApnUserNameAndPwd()
        //{
        //    try
        //    {
        //        byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.GdFApnUserNameAndPwd), 1);
        //        string tmp_Str = ASCIIEncoding.UTF8.GetString(rxBuffer).ToString();
        //        LoggerManager.Info("ID {0} - AskForGdFApnUserNameAndPwd result : {1} ", anagrafica.IDTLT, tmp_Str);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - AskForGdFApnUserNameAndPwd exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void WriteGdFApnUserNameAndPwd()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - WriteGdFApnUserNameAndPwd INIZIO SCRITTURA COMANDO ---------- -------------------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");
        //        byte[] txBuffer = ASCIIEncoding.UTF8.GetBytes("WAP.TIM.IT                              username                        password                        ");

        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.GdFApnUserNameAndPwd), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} - WriteGdFApnUserNameAndPwd SCRITTURA ESEGUITA-------------------------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - WriteGdFApnUserNameAndPwd SCRITTURA FALLITA -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - WriteGdFApnUserNameAndPwd exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void WritePhoneNumber()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - WritePhoneNumber INIZIO SCRITTURA COMANDO ---------- -------------------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");
        //        byte[] txBuffer = ASCIIEncoding.UTF8.GetBytes("+3933125654854");

        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.GSM_PhoneNumber), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} - WritePhoneNumber SCRITTURA ESEGUITA-------------------------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - WritePhoneNumber SCRITTURA FALLITA -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - WritePhoneNumber exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void AskForPhoneNumber()
        //{
        //    try
        //    {
        //        byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.GSM_PhoneNumber), 1);
        //        string tmp_Number = ASCIIEncoding.UTF8.GetString(rxBuffer);
        //        LoggerManager.Info("ID {0} - AskForPhoneNumber result : {1} ", anagrafica.IDTLT, tmp_Number);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - AskForPhoneNumber exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        private void Set_DisplayTimeout()
        {
            try
            {
                LoggerManager.Info("=========================================================================================================");
                LoggerManager.Info("ID {0} - Set_DisplayTimeout INIZIO SCRITTURA COMANDO DISPLAY TIMEOUT -------------------------------", anagrafica.IDTLT);
                LoggerManager.Info("=========================================================================================================");
                //LogStatus
                byte[] txBuffer = new byte[2];
                txBuffer[0] = 0x1F;
                txBuffer[1] = 0x40;
                bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.MOD_SetCmd), txBuffer);
                if (bRetVal)
                    LoggerManager.Info("ID {0} - Set_DisplayTimeout SCRITTURA ESEGUITA-------------------------------", anagrafica.IDTLT);
                else
                    LoggerManager.Info("ID {0} - Set_DisplayTimeout SCRITTURA FALLITA -------------------------------", anagrafica.IDTLT);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Set_DisplayTimeout exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
            }
        }

        //private void ExitCfgStatus()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - EXIT CFG STATUS  ------------------------------------------------------------------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");

        //        byte[] txBuffer = new byte[2];
        //        txBuffer[0] = 0x00;
        //        txBuffer[1] = 0x12; // 18 in decimale //per il MaintenanceStatus usare 0x0D
        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.FIO2LogCommand), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} - EXIT CFG STATUS ESEGUITO CORRETTAMENTE -------------------------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - EXIT CFG STATUS FALLITO -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - ExitCfgStatus exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void ExitMaintenanceStatus()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - EXIT MAINTAINANCE STATUS  -------------------------------------------------------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");

        //        byte[] txBuffer = new byte[2];
        //        txBuffer[0] = 0x00;
        //        txBuffer[1] = 0x0D; // 13 in decimale 
        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.FIO2LogCommand), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} - EXIT MAINTAINANCE STATUS ESEGUITO CORRETTAMENTE -------------------------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - EXIT MAINTAINANCE STATUS FALLITO -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - ExitMaintenanceStatus exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void EnterNormalOperationStatus()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - ENTER NORMAL OPERATION STATUS  --------------------------------------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");

        //        byte[] txBuffer = new byte[2];
        //        txBuffer[0] = 0x00;
        //        txBuffer[1] = 0x13; // 19 in decimale 
        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.FIO2LogCommand), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} - ENTER NORMAL OPERATION STATUS ESEGUITO CORRETTAMENTE -------------------------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - ENTER NORMAL OPERATION STATUS FALLITO -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - EnterNormalOperationStatus exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void ResetDiagnostic()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} -RESET DIAGNOSTIC  ------------------------------------------------------------------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");

        //        byte[] txBuffer = new byte[2];
        //        txBuffer[0] = 0x00;
        //        txBuffer[1] = 0x0E; // 18 in decimale //per il MaintenanceStatus usare 0x0D
        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.FIO2LogCommand), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} - RESET DIAGNOSTIC ESEGUITO CORRETTAMENTE -------------------------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - RESET DIAGNOSTIC FALLITO -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - ResetDiagnostic exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void Force_START_LOGGING()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - Force_START_LOGGING -------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");


        //        byte[] txBuffer = new byte[2];
        //        //txBuffer[0] = 0x00;
        //        //txBuffer[1] = 0x0D;
        //        //bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.FIO2LogCommand), txBuffer);
        //        //if (bRetVal)
        //        //    LoggerManager.Info("ID {0} - Force_START_LOGGING USCITA FORZATA DALLO STATO DI CONFIGURAZIONE ESEGUITA-------------------------------", anagrafica.IDTLT);
        //        //else
        //        //    LoggerManager.Info("ID {0} - Force_START_LOGGING USCITA FORZATA DALLO STATO DI CONFIGURAZIONE FALLITA -------------------------------", anagrafica.IDTLT);

        //        txBuffer = new byte[2];
        //        txBuffer[0] = 0x00;
        //        txBuffer[1] = 0x03;
        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.FIO2LogCommand), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} - Force_START_LOGGING INIZIO SCRITTURA ESEGUITA-------------------------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - Force_START_LOGGING INIZIO SCRITTURA FALLITA -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - Force_START_LOGGING exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void AskForLogStatus() {
        //    try {
        //        byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.LogStatus), 1 ); 
        //        LoggerManager.Info("ID {0} - AskForLogStatus result : {1} | {2}", anagrafica.IDTLT, rxBuffer[0], rxBuffer[1]);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - AskForLogStatus exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void AskActualStatusDiagnostic()
        //{
        //    try
        //    {
        //        byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.Diagnostic), 1);
        //        if (rxBuffer != null)
        //            LoggerManager.Info("ID {0} - AskActualStatusDiagnostic result : {1}", anagrafica.IDTLT, rxBuffer[0]);
        //        else
        //            LoggerManager.Info("ID {0} - AskActualStatusDiagnostic result : rxBuffer[0] == null", anagrafica.IDTLT, rxBuffer[0]);

        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - AskActualStatusDiagnostic exception : {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void AskForMemoryDimension()
        //{
        //    try
        //    {
        //        byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.MemoryDimension_SLAVE), 1);
        //        if (rxBuffer != null)
        //            LoggerManager.Info("ID {0} - AskForMemoryDimension result : {1}", anagrafica.IDTLT, rxBuffer[0]);
        //        else
        //            LoggerManager.Info("ID {0} - AskForMemoryDimension result : rxBuffer[0] == null", anagrafica.IDTLT, rxBuffer[0]);

        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - AskForMemoryDimension exception : {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void SetLoggingSampleInfo()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - SetLoggingSampleInfo SCRITTURA SetLoggingSampleInfo -------------------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");
        //        byte[] txBuffer = new byte[6];
        //        txBuffer[0] = 0x03;
        //        txBuffer[1] = 0x84;
        //        txBuffer[2] = 0x00;
        //        txBuffer[3] = 0x01;
        //        txBuffer[4] = 0x00;
        //        txBuffer[5] = 0x01;
        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.LogSampleInfo_SLAVE), txBuffer); //errore
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} -SCRITTURA SetLoggingSampleInfo ESEGUITA CORRETTAMENTE -----------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - SCRITTURA SetLoggingSampleInfo FALLITA -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - SetLoggingSampleInfo exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }

        //}

        //private void AskForMaintenanceStatus()
        //{
        //    try
        //    {
        //        byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.MaintenanceStatus), 1);
        //        LoggerManager.Info("ID {0} - AskForMaintenanceStatus result : {1} | {2}", anagrafica.IDTLT, rxBuffer[0], rxBuffer[1]);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - AskForMaintenanceStatus exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void AskLoggerStartDate() {
        //    byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.LoggerStartDate), 1);
        //    DateTime dtOrario;
        //    FIO_ECUDataManager.EstraiValore(rxBuffer, 0, out dtOrario);
        //    if (dtOrario != DateTime.MaxValue)
        //    {
        //        LoggerManager.Debug("ID {0} - Logger start date retrieved : {1}", anagrafica.IDTLT, dtOrario);
        //    }              
        //}

        //private void AskActualWeekDay()
        //{
        //    try
        //    {
        //        byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.ActualWeekDay), 1);
        //        LoggerManager.Info("ID {0} - AskActualWeekDay result : {1} | {2}", anagrafica.IDTLT, rxBuffer[0], rxBuffer[1]);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - AskActualWeekDay exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void SetLoggingStrategy()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - SetLoggingStrategy SCRITTURA LoggingStrategy -------------------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");
        //        byte[] txBuffer = new byte[2];
        //        txBuffer[0] = 0x00;
        //        txBuffer[1] = 0x01;
        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.EventLoggingStrategy), txBuffer); //errore
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} -SCRITTURA LoggingStrategy ESEGUITA CORRETTAMENTE -----------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - SCRITTURA LoggingStrategy FALLITA -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - SetLoggingStrategy exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }

        //}

        //private void AskLoggingStrategy() {
        //    try
        //    {
        //        byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.LoggingStrategy_SLAVE), 1);
        //        LoggerManager.Info("ID {0} - AskLoggingStrategy result : {1} | {2}", anagrafica.IDTLT, rxBuffer[0], rxBuffer[1]);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - AskLoggingStrategy exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}


        ////Implementare nel MINI-DL 
        //private void AskVersioneFirmware(StrategyResult sr)
        //{
        //    bool b = StoreObject(new FioMnemonicObject(FIOObjectId.VersioneFirmware), sr);
        //}
        ////H 203

        ////SLAVE LOGGER METHOD /////////////////////////////////////
        //private void Force_START_LOGGING_SLAVE()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - Force_START_LOGGING_SLAVE - INIZIO SCRITTURA COMANDO FORZA AVVIO LOGGING SLAVE----------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");

        //        byte[] txBuffer = new byte[2];
        //        txBuffer[0] = 0x00;
        //        txBuffer[1] = 0x03;
        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.LogCommandSlave), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} - Force_START_LOGGING_SLAVE INIZIO SCRITTURA ESEGUITA-------------------------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - Force_START_LOGGING_SLAVE INIZIO SCRITTURA FALLITA -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - Force_START_LOGGING_SLAVE exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void EraseLog() { 
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - ERASE LOG ------------------------------------------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");

        //        byte[] txBuffer = new byte[2];
        //        txBuffer[0] = 0x00;
        //        txBuffer[1] = 0x05;
        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.LogCommandSlave), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} - ERASE LOG ESEGUITO CORRETTAMENTE -------------------------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - ERASE LOG FALLITO -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - EraseLog exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void AskForLogStatus_SLAVE()
        //{
        //    try
        //    {
        //        byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.LogStatus_SLAVE), 1);
        //        LoggerManager.Info("ID {0} - AskForLogStatus_SLAVE result : {1} | {2}", anagrafica.IDTLT, rxBuffer[0], rxBuffer[1]);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - AskForLogStatus_SLAVE exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void SetLoggingType_SLAVE()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - SetLoggingType_SLAVE SCRITTURA Logging Type SLAVE  -----------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");
        //        byte[] txBuffer = new byte[2];
        //        txBuffer[0] = 0x00;
        //        txBuffer[1] = 0x01;
        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.LoggingType_SLAVE), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} -SCRITTURA LoggingType SLAVE ESEGUITA CORRETTAMENTE -----------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - SCRITTURA LoggingType SLAVE FALLITA -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - SetLoggingType_SLAVE exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }

        //}

        //private void AskLoggingType_SLAVE()
        //{
        //    try
        //    {
        //        byte[] rxBuffer = ReadObject(new FioMnemonicObject(FIOObjectId.LoggingType_SLAVE), 1);
        //        LoggerManager.Info("ID {0} - AskLoggingType_SLAVE result : {1} | {2}", anagrafica.IDTLT, rxBuffer[0], rxBuffer[1]);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - AskLoggingType_SLAVE exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}

        //private void SetLoggingStrategy_SLAVE()
        //{
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - SetLoggingStrategy_SLAVE SCRITTURA  -----------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");
        //        byte[] txBuffer = new byte[2];
        //        txBuffer[0] = 0x00;
        //        txBuffer[1] = 0x01; // 1 = circolare
        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.LoggingStrategy_SLAVE), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} -SCRITTURA LoggingStrategy SLAVE ESEGUITA CORRETTAMENTE -----------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - SCRITTURA LoggingStrategy SLAVE FALLITA -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - SetLoggingStrategy_SLAVE exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }

        //}
        //////////////////////////////////////////////////////////////

        //private void SetLoggerParameter_1() {
        //    try
        //    {
        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - SetLoggerParameter_1 SCRITTURA  -------------------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");
        //        byte[] txBuffer = new byte[20];
        //        txBuffer[0] = 0x00;
        //        txBuffer[1] = 0x01; // abilitiamo la lettura del primo record del sensore 2

        //        txBuffer[2] = 0x00;
        //        txBuffer[3] = 0x02;

        //        txBuffer[4] = 0x00;
        //        txBuffer[5] = 0x0A;

        //        txBuffer[6] = 0x00;
        //        txBuffer[7] = 0x00;

        //        txBuffer[8] = 0x00;
        //        txBuffer[9] = 0x00;

        //        txBuffer[10] = 0x00;
        //        txBuffer[11] = 0x00;

        //        txBuffer[12] = 0x00;
        //        txBuffer[13] = 0x00;

        //        txBuffer[14] = 0x00;
        //        txBuffer[15] = 0x00;

        //        txBuffer[16] = 0x00;
        //        txBuffer[17] = 0x00;

        //        txBuffer[18] = 0x00;
        //        txBuffer[19] = 0x00; 



        //        bool bRetVal = WriteObject(new FioMnemonicObject(FIOObjectId.RecordStructure), txBuffer);
        //        if (bRetVal)
        //            LoggerManager.Info("ID {0} -SCRITTURA SetLoggerParameter_1 ESEGUITA CORRETTAMENTE -----------------", anagrafica.IDTLT);
        //        else
        //            LoggerManager.Info("ID {0} - SCRITTURA SetLoggerParameter_1 FALLITA -------------------------------", anagrafica.IDTLT);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - SetLoggerParameter_1 exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }

        //}

        //private void AskLoggerParameter_1()
        //{
        //    try
        //    {
        //        //leggo lo stato del logger 
        //        //Serve ? Posso leggere i dati se lo stato del logger è attivo ?
        //        //Non c'è l'oggetto nell' interprete dei comandi FIO2 quindi per ora ipotizzo non serva.
        //        //lascio comentato le due righe qui sotto.

        //        //byte[] rxBuffer_StatoLogger = ReadObject(new FioMnemonicObject(FIOObjectId.), 1);
        //        //LoggerManager.Info("ID {0} - Stato del logger : {1}", anagrafica.IDTLT, rxBuffer_StatoLogger);

        //        LoggerManager.Info("=========================================================================================================");
        //        LoggerManager.Info("ID {0} - AskLoggerParameter_1 LETTURA PARAMETRI LOGGER  -------------------------------", anagrafica.IDTLT);
        //        LoggerManager.Info("=========================================================================================================");



        //        //leggo il numero di record
        //        byte[] rxBuffer_RecordNumber = ReadObject(new FioMnemonicObject(FIOObjectId.RecordStructure) ,1);


        //        //Only for log :
        //        LoggerManager.Info("ID {0} - CONFIGURAZIONE PARAMETRI DISPOSITIVO : ", anagrafica.IDTLT);
        //        int REG_NUMBER = 219;
        //        string strDESC = "DESCR";
        //        for (int i = 0; i < (rxBuffer_RecordNumber.Length / 2); i++) 
        //        {

        //            LoggerManager.Info("REGISTER N°: {0}  -  VAR_TAB ID : {1} {2}  -  DESC : {3}", REG_NUMBER, rxBuffer_RecordNumber[(i * 2)], rxBuffer_RecordNumber[(i * 2) + 1], strDESC);
        //            REG_NUMBER++;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("ID {0} - AskLoggedData exception {1} | {2}", ex, anagrafica.IDTLT, ex.Message);
        //    }
        //}
        #endregion //PROVE_MLC
        protected CommunicationMode CheckCallingAlarm(CommunicationMode communicationMode)
        {
            UInt16 usAll;
            if (!ReadUint(FIOObjectId.LoggedAlarmsCnt, out usAll))
                return communicationMode;
            if (usAll != 0)
                return CommunicationMode.Alarm;
            return communicationMode;

        }
        protected bool IsCallingAlarm()
        {
            UInt16 usAll;
            if (!ReadUint(FIOObjectId.LoggedAlarmsCnt, out usAll))
                return false;
            if (usAll != 0)
                return true;
            return false;

        }
        #endregion Protected Method

        #region firmware download
        protected override uint getSegmentLength()
        {
            return 512;
        }

        protected override bool getSlaveAndAreaValues(string fileName, out byte slave, out Area area)
        {
            byte[] tmpSegment;
            availableCommands.FirmwareCache.Read(fileName, 0, 8, out tmpSegment);
            string fileType = Encoding.ASCII.GetString(tmpSegment);

            slave = 0;
            if (string.Equals(fileType, "MINIDL-H", StringComparison.Ordinal))
            {
                area = Area.UpgradeFirmware;
            }
            else if (string.Equals(fileType, "MINIDL-L", StringComparison.Ordinal))
            {
                area = Area.UpgradeFirmwareMicroL;
            }
            else
            {
                LoggerManager.Warn("This is not a MiniDL firmware file");
                area = Area.UpgradeFirmware;
                return false;
            }
            return true;
        }

        protected override bool firmwareValidate(string activationTimeStr, byte slave, Area area, uint fileSize, ushort firmwareCRC)
        {
            int validationTime = 10000; //tempo necessario alla validazione. da aggiungere al normale timeout
            LoggerManager.Info("Immediate firmware validation");
            ushort swappedCrc = UintHelper.SwapUshort(firmwareCRC);
            return ((FIO_ECUProtocol)baseProtocol).Validate(slave, area, fileSize, swappedCrc, validationTime);
        }

        //Questo è necessario perche negli Exploer mini il calcolo del CRC del firmware deve partire dal byte 32
        protected override void segmentCRCCalculate(uint address, ref ushort firmwareCRC, byte[] tmpSegment)
        {
            byte[] firstSegment;
            if (address == 0)
            {
                firstSegment = new byte[tmpSegment.Length - 32];
                Array.Copy(tmpSegment, 32, firstSegment, 0, firstSegment.Length);
                firmwareCRC = CRC16_MODBUS_l.Crc.Calculate(firstSegment, 0, firstSegment.Length);
            }
            else
            {
                firmwareCRC = CRC16_MODBUS_l.Crc.CalculateContinue(firmwareCRC, tmpSegment);
            }
            LoggerManager.Debug("firmwareCRC = 0x{0:X2}", firmwareCRC);
        }

        #endregion
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================

    public class ExplorerMINIDLCommandsFromMDM : ExplorerDLCommandsFromMDM
    {
        protected override List<FioObjectReport> Encode(MdmCommand CommandCode, string value)
        {
            int iParameterRequired = -1;
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.RIFTEL10:
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            ushort porta;
                            ushort.TryParse(sValues[2], out porta); //Il terzo parametro potrebbe non essere esplicitamente valorizzato, in tal caso assumo 0
                            return Command_RifTel10(sValues[0], sValues[1], porta);
                        }
                        break;

                    case MdmCommand.RIFTEL20:
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            ushort porta;
                            ushort.TryParse(sValues[2], out porta);
                            return Command_RifTel20(sValues[0], sValues[1], porta);
                        }
                        break;
                    case MdmCommand.RIFTEL30:
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            ushort porta;
                            ushort.TryParse(sValues[2], out porta);
                            return Command_RifTel30(sValues[0], sValues[1], porta);
                        }
                        break;
                    case MdmCommand.RIFTEL40:
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            ushort porta;
                            ushort.TryParse(sValues[2], out porta);
                            return Command_RifTel40(sValues[0], sValues[1], porta);
                        }
                        break;
                    // da provare e verificare 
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

        protected override List<FioObjectReport> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            return Command_RifTel(tipo, indirizzo, porta, FIOObjectId.CallStrategyInfo1);
        }

        protected List<FioObjectReport> Command_RifTel20(string tipo, string indirizzo, ushort porta)
        {
            return Command_RifTel(tipo, indirizzo, porta, FIOObjectId.CallStrategyInfo2);

        }
        protected List<FioObjectReport> Command_RifTel30(string tipo, string indirizzo, ushort porta)
        {
            return Command_RifTel(tipo, indirizzo, porta, FIOObjectId.CallStrategyInfo3);
            // da testare 
        }
        protected List<FioObjectReport> Command_RifTel40(string tipo, string indirizzo, ushort porta)
        {
            return Command_RifTel(tipo, indirizzo, porta, FIOObjectId.CallStrategyInfo4);
            // da testare 
        }

        private List<FioObjectReport> Command_RifTel(string tipo, string indirizzo, ushort porta, FIOObjectId Id)
        {

            string sCompleteAddress = indirizzo;
            if (porta != 0)
                sCompleteAddress += ":" + porta.ToString();
            if (sCompleteAddress.Length > 22)
            {
                ErrorMessage = string.Format("Address field is too long: '{0}' is {1} byte long when the max is 22", indirizzo, indirizzo.Length);
                return null;
            }
            // per prima cosa se siamo nel caso di sms attivo la send all agli sms 


            byte[] txBuffer = new byte[24];


            switch (tipo.ToUpper())
            {
                case "SMS":
                    txBuffer[1] = 0x03;
                    break;
                case "GSM":
                    txBuffer[1] = 0x01; // nn arriva 
                    break;
                case "GPRS":
                    txBuffer[1] = 0x02;
                    break;
                default:
                    ErrorMessage = string.Format("'{0}' type not implemented for this device", tipo);
                    return null;
            }
            // chr(43)  + da levare ? 
            Array.Copy(Encoding.ASCII.GetBytes(sCompleteAddress), 0, txBuffer, 2, sCompleteAddress.Length);

            FioMnemonicObject spObj = new FioMnemonicObject(Id, FIOChannel.Default);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            lObjectReports.Add(new FioObjectReport(spObj, txBuffer));
            if (tipo.ToUpper() == "SMS")
            {
                byte[] actBuff = new byte[2];
                actBuff[1] = 0x02;
                FioMnemonicObject spObjAct = new FioMnemonicObject(FIOObjectId.SMSActive, FIOChannel.Default);
                // To do Modificare web per farlo arrivare nel terzo parametro ( porta) per il tipo sms 
                lObjectReports.Add(new FioObjectReport(spObjAct, actBuff));
            }


            // 
            return lObjectReports;

            /*
            //byte[] GSMNumero_Buffer = ASCIIEncoding.UTF8.GetBytes(sCompleteAddress.PadRight(22, '\0'));
            byte[] GSMNumero_Buffer = Encoding.ASCII.GetBytes(sCompleteAddress.PadRight(22, '\0'));
            byte[] txBuffer = new byte[24];
            if ((tipo.ToUpper() == "SMS") || (tipo.ToUpper() == "GSM"))
            {
                //Type; gsmnumero pad con chr(32)
                if (tipo.ToUpper() == "SMS")
                {
                    txBuffer[0] = 0x00;
                    txBuffer[1] = 0x03;
                }
                else 
                {
                    txBuffer[0] = 0x00;
                    txBuffer[1] = 0x01;
                }
            }
            else 
            {
                if (tipo.ToUpper() == "GPRS")
                {
                    txBuffer[0] = 0x00;
                    txBuffer[1] = 0x02;
                }
                else
                {
                    //type; ip:port
                    ErrorMessage = string.Format("'{0}' type not implemented for FIO device (only 'GPRS')", tipo);
                    return null;
                }            
            }

            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.CallStrategyInfo1, FIOChannel.Default);

            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            for (int i = 0; i < GSMNumero_Buffer.Length; i++)
            {
                txBuffer[i + 2] = GSMNumero_Buffer[i];
            }

            lObjectReports.Add(new FioObjectReport(spObj, txBuffer));
            return lObjectReports;
             */
        }
    }
}
