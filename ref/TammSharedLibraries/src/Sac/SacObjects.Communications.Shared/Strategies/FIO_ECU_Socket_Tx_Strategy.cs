using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class FIO_ECU_Socket_Tx_Strategy : FIO_ECU_Socket_Rx_Strategy, IRealTimeSurvey
    {
        readonly static TimeSpan MAX_LOG_DEPTH = TimeSpan.FromDays(1);

        public FIO_ECU_Socket_Tx_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
        }

        protected RealTimeData _rtdExport;
        protected ushort[] usReadEvents = new ushort[3];  //Usati per la lettura STD, nella RT24 i database vengono svuotati

        public IStrategyResult InitRealTimeData(RealTimeData rtd)  //Richiesta da IRealTimeSurvey
        {
            _rtdExport = rtd;

            //Vecchio codice: i dati appena letti venivano inseriti nella struttura condivisa con i RealTimeManager
            IStrategyResult srResult = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.FIOECU); //Nuova struttura personalizzata
            srResult.InternalInfo = new ExtraInfo();
            srResult.InternalInfo.rtData = new RealTimeData();  //Serve solo per appoggiare i risultati delle letture RT

            srResult.IDTLT = anagrafica.IDTLT;
            srResult.CommMode = CommunicationMode.RealTime;

            //Determinazione composizione sistema per scegliere quali moduli interrogare per le letture
            FIOECUConf configurazione = new FIOECUConf();
            configurazione.DeviceComposition = GetDeviceComposition(); //------------- Configurazione del dispositivo

            srResult.AUX = GetDeviceComposition(); //---------------------- Configurazione del dispositivo
            configurazione.DeviceComposition = srResult.AUX;
            anagrafica.Parameters.parameters.AUX = srResult.AUX;

            srResult.CurrentDeviceConfiguration = configurazione;
            if (configurazione.DeviceComposition == null)
                return null;

            //Personalizzazione dati RealTime
            int nECU = _Protocol.IsECU2Available ? 2 : 1;
            //Instanziazione oggetti per copia condivisa con RTM (Struttura dati principale)
            lock (rtd.rtdResultsLock)
            {
                SetupSpecifiDataStructures(rtd.rtdResults, srResult.InternalInfo.rtData.rtdResults, nECU);  //Ogni FIO prepara i propri
                rtd.rtdResults.Cost = srResult.InternalInfo.rtData.rtdResults.Cost;
            }
            srResult.CommunicationStartTime = DateTime.Now;

            //Realtime24/7
            InitLogCheck(rtd.rtdResults.lLoggedMeasures != null);

            ExecuteRealTimeIntro(srResult);
            return srResult;
        }

        protected virtual void SetupSpecifiDataStructures(RealTimeDataResults rtdrBuffer, RealTimeDataResults rtdrWork, int n)
        {
            //Instanziazione oggetti per copia di accesso per letture asincrone
            rtdrBuffer.rtParameter = new FIO_RealTimeParameter(n);  //La presenza di queste strutture indica l'avvenuta connessione. Tenere d'occhio il timestamp.
            rtdrBuffer.rtReading = new FIO1_RealTimeReading(n);      //Saranno vuote (o non significative) fino al termine del primo ciclo.

            //Instanziazione oggetti per copia di lavoro in strategia
            //TODO: utile ai tempi della refresh, rimuovibile adesso? La lascio per non dovere usare lock in fase di PUSH all'MDM
            rtdrWork.rtParameter = new FIO_RealTimeParameter(n);   //Pezzi di dati saranno copiati da qui alla struttura principale quando disponibili
            rtdrWork.rtReading = new FIO1_RealTimeReading(n);       //L'intera struttura viene swappata con la principale quando dati più freschi sono disponibili
            rtdrWork.lLoggedMeasures = (rtdrBuffer.lLoggedMeasures == null) ? null : new List<RecordLOG>(); //Un valore null indica che non c'è bisogno del log
            rtdrWork.IDTLT = rtdrBuffer.IDTLT;
            rtdrWork.Cost = Costruttore.FIORENTINI_FIO;
        }

        #region Last timestamp read from log ----------------------------------------------------------------------------------

        protected DateTime GetLastTimestampReadFromLog(bool MainLine)
        {
            DateTime tmp = TraceMeasuresFastLog.GetLastTimestampReadFromLog(anagrafica.IDTLT, MainLine);
            DateTime MinLoggable = DateTime.Now - MAX_LOG_DEPTH;
            return Max(tmp, MinLoggable, anagrafica.DTI);
        }
        private DateTime Max(DateTime a, DateTime b, DateTime c)
        {
            long ticks = Math.Max(a.Ticks, b.Ticks);
            ticks = Math.Max(ticks, c.Ticks);
            return new DateTime(ticks);
        }
        protected void SetLastTimestampReadFromLog(DateTime Timestamp, bool MainLine)
        {
            TraceMeasuresFastLog.SetLastTimestampReadFromLog(anagrafica.IDTLT, Timestamp, MainLine);
        }

        #endregion

        private void ExecuteRealTimeIntro(IStrategyResult sr)
        {
            if (!Login())
            {
                sr.CommunicationResult = MeterCommunicationResult.KO_SecurityError;
                // Un po' brutale ma se voglio interrompere è il modo più semplice senza annullare la sr 
                throw new Exception("Login Failed");
            }


            //Letture che non vale la pena di ripetere ad ogni ciclo
            //SetObject(new FIOECU_LogicalObject(FIOECUObjectId.ParSacAddress), Encoding.ASCII.GetBytes("2.228.97.141    ")); //<-- 16 caratteri            
            ParametersRequestForPeCD(sr);
            if (_Protocol.IsECU1Available)
                ParametersRequestForECU(FIOChannel.Line1, sr);
            if (_Protocol.IsECU2Available)
                ParametersRequestForECU(FIOChannel.Line2, sr);
        }

        #region Gestione gruppi di parametri ----------------------------------------------------------------------------------

        protected void ParametersRequestForPeCD(IStrategyResult sr)
        {
            //Segnalazione dei parametri da  leggere durante il ciclo delle letture.
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParSacAddress));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParPatrols));
        }
        protected virtual void ParametersRequestForECU(FIOChannel module, IStrategyResult sr)
        {
            //Segnalazione dei parametri da  leggere durante il ciclo delle letture.
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParCommons, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParCompensation, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParLimitation, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParRemote, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParRemoteShtdwn, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParFlowMeasure1, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParFlowMeasure2, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.MOD_status, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.Rec_All_Ai, module));

            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay1Get, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay2Get, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay3Get, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay4Get, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay5Get, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay6Get, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay7Get, module));
        }

        //private FioMnemonicObject BuildCompleteObject(FIOObjectId objId)
        //{
        //    return new FioMnemonicObject(objId);
        //}
        //private FioMnemonicObject BuildCompleteObject(FIOObjectId objId, FIOChannel module)
        //{
        //    return new FioMnemonicObject(objId, module);
        //}

        //List<FIO_LogicalObject> ParameterToLoad = new List<FIO_LogicalObject>();
        protected List<FioMnemonicObject> ParameterToLoad = new List<FioMnemonicObject>();

        //Una volta letti vengono rimossi dalla lista per non ripetere sempre la lettura
        //L'esecuzione di alcuni comandi reintroduce parametri da leggere (tipicamente a seguito di una loro modifica)
        protected int CheckParameterToLoad(IStrategyResult sr)
        {
            int iResult = 0;
            //foreach (FIO_LogicalObject item in ParameterToLoad.Distinct(new FIOECU_LogicalObjectEqualityComparer()))
            foreach (FioMnemonicObject item in ParameterToLoad.Distinct(new FioMnemonicObjectEqualityComparer()))
            {
                if (LoadParameters(item, sr))
                    iResult++;
            }
            ParameterToLoad.Clear();
            return iResult;
        }


        /// <summary>
        /// Prelievo parametri dal dispositivo e copia nella struttura condivisa
        /// </summary>
        /// <param name="lObject">Oggetto ga leggere</param>
        /// <param name="sr">Strategy Result</param>
        /// <returns>False in caso di fallimento nella lettura da dispositivo</returns>
        protected bool LoadParameters(FioMnemonicObject completeObject, IStrategyResult sr)
        {
            if (!StoreObject(completeObject, sr))            //Estrazione dei dati dal dispositivo verso la struttura dati locale
                return false;
            ShareParameters(completeObject, sr);             //Estrazione dei dati dalla struttura dati locale alla struttura dati condivisa            
            return true;
        }

        /// <summary>
        /// Copia dati dalle strutture dati locali alla condivisa
        /// </summary>
        /// <param name="lObject">Logical object da copiare</param>
        /// <param name="sr">Strategy result contenente la copia locale</param>
        /// <returns>True se l'oggetto indicato corrispone ad una struttura dati locale</returns>
        private bool ShareParameters(FioMnemonicObject cObject, IStrategyResult sr)
        {
            FIOECUConf meterConfiguration = (FIOECUConf)sr.CurrentDeviceConfiguration;
            //Copia dei valori letti dalla struttura dati locale alla struttura dati condivisa
            if (cObject.channel == FIOChannel.Common) // FIOSlave.PeCD)    //Share P&CD parameters -------------------------------------------------
            {
                FIO_RealTimeParameter.PeCDParameters rtPeCDParameter = ((FIO_RealTimeParameter)_rtdExport.rtdResults.rtParameter).PeCDParn;
                lock (_rtdExport.rtdResultsLock)
                    switch (cObject.id)
                    {
                        case FIOObjectId.ParSacAddress:
                            rtPeCDParameter.ParameterRifTel = new FIOECUConf.ParRifTel(meterConfiguration.ParameterRifTel);
                            break;
                        case FIOObjectId.ParPatrols:
                            rtPeCDParameter.ParameterPatrol = new FIOECUConf.ParPatrol(meterConfiguration.ParameterPatrols);
                            break;
                        default:
                            return false;
                    }
            }
            else                                        //Share ECU parameters --------------------------------------------------
            {
                FIO_RealTimeParameter.ECUParameters rtEcuParameter = ((FIO_RealTimeParameter)_rtdExport.rtdResults.rtParameter).ECUParn[LineIndex(cObject.channel)];
                lock (_rtdExport.rtdResultsLock)
                {
                    rtEcuParameter.FIO_mode = meterConfiguration.FIO_mode;

                    switch (cObject.id)
                    {
                        case FIOObjectId.ParRemote:
                            rtEcuParameter.ParameterRemote = new FIOECUConf.ParRemote(meterConfiguration.ParameterRemote);
                            break;
                        case FIOObjectId.ParCompensation:
                            rtEcuParameter.ParameterCompensation = new FIOECUConf.ParCompensation(meterConfiguration.ParameterCompensation);
                            break;
                        case FIOObjectId.ParLimitation:
                            rtEcuParameter.ParameterFlowLimitation = new FIOECUConf.ParFlowLimitation(meterConfiguration.ParameterFlowLimitation);
                            break;
                        case FIOObjectId.ParCommons:
                            rtEcuParameter.ParameterCommons = new FIOECUConf.ParCommons(meterConfiguration.ParameterCommons);
                            break;
                        case FIOObjectId.ParFlowMeasure1:
                        case FIOObjectId.ParFlowMeasure2:
                            rtEcuParameter.ParameterFlowMeasure = new FIOECUConf.ParFlowMeasure(meterConfiguration.ParameterFlowMeasure);
                            break;
                        case FIOObjectId.ParRemoteShtdwn:
                            rtEcuParameter.ParameterRemoteShtdwn = new FIOECUConf.ParRemoteShtdwn(meterConfiguration.ParameterRemoteShtdwn);
                            break;
                        case FIOObjectId.MOD_status:
                            rtEcuParameter.ParameterModulationStyle = new FIOECUConf.ParModulationStyle(meterConfiguration.ParameterModulationStyle);
                            break;
                        case FIOObjectId.Rec_All_Ai:
                            rtEcuParameter.ParameterAnalogThreshold = new FIOECUConf.ParAnalogThreshold(meterConfiguration.ParameterAnalogThreshold.x[LineIndex(cObject.channel)]);
                            LoggerManager.Debug($"ID {sr.IDTLT} - Read Rec_All_Ai for index {LineIndex(cObject.channel)}: {rtEcuParameter.ParameterAnalogThreshold}");
                            break;
                        case FIOObjectId.ParProfileDay7Get:
                            rtEcuParameter.ParameterProfile7x7 = new FIOECUConf.ParProfile(meterConfiguration.ParameterProfile);
                            break;

                        default:
                            return false;
                    }
                }
            }
            return true;
        }

        private static int LineIndex(FIOChannel channel)
        {
            return (channel == FIOChannel.Line2) ? 1 : 0;
        }

        #endregion

        /// <summary>
        /// Strategia di realtime
        /// </summary>
        /// <param name="sr">Struttura di appoggiod ei risultati</param>
        public void ExecuteRealTimeSurvey(IStrategyResult sr)  //Richiesta da IRealTimeSurvey
        {
            bool bSomeNews = false;

            //Comandi. Da tenere come prima istruzione del ciclo per non vedere più i dati vecchi con esito comandi OK
            ExecuteCommands(sr);
            //Parametri
            CheckParameterToLoad(sr);
            //Letture (sia STD che RT24)
            bSomeNews |= ExecuteRealTimeReading(sr);

            sr.CommunicationResult = executeResult;
            if (sr.CommunicationResult == MeterCommunicationResult.NOK_HostNotResponding)
            {
                //Se il timeout è scaduto su una comunicazione diretta all'ECU è conveniente mandare una comunicazione di disconnessione al P&CD
                //perché potrebbe essere sempre connesso e negare quindi le successive nuove richieste di connessione fino a scadenza TimeOut
                LoggerManager.Debug("ID {0} - Sending command END_DATA_COMMUNICATION", anagrafica.IDTLT);
                ActivateCommand(new FioMnemonicObject(FIOObjectId.END_DATA_COMMUNICATION));
            }
        }

        public bool Login()
        {
            if (_Protocol.IsSecure)
            {
                if (_Protocol.Login(Encoding.ASCII.GetBytes(anagrafica.Profile.PSW0), StringByteHelper.StringToByteArray(anagrafica.Profile.KEY_MANAGEMENT)) != LoginResult.LoginOk)
                {
                    LoggerManager.Debug("ID {0} - Login Failed", anagrafica.IDTLT);
                    return false;
                }
            }
            return true;
        }

        public override byte[] GetPassword(string password)
        {
            return Encoding.ASCII.GetBytes(password);
        }

        protected virtual FIOECUCommandsFromMDM GetSpecificCommand
        {
            get
            {
                return new FIOECUCommandsFromMDM();
            }
        }

        // Lettura ritardata set comandi profili(pas)
        // La rilettura immediata dopo il comando di scrittura recupera i valori vecchi ed un ritardo di 5 second non ha
        // sortito effetto .... non rimane che aspettare i ciclo successivo
        bool readProfile = false;

        /// <summary>
        /// Metodo per l'invio dei comandi al dispositivo, impone la rilettura dei parametri coinvolti con il comando
        /// </summary>
        /// <param name="sr">Struttura dati per le informazioni di input e di output</param>
        private void ExecuteCommands(IStrategyResult sr)
        {
            if (readProfile)
            {
                readProfile = false;
                ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay1Get, FIOChannel.Line1));
                ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay2Get, FIOChannel.Line1));
                ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay3Get, FIOChannel.Line1));
                ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay4Get, FIOChannel.Line1));
                ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay5Get, FIOChannel.Line1));
                ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay6Get, FIOChannel.Line1));
                ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay7Get, FIOChannel.Line1));
            }

            //Estrazione della lista di comandi dalla lista comune
            lock (_rtdExport.rtdRequestsLock)
            {
                if (_rtdExport.lNewCommands.Count == 0)
                    return;
                commands = _rtdExport.lNewCommands;
                _rtdExport.lNewCommands = new List<StrategyCommand>();
            }
            SendCommands(sr, GetSpecificCommand);
            //TODO Verificare che la Lista commands resti popolata dopo l'esecuzione del metodo SendCommands
            //Selezione dei parametri da rileggere in conseguenza del comando inviato
            foreach (MeterCommandResult mcr in sr.CommandResults.FindAll(em => em.Esito == StatoComando.Ok))
            {
                foreach (StrategyCommand sc in commands.FindAll(cmd => cmd.Ticket == mcr.Ticket))
                {
                    MdmCommand CommandCode = (MdmCommand)Enum.Parse(typeof(MdmCommand), sc.Key, true);
                    //switch (sc.Key)
                    switch (CommandCode)
                    {
                        //case "FIOECU_MODSTATUS":        //******************
                        case MdmCommand.FIOECU_MODSTATUS:
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.MOD_status, FIOChannel.Line1));
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.FIO_mode, FIOChannel.Line1)); //?? Utile? Nel FIO1 no :-(
                            break;
                        //case "FIOECU_SETPOINT":         //******************
                        case MdmCommand.FIOECU_SETPOINT:
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParRemote, FIOChannel.Line1));
                            break;
                        //case "FIOECU_COMPENSATION":     //******************
                        case MdmCommand.FIOECU_COMPENSATION:
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParCompensation, FIOChannel.Line1));
                            break;
                        //case "FIOECU_FLOWLIMIT":        //******************
                        case MdmCommand.FIOECU_FLOWLIMIT:
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParLimitation, FIOChannel.Line1));
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.FIO_mode, FIOChannel.Line1)); //?? utile? Nel FIO1 no :-(
                            break;
                        //case "FIOECU_COMMON":           //******************
                        case MdmCommand.FIOECU_COMMON:
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParCommons, FIOChannel.Line1));
                            break;
                        //case "FIOECU_SMSALARM":         //******************
                        case MdmCommand.FIOECU_SMSALARM:
                            break;
                        //case "WAKEUP1":
                        case MdmCommand.WAKEUP1:
                        //case "FIOECU_PATROL":           //******************
                        case MdmCommand.FIOECU_PATROL:
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParPatrols));
                            break;
                        //---------------------------------------------------------------------------------------------------------
                        //case "FIOECU_RAW":              //******************
                        case MdmCommand.RAW:
                            //ExecuteRealTimeIntro(sr);
                            break;
                        //case "FIOECU_FLOWMEASURE":      //******************
                        case MdmCommand.FIOECU_FLOWMEASUREMENT:
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.AirRelativeDensity, FIOChannel.Line1));
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParFlowMeasure1, FIOChannel.Line1));
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParFlowMeasure2, FIOChannel.Line1));
                            break;
                        //case "FIOECU_CUSTOMDISCONNECTION":     //******************
                        case MdmCommand.FIOECU_CUSTOMDISCONNECTION:
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParRemoteShtdwn, FIOChannel.Line1));
                            break;
                        //case "FIOECU_DIGITALDEFAULSTATUS":
                        case MdmCommand.FIOECU_DIGITALDEFAULSTATUS:
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.DigIActiveLevel, FIOChannel.Line1));
                            break;
                        //case "FIOECU_ANALOGINPUTS":     //Il reale input modificato dal comando è quello indicato dal primo parametro ma per semplicità rileggo tutti
                        case MdmCommand.FIOECU_ANALOGINPUTS_1:
                        case MdmCommand.FIOECU_ANALOGINPUTS_2:
                        case MdmCommand.FIOECU_ANALOGINPUTS_3:
                        case MdmCommand.FIOECU_ANALOGINPUTS_4:
                        case MdmCommand.FIOECU_ANALOGINPUTS_5:
                        case MdmCommand.FIOECU_ANALOGINPUTS_6:
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.Rec_All_Ai, FIOChannel.Line1));
                            break;
                        //case "RIFTEL10":                //******************
                        case MdmCommand.RIFTEL10:
                            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParSacAddress));
                            break;
                        //case "FIOECU_SETPROFILING":
                        case MdmCommand.FIOECU_SETPROFILING:
                            //ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay1Get, FIOChannel.Line1));
                            //ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay2Get, FIOChannel.Line1));
                            //ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay3Get, FIOChannel.Line1));
                            //ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay4Get, FIOChannel.Line1));
                            //ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay5Get, FIOChannel.Line1));
                            //ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay6Get, FIOChannel.Line1));
                            //ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.ParProfileDay7Get, FIOChannel.Line1));
                            readProfile = true;
                            break;
                        default:
                            break;
                    }
                }
            }

            //Qui sarebbe stato possibile aggiornare il DB con l'esito dei comandi ma non è accessibile

            lock (_rtdExport.rtdResultsLock)
            {
                _rtdExport.rtdResults.lExecutedCommands.AddRange(sr.CommandResults);   //I nuovi valori si aggiungono i vecchi, la lista viene svuotata dalla Refresh()
                sr.CommandResults = new List<MeterCommandResult>(); // resetto struttura
            }
        }

        //Readings

        /// <summary>
        /// Selezione dl tipo di strategia da eseguire per la lettura dei dati RT
        /// </summary>
        /// <param name="sr">Struttura dati di supporto</param>
        /// <returns>True se qualche dato è stato ricevuto</returns>
        private bool ExecuteRealTimeReading(IStrategyResult sr)
        {
            if (sr.InternalInfo.rtData.rtdResults.lLoggedMeasures == null)
                return ExecuteRealTimeReadingStd(sr);
            else
                return ExecuteRealTimeReading24(sr);
        }

        //STD

        /// <summary>
        /// Lettura dati in RealTimeStandard dai canali disponibili
        /// </summary>
        /// <param name="sr">Struttura dati di supporto</param>
        /// <returns>True se qualche dato è stato ricevuto</returns>
        protected virtual bool ExecuteRealTimeReadingStd(IStrategyResult sr)
        {
            bool bSomethingNew = false;
            bSomethingNew = RealTimeReadingsPeCD(sr);
            if (_Protocol.IsECU1Available)
                bSomethingNew |= RealTimeReadingsECU(FIOChannel.Line1, sr);
            if (_Protocol.IsECU2Available)
                bSomethingNew |= RealTimeReadingsECU(FIOChannel.Line2, sr);
            return bSomethingNew;
        }

        /// <summary>
        /// Lettura dei valori volatili (le tre grandezze analogiche Pu, Pd e Apertura% e lo Stato di modulazione
        /// </summary>
        /// <param name="module">Modulo ECU da cui leggere</param>
        /// <param name="sr">Struttura utilizzata dai metodi standard per l'appoggio dei risultati</param>
        /// <returns></returns>
        private bool RealTimeReadingsDataECU(FIOChannel module, IStrategyResult sr)
        {
            bool bResult = false;
            //Diagnostica
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.Diagnostic, module), sr);
            //Stato della Limitazione di portata
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.LIM_status, module), sr);
            //Portata calcolata corretta
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.Qb, module), sr);
            //Ingressi digitali
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.DigICurrentValue, module), sr);
            //Setpoint della pressione
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.P_SetPoint, module), sr);
            //Status dispositivo ECU
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.StatusECU, module), sr);
            //Allarmi
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.Rec_All_Ai, module), sr);
            //Grandezze Analogiche
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.Rec_Analog_In, module), sr); //con una sola lettura acquisisco coefficienti di linearizzazione e valori per tutte e tre le grandezze analogiche
            //contatori
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.Counters, module), sr);      //con una sola lettura acquisisco coefficienti di linearizzazione e valori per tutte e tre le grandezze analogiche
            return bResult;
        }

        /// <summary>
        /// Lettura dei valori volatili (le tre grandezze analogiche Pu, Pd e Apertura% e lo Stato di modulazione
        /// </summary>
        /// <param name="module">Modulo ECU da cui leggere</param>
        /// <param name="sr">Struttura utilizzata dai metodi standard per l'appoggio dei risultati</param>
        /// <returns></returns>
        private bool RealTimeReadingsECU(FIOChannel module, IStrategyResult sr)
        {
            bool bResult = RealTimeReadingsDataECU(module, sr);

            //Lettura Eventi
            EventLogHelper Log = new EventLogHelper(module, FIO1EventLogSet);
            int nEventiLetti = AskForGenericEvents(Log, sr, false, usReadEvents[(int)module - 1]);  //Non cancellare gli eventi perché altrimenti potrebbero andare persi
            if (nEventiLetti > 0)
            {
                bResult = true;
                usReadEvents[(int)module - 1] += (ushort)nEventiLetti;
            }
            return bResult;
        }

        /// <summary>
        /// Lettura dei valori volatili del modulo P&CD
        /// </summary>
        /// <param name="sr">Struttura utilizzata dai metodi standard per l'appoggio dei risultati</param>
        /// <returns></returns>
        private bool RealTimeReadingsDataPeCD(IStrategyResult sr)
        {
            bool bResult = false;
            //GSM signal strength
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.CampoGSM), sr);
            //Stato dei dispositivi
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.StatusPeCD), sr);
            return bResult;
        }

        /// <summary>
        /// Lettura dei valori volatili del modulo P&CD
        /// </summary>
        /// <param name="sr">Struttura utilizzata dai metodi standard per l'appoggio dei risultati</param>
        /// <returns></returns>
        private bool RealTimeReadingsPeCD(IStrategyResult sr)
        {
            bool bResult = RealTimeReadingsDataPeCD(sr);
            //Lettura Eventi
            EventLogHelper Log = new EventLogHelper(FIOChannel.Common, FIO1EventLogSet);
            int nEventiLetti = AskForGenericEvents(Log, sr, false, usReadEvents[0]); //(int)FIOECUModule.PeCD - 1
            if (nEventiLetti > 0)
            {
                bResult = true;
                //usReadEvents[(int)FIOECUModule.PeCD] += (ushort)nEventiLetti;
                usReadEvents[0] += (ushort)nEventiLetti;
            }
            return bResult;
        }

        //24/7

        /// <summary>
        /// Lettura dati in RealTime24/7 da canale specifico
        /// </summary>
        /// <param name="sr">Struttura dati di supporto</param>
        /// <returns>True se qualche dato è stato ricevuto</returns>
        private bool ExecuteRealTimeReading24(IStrategyResult sr)
        {
            bool bSomethingNew = false;
            //bSomethingNew = RealTimeReadingsPeCD(sr);

            //RealTime
            bSomethingNew = RealTimeReadingsECUFastSample(sr);

            DateTime adesso = DateTime.Now;

            //Clock unico per tutti i moduli
            if (adesso > TimeToAdjustClock)
            {
                TimeToAdjustClock = adesso + CLOCK_CHECKING;
                AskForClock(sr.DiagnosticInformation);
            }

            //LOGs
            bSomethingNew |= RealTimeECUFastLog(sr, adesso);

            //Allarmi ???? Ma servono davvero ????? Dal momento che sono collegato 24/7 non ha senso la distinzione tra eventi ed allarmi come è intesa nel FIO
            //if (adesso > EcuDatabases[iCanale].TimeToCheckForAlarm)
            //{
            //    EventLogHelper Log = new EventLogHelper(module, AlarmLogSet);
            //    bSomethingNew |= (AskForGenericEvents(Log, sr, true, 0) > 0);                     //cancellare gli eventi letti
            //    EcuDatabases[iCanale].TimeToCheckForAlarm = adesso + LOG_CHECKING;                //La prossima estrazione avverrà tra 5'
            //}

            bSomethingNew |= ExecuteRealTimeDataReading(sr);

            //Eventi
            //bSomethingNew |= RealTimeECUEvents(sr, adesso);

            //SLOW SAMPLES
            bSomethingNew |= RealTimeReadingsECUSlowSample(sr, adesso);

            return bSomethingNew;
        }

        // #region diagnostica
        protected virtual bool ExecuteRealTimeDataReading(IStrategyResult sr)
        {
            bool bSomethingNew = false;
            bSomethingNew = RealTimeReadingsDataPeCD(sr);
            if (_Protocol.IsECU1Available)
                bSomethingNew |= RealTimeReadingsDataECU(FIOChannel.Line1, sr);
            if (_Protocol.IsECU2Available)
                bSomethingNew |= RealTimeReadingsDataECU(FIOChannel.Line2, sr);
            return bSomethingNew;
        }
        //#endregion

        #region Events

        private bool RealTimeECUEvents(IStrategyResult sr, DateTime adesso)
        {
            bool bSomethingNew = false;
            if (adesso > EcuDatabases.TimeToCheckForEvent)
            {
                if (_Protocol.IsECU1Available)
                {
                    EventLogHelper Log = new EventLogHelper(FIOChannel.Line1, FIO1EventLogSet);
                    bSomethingNew |= (AskForGenericEvents(Log, sr, true, 0) > 0);                     //cancellare gli eventi letti
                }
                if (_Protocol.IsECU2Available)
                {
                    EventLogHelper Log = new EventLogHelper(FIOChannel.Line2, FIO1EventLogSet);
                    bSomethingNew |= (AskForGenericEvents(Log, sr, true, 0) > 0);                     //cancellare gli eventi letti
                }
                EcuDatabases.TimeToCheckForEvent = adesso + LOG_CHECKING;                //La prossima estrazione avverrà tra 5'
            }
            return bSomethingNew;
        }

        #endregion

        ///// <summary>
        ///// Lettura dati in RealTime24/7 da canale specifico
        ///// </summary>
        ///// <param name="module">Modulo da interrogare</param>
        ///// <param name="sr">Struttura dati di supporto</param>
        ///// <returns>True se qualche dato è stato ricevuto</returns>
        //private bool RealTimeReadingsECU24(FIOChannel module, StrategyResult sr)
        //{
        //    int iCanale = (int)(module - 2);
        //    bool bSomethingNew = false;
        //    //RealTime
        //    bSomethingNew |= RealTimeReadingsECUFastSample(module, sr);

        //    DateTime adesso = DateTime.Now;
        //    //LOGs
        //    if (adesso > EcuDatabases[iCanale].TimeToCheckForLog)
        //    {
        //        bSomethingNew |= ExtractFastLog(module, sr, EcuDatabases[iCanale].InfoLog);
        //        //La prossima estrazione avverrà tra 30" se sono allineato, altrimenti al prossimo ciclo
        //        if ((EcuDatabases[iCanale].InfoLog.LastKnown - adesso).Duration() < LOG_SAMPLING)
        //            EcuDatabases[iCanale].TimeToCheckForLog = adesso + EcuDatabases[iCanale].InfoLog.SampleRate; //oppure + LOG_SAMPLING
        //    }
        //    //Allarmi ???? Ma servono davvero ????? Dal momento che sono collegato 24/7 non ha senso la distinzione tra eventi ed allarmi come è intesa nel FIO
        //    //if (adesso > EcuDatabases[iCanale].TimeToCheckForAlarm)
        //    //{
        //    //    EventLogHelper Log = new EventLogHelper(module, AlarmLogSet);
        //    //    bSomethingNew |= (AskForGenericEvents(Log, sr, true, 0) > 0);                     //cancellare gli eventi letti
        //    //    EcuDatabases[iCanale].TimeToCheckForAlarm = adesso + LOG_CHECKING;                //La prossima estrazione avverrà tra 5'
        //    //}
        //    //Eventi
        //    if (adesso > EcuDatabases[iCanale].TimeToCheckForEvent)
        //    {
        //        EventLogHelper Log = new EventLogHelper(module, FIO1EventLogSet);
        //        bSomethingNew |= (AskForGenericEvents(Log, sr, true, 0) > 0);                     //cancellare gli eventi letti
        //        EcuDatabases[iCanale].TimeToCheckForEvent = adesso + LOG_CHECKING;                //La prossima estrazione avverrà tra 5'
        //    }
        //    //SLOW SAMPLES
        //    if (adesso > EcuDatabases[iCanale].TimeToCheckForSlowSamples)
        //    {
        //        bSomethingNew |= RealTimeReadingsECUSlowSample(module, sr);
        //        EcuDatabases[iCanale].TimeToCheckForSlowSamples = adesso + SLOW_SAMPLING;
        //    }
        //    return bSomethingNew;
        //}

        #region Readings

        //FAST +--------------------
        protected virtual bool RealTimeReadingsECUFastSample(IStrategyResult sr)
        {
            bool bSomethingNew = false;
            if (_Protocol.IsECU1Available)
                bSomethingNew |= RealTimeReadingsECUFastSample(FIOChannel.Line1, sr);
            if (_Protocol.IsECU2Available)
                bSomethingNew |= RealTimeReadingsECUFastSample(FIOChannel.Line2, sr);
            return bSomethingNew;
        }

        /// <summary>
        /// Lettura valori alla massima velocità
        /// </summary>
        /// <param name="module">Modulo da interrogare</param>
        /// <param name="sr">Struttura di supporto</param>
        /// <returns>True se almeno un dato è stato letto</returns>
        private bool RealTimeReadingsECUFastSample(FIOChannel module, IStrategyResult sr)
        {
            bool bResult = false;
            //Macroblocco Sistema FIO
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.RtMacroBlock7, module), sr);
            //Macroblocco Acquisizione
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.RtMacroBlock2, module), sr);
            return bResult;
        }

        //SLOW +--------------------
        private bool RealTimeReadingsECUSlowSample(IStrategyResult sr, DateTime adesso)
        {
            bool bSomethingNew = false;
            if (adesso > EcuDatabases.TimeToCheckForSlowSamples)
            {
                if (_Protocol.IsECU1Available)
                {
                    bSomethingNew |= RealTimeReadingsECUSlowSample(FIOChannel.Line1, sr);
                }
                if (_Protocol.IsECU2Available)
                {
                    bSomethingNew |= RealTimeReadingsECUSlowSample(FIOChannel.Line2, sr);
                }
                EcuDatabases.TimeToCheckForSlowSamples = adesso + SLOW_SAMPLING;
            }
            return bSomethingNew;
        }

        /// <summary>
        /// Lettura dei valori che cambiano poco rapidamente
        /// </summary>
        /// <param name="module">Modulo da interrogare</param>
        /// <param name="sr">Struttura di supporto</param>
        /// <returns>True se almeno un dato è stato letto</returns>
        private bool RealTimeReadingsECUSlowSample(FIOChannel module, IStrategyResult sr)
        {
            bool bResult = false;
            ////Diagnostica
            //bResult |= StoreObject(new FIOECU_LogicalObject(module, FIOECUObjectId.ParRemoteShtdwn), sr);
            ////Status
            //bResult |= StoreObject(new FIOECU_LogicalObject(module, FIOECUObjectId.MOD_status), sr);
            return bResult;
        }

        #endregion

        #region Init RealTimeLog ----------------------------------------------------------------------------------------------

        /// <summary>
        /// Ritardi tra cicli
        /// </summary>
        readonly static TimeSpan LOG_SAMPLING = TimeSpan.FromSeconds(30);
        readonly static TimeSpan LOG_CHECKING = TimeSpan.FromMinutes(5);
        readonly static TimeSpan SLOW_SAMPLING = TimeSpan.FromHours(1);
        readonly static TimeSpan CLOCK_CHECKING = TimeSpan.FromHours(6);

        /// <summary>
        /// Predispone la lettura immediata degli eventi e degli allarmi, se i log sono richiesti verifica sia tutto pronto ed eventualemente inizializza
        /// </summary>
        /// <param name="logRequired">Indicazione di richiesta log (RT24)</param>
        private void InitLogCheck(bool logRequired)
        {
            EcuDatabases.TimeToCheckForEvent = EcuDatabases.TimeToCheckForSlowSamples = DateTime.MinValue;

            if (logRequired == false)
            {
                EcuDatabases.FastLogEnabled = false;
                EcuDatabases.SacTimeToCheckForLogOfLine1 = EcuDatabases.SacTimeToCheckForLogOfLine2 = DateTime.MaxValue;
                return;
            }
            if (!CheckFastLog())            //Verifica presenza log a 30" sui due possibili canali
                LoggerManager.Error("ID {0} - ERROR accessing Fast Log information", anagrafica.IDTLT);
        }

        /// <summary>
        /// _Verifica, ed eventuale inizializzazione, dei log veloci su ciascun canale
        /// </summary>
        /// <returns>True se almeno un canale è pronto</returns>
        protected virtual bool CheckFastLog()
        {
            bool bEsito1 = true,
                 bEsito2 = true;
            InfoLog = new ScanLogInfo[2];
            if (_Protocol.IsECU1Available)
            {
                bEsito1 = CheckFastLog(FIOModule.ECU1);
                InfoLog[0] = PrepareScanLogFor(GetLastTimestampReadFromLog(true)); //CODEVE4
            }

            if (_Protocol.IsECU2Available)
            {
                bEsito2 = CheckFastLog(FIOModule.ECU2);
                InfoLog[1] = PrepareScanLogFor(GetLastTimestampReadFromLog(false)); //CODEVE5
            }
            EcuDatabases.FastLogEnabled = bEsito1 && bEsito2;
            EcuDatabases.SacTimeToCheckForLogOfLine1 = (bEsito1) ? DateTime.MinValue : DateTime.MaxValue;
            EcuDatabases.SacTimeToCheckForLogOfLine2 = (bEsito2) ? DateTime.MinValue : DateTime.MaxValue;
            return bEsito1 && bEsito2;
        }

        protected ScanLogInfo PrepareScanLogFor(DateTime Timestamp)
        {
            ScanLogInfo InfoLog = new ScanLogInfo();
            InfoLog.LastKnown = Timestamp;
            InfoLog.LastRead = InfoLog.FirstRead = DateTime.MaxValue;
            InfoLog.NextCursor = 0;
            return InfoLog;
        }


        protected ScanLogInfo PrepareScanLogFor(string CODEVE)
        {
            DateTime tmp;
            try
            {
                tmp = SACUtils.DecodeFullDateTime(CODEVE);   //TODO Sostituire i CODEVE con le stringhe corrispondenti
            }
            catch (Exception ex)
            {
                tmp = anagrafica.DTI;
                LoggerManager.Info("ID {0} - bad format of CODEVE: {1} [{2}]", anagrafica.IDTLT, CODEVE, ex.Message);
            }
            return PrepareScanLogFor(tmp);
        }

        /// <summary>
        /// Verifica, per ogni canale, che il primo log sia impostato al tempo desiderato. Nel caso il tempo sia diverso provvede ad una inizializzazione forzata.
        /// </summary>
        /// <param name="module">Modulo da interrogare</param>
        /// <returns>True se il log è predisposto</returns>
        protected bool CheckFastLog(FIOModule module)
        {
            try
            {
                //byte [] buffer = ReadObject(_Protocol.Interpreter.Logical(module, 1, FIOObjectId.SampleTime));
                FIOChannel channel = (module == FIOModule.ECU1 || module == FIOModule.FIO2) ? FIOChannel.Line1 : FIOChannel.Line2;
                byte[] buffer = ReadObject(new FioMnemonicObject(FIOObjectId.SampleTime, channel, 1), true);
                ushort usSampleInterval;
                if (SACObjects.Communications.DataManagers.FIO_ECUDataManager.EstraiValore(buffer, 0, out usSampleInterval) == 0)
                    return false;
                if (usSampleInterval != LOG_SAMPLING.TotalSeconds)
                {
                    LoggerManager.Warn("ID {0} - Wrong sample rate set for FAS log ({1})", anagrafica.IDTLT, usSampleInterval);
                    return SetUpFastLog(module);
                }
                //Se il sample rate è corretto ipotizzo siano corretti anche i parametri da loggare
                //TODO Verificare che il LOG sia attivato (in RUN)?
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Warn("ID {0} - ERROR checking/setting Fast Log on {1}: {2}", anagrafica.IDTLT, module, ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Inizializzazione del modulo al log veloce
        /// </summary>
        /// <param name="module">Modulo da inizializzare</param>
        /// <returns>True ad inizializzazione avvenuta correttamente</returns>
        private bool SetUpFastLog(FIOModule module)
        {
            return SetInitParameters(module, ParamArrayLogECUx);
        }

        /// <summary>
        /// Stringa di comandi RAW da inviare per l'inizializzazione del log veloce
        /// </summary>
        readonly private static string[] ParamArrayLogECUx = new string[] {
            //LOG1 FAST
            "1.3.205;0004",                                                   //es. sul 1° slave di tipo 3, a partire dall'indirizzo 205, scrivere l'octet string: 00 04 STOP LOGGING
            "1.3.205;0005",                                                                     //ERASE LOGS
            "1.3.214;" +  ((ushort)LOG_SAMPLING.TotalSeconds).ToString("X4") + "000100010B40",  //Campionamento ogni  XXXX sec memoria ciclica, valori medi, 2880 record <-> 1 giorno
            "1.3.218;000100020003000B00000000000000000000000000000000000000000000",             //Pu, Pd, %orT, Qb, Diag
            "1.3.205;0003"                                                                      //START LOGGING
            };
        #endregion

        #region Estrazione Data LOGs

        protected bool RealTimeECUFastLog(IStrategyResult sr, DateTime adesso)
        {
            bool bSomethingNew = false;

            //Da ricomporre con un metodo ed un parametro per indicare la linea su cui agiresdoppiare con due metodi e SacTimeToCheckForLog[]

            //Linea 1
            if (_Protocol.IsECU1Available)
            {
                if (adesso > EcuDatabases.SacTimeToCheckForLogOfLine1)
                {
                    //if ((_Protocol.IsECU1Available) && (InfoLog[0].AskForLogs))
                    bSomethingNew |= ExtractFastLog(FIOChannel.Line1, sr, InfoLog[0]);
                    //La prossima estrazione avverrà tra X" se sono allineato, altrimenti al prossimo ciclo
                    //InfoLog[0].LastKnown è in RemoteTime
                    //if ((InfoLog[0].LastKnown - _DataManager.BaseTime.ConvertLocalToRemoteTime(adesso)) < LOG_SAMPLING)      //Eseguo il test sul solo LOG della line principale nella speranza che siano sempre allineati
                    if (InfoLog[0].Synchronized)
                    {
                        EcuDatabases.SacTimeToCheckForLogOfLine1 = adesso + new TimeSpan(LOG_SAMPLING.Ticks * 5);
                        LoggerManager.Debug("ID {0} - Next log read for main line will be at {1}", sr.IDTLT, EcuDatabases.SacTimeToCheckForLogOfLine1);
                    }
                    else
                    {
                        LoggerManager.Debug("ID {0} - Next log read for main line on next cycle", sr.IDTLT);
                    }
                }
                else
                    LoggerManager.Debug("ID {0} - Next log read for main in {1} seconds", sr.IDTLT, (EcuDatabases.SacTimeToCheckForLogOfLine1 - adesso).TotalSeconds);
            }

            //Linea 2
            if (_Protocol.IsECU2Available)
            {
                if (adesso > EcuDatabases.SacTimeToCheckForLogOfLine2)
                {
                    bSomethingNew |= ExtractFastLog(FIOChannel.Line2, sr, InfoLog[1]);
                    //La prossima estrazione avverrà tra X" se sono allineato, altrimenti al prossimo ciclo
                    //if ((InfoLog[1].LastKnown - _DataManager.BaseTime.ConvertLocalToRemoteTime(adesso)) < LOG_SAMPLING)
                    if (InfoLog[1].Synchronized)
                    {
                        EcuDatabases.SacTimeToCheckForLogOfLine2 = adesso + new TimeSpan(LOG_SAMPLING.Ticks * 5);
                        LoggerManager.Debug("ID {0} - Next log read of secondary line will be at {1}", sr.IDTLT, EcuDatabases.SacTimeToCheckForLogOfLine2);
                    }
                    else
                    {
                        LoggerManager.Debug("ID {0} - Next log read of secondary line on next cycle", sr.IDTLT);
                    }
                }
                else
                    LoggerManager.Debug("ID {0} - Next log read of secondary line in {1} seconds", sr.IDTLT, (EcuDatabases.SacTimeToCheckForLogOfLine2 - adesso).TotalSeconds);
            }
            return bSomethingNew;
        }

        protected virtual BufferCacheDbHelper BuildDBHelper()
        {
            return new BufferCacheDbHelper(anagrafica.IDTLT, _Protocol, FioLogParameters.vartabTemplateFIO1);
        }

        /// <summary>
        /// Estrazione dei log da uno specifico modulo
        /// </summary>
        /// <param name="module">Modulo da interrogare</param>
        /// <param name="sr">Struttura dati di supporto</param>
        /// <param name="Info">Dati specifici del log</param>
        /// <returns>True se almeno un record del log è stato estratto</returns>
        private bool ExtractFastLog(FIOChannel module, IStrategyResult sr, ScanLogInfo Info)
        {

            //SEMPLIFICARE RICORRENDO AD UN BufferCacheDbHelper AVANZATO §§§
            Info.Synchronized = false;

            if (module == FIOChannel.Line2)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - ONLY ONE LINE IS AVAILABLE FOR FIO1");
                return false;
            }

            byte Canale = (byte)(module - 1);
            //IPOTESI di lavoro
            //In questo metodo, per motivi di velocità, ipotizzo che il LOG da leggere sia il n.1
            const uint LOG_SLAVE_POSITION = 1;

            DateTime dtWindowTimeStamp;
            byte[] Finestra;
            FioLogParameters.VartabElement[] currentLogElements = getLogElements();
            BufferCacheDbHelper supportReader = BuildDBHelper(); // new BufferCacheDbHelper(anagrafica.IDTLT, _Protocol);
            supportReader.SetupHelper(module, LOG_SLAVE_POSITION, currentLogElements);

            uint uiValidRecords = supportReader.LoadLogWindowInfo(Info.NextCursor, out dtWindowTimeStamp, out Finestra);
            if (uiValidRecords <= 0)
            {
                if (Info.LastRead == DateTime.MaxValue)
                {
                    LoggerManager.Warn("ID {0} - No data available on LOG. Check if log is running", anagrafica.IDTLT);
                    //Info.LastKnown = DateTime.Now; //Verificare non crei problemi altrove!!!
                    Info.LastKnown = _DataManager.BaseTime.ConvertLocalToRemoteTime(DateTime.Now);
                    Info.FirstRead = Info.LastRead = DateTime.MaxValue;
                    Info.NextCursor = 0;
                }
                else
                {
                    //Raggiunta la fine della memoria: inserimento letture nulle e segnalazione di fine ciclo
                    for (DateTime ciclo = Info.LastRead; ciclo > Info.LastKnown; ciclo -= LOG_SAMPLING)
                    {
                        foreach (FioLogParameters.VartabElement item in currentLogElements)
                        {
                            sr.Readings.Add(new MeterReading() { Check = ValidityCheck.Null, Timestamp = ciclo, Value = null, PhysicalQuantity = item.otGrandezza });
                        }
                    }
                    LoggerManager.Debug("ID {0} - Lost records from {1} to {2} on module {3}. Log is now in sync at {4}", anagrafica.IDTLT, module, Info.LastRead, Info.LastKnown, Info.FirstRead);
                    Info.LastKnown = Info.FirstRead;
                    Info.FirstRead = Info.LastRead = DateTime.MaxValue;
                    SetLastTimestampReadFromLog(Info.LastKnown, module != FIOChannel.Line2);
                    Info.NextCursor = 0;
                }
                return true;
            }

            //dtWindowTimeStamp = dtWindowTimeStamp; //convertire l'ora dispositivo in ora del luogo dove si trova il dispositivo (ora remota)
            dtWindowTimeStamp = _DataManager.BaseTime.ConvertUTCToRemoteTime(dtWindowTimeStamp - _DataManager.BaseTime.Device.BaseUtcOffset); // _DataManager.BaseTime.ConvertDeviceToRemoteTime(dtWindowTimeStamp);
            LoggerManager.Debug("ID {0} - Base window timestamp in Remote Time is {1}", anagrafica.IDTLT, dtWindowTimeStamp);

            //if (dtWindowTimeStamp > Info.FirstRead)
            //    Info.FirstRead = dtWindowTimeStamp;

            //Recupero records utili
            DateTime dtMostRecentRecordInWindow = dtWindowTimeStamp;
            bool bLogNewsPresent = false;
            for (int i = 0; i < uiValidRecords; i++)
            {
                if (dtWindowTimeStamp < Info.LastRead)      //questo controllo serve nel caso il LOG abbia subito uno shift durante i cicli di lettura
                {                                           //Procedo con l'estrazione nel caso che il timestamp sia nuovo
                    bLogNewsPresent = true;
                    if (Info.LastRead == DateTime.MaxValue)
                        Info.FirstRead = dtWindowTimeStamp;
                    Info.LastRead = dtWindowTimeStamp;
                    int iOffset = (int)(supportReader.DATETIME_WINDOW_HEADER_REGISTERS + i * supportReader.RecordLength + supportReader.DATETIME_RECORD_HEADER_REGISTERS) * 2;

                    int n = _DataManager.EstraiMisure(Finestra, iOffset, Canale, currentLogElements, dtWindowTimeStamp);
                    LoggerManager.Debug("ID {0} - Extracted {1} measures from record of {2}", anagrafica.IDTLT, n, dtWindowTimeStamp);
                    if (n > 0)
                    {
                        _DataManager.EstraiLettureDalleMisure(sr);
                    }
                }
                else
                {
                    LoggerManager.Debug("ID {0} - Skipped already known record of {1}", anagrafica.IDTLT, dtWindowTimeStamp);
                }
                dtWindowTimeStamp = GetTimestampOfRecord(dtMostRecentRecordInWindow, i + 1, supportReader, Finestra); //Orrore!
                //Questa condizione di uscita dovrebbe valere solo per il Fio2. Nel Fio1 non è possibile che 
                //dtWindowTimeStamp == DateTime.MaxValue ma per il Fio1 si esce perchè il ciclo termina.
                if ((dtWindowTimeStamp == DateTime.MaxValue) && (i < uiValidRecords - 1))
                {
                    Info.LastKnown = Info.FirstRead;
                    Info.FirstRead = Info.LastRead = DateTime.MaxValue;
                    Info.NextCursor = 0;
                    return bLogNewsPresent;
                }

                if (dtWindowTimeStamp <= Info.LastKnown)
                {
                    LoggerManager.Debug("ID {0} - Log on Module {1} is in sync at {2}", anagrafica.IDTLT, module, Info.FirstRead);
                    //Info.Synchronized = true;
                    Info.LastKnown = Info.FirstRead; //Interrompo quando sono arrivato a leggere l'ultimo mancante
                    Info.FirstRead = Info.LastRead = DateTime.MaxValue;
                    if (Info.NextCursor == 0)
                        Info.Synchronized = true;
                    else
                        Info.NextCursor = 0;
                    //Scrivere su anagrafica o segnalare all'MDM che abbiamo riportato la lettura a
                    return bLogNewsPresent;
                }
            }

            //Predisposizione cursore per prossima lettura
            Info.NextCursor += supportReader.RecordsWindowCapacity;
            LoggerManager.Debug("ID {0} - Cursor set on record {1} for next read on module {2}", anagrafica.IDTLT, Info.NextCursor, module);
            return bLogNewsPresent;
        }

        protected virtual DateTime GetTimestampOfRecord(DateTime MostRecentRecordInWindow, int RecordIndex, BufferCacheDbHelper support, byte[] Window)
        {
            return new DateTime(MostRecentRecordInWindow.Ticks - RecordIndex * LOG_SAMPLING.Ticks);
        }

        protected EcuLog EcuDatabases = new EcuLog();
        protected ScanLogInfo[] InfoLog;

        DateTime TimeToAdjustClock = DateTime.MinValue;
        protected class EcuLog
        {
            public bool FastLogEnabled;
            //public ScanLogInfo InfoLog;
            public DateTime SacTimeToCheckForLogOfLine1;
            public DateTime SacTimeToCheckForLogOfLine2;
            public DateTime TimeToCheckForEvent;
            //public DateTime TimeToCheckForAlarm;
            public DateTime TimeToCheckForSlowSamples;
        }

        protected class ScanLogInfo
        {
            public DateTime LastKnown;
            public DateTime LastRead;
            public DateTime FirstRead;
            //public TimeSpan SampleRate;
            public ushort NextCursor;
            public bool Synchronized = false;
            //private int cycleCounter = 0;
            //public bool AskForLogs
            //{
            //    get
            //    {
            //        if (Synchronized)
            //        {
            //            cycleCounter++;
            //            //Per adesso metto 14 cicli. Da cambiare e metterlo in base al periodo del ciclo.
            //            if (cycleCounter < 14)
            //            {
            //                return false;
            //            }
            //            cycleCounter = 0;
            //        }
            //        return true;
            //    }
            //}
        }

        //const uint DATETIME_WINDOW_HEADER_REGISTERS = 1 + 6;
        //const uint REGISTRI_TOTALI_FINESTRA = 119;
        //const uint REGISTRI_DATI_FINESTRA = REGISTRI_TOTALI_FINESTRA - DATETIME_WINDOW_HEADER_REGISTERS;

        //Al contrario del caso standard, in cui vado a leggere la composizione del LOG, qui sono io ad imporre la composizione!
        static readonly FioLogParameters.VartabElement[] LogElements = new FioLogParameters.VartabElement[] {
                new FioLogParameters.VartabElement() { otGrandezza = OutType.P, tSourceType = FioLogParameters.FIOECUvartabType.varTab_UINT },
                new FioLogParameters.VartabElement() { otGrandezza = OutType.Pu, tSourceType = FioLogParameters.FIOECUvartabType.varTab_UINT },
                new FioLogParameters.VartabElement() { otGrandezza = OutType.Apertura, tSourceType = FioLogParameters.FIOECUvartabType.varTab_UINT },
                new FioLogParameters.VartabElement() { otGrandezza = OutType.Qb, tSourceType = FioLogParameters.FIOECUvartabType.varTab_FLOAT },
                new FioLogParameters.VartabElement() { otGrandezza = OutType.Diagnostica, tSourceType = FioLogParameters.FIOECUvartabType.varTab_UINT }
            };

        protected virtual FioLogParameters.VartabElement[] getLogElements()
        {
            return LogElements;
        }
        //readonly static UInt16 RECORDREGISTERSLENGTH = (UInt16)_RecordRegistersLength();
        ////readonly static uint RECORDSWINDOWCAPACITY = REGISTRI_DATI_FINESTRA / RECORDREGISTERSLENGTH;

        //static uint _RecordRegistersLength()
        //{
        //    uint i = 0;
        //    foreach (FioLogParameters.VartabElement item in LogElements)
        //    {
        //        i += item.usRegistersSize;
        //    }
        //    return i;
        //}

        #endregion

        //------------------------------------------------------------------------------------------------

    }
}
