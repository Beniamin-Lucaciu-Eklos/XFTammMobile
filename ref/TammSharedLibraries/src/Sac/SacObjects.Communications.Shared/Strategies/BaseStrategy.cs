using Newtonsoft.Json;
using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.Strategies
{
    public abstract class BaseStrategy : IBaseStrategy
    {
        public MeterCommunicationResult ExecuteResult => executeResult;

        public MeterCommunicationResult executeResult = MeterCommunicationResult.OK_OK; //Sarebbe meglio protected ma per ora la Optical Strategy la richiede public
        protected int MAX_DAYS_STORED = TraceMeasures.MaxDaysStored;
        protected int MAX_MONTHS_STORED = TraceMeasures.MaxMonthsStored;
        protected int MAX_DAYS_TRACE_STORED = TraceMeasures.MaxDaysTraceStored;
        protected bool LOAD_TODAY_UNCOMPLETE_TRACES = false;

        //protected TraceMeasureUpdater traceMeasureUpdater;

        public TimeSetConstraint TimeLimitToSkipSetClock;
        protected bool UseRedisForDtmCache;
        protected ISacRedis redis = null;

        public enum CommandQueue
        {
            Inbox,
            Running
        }
        protected CommandQueue? cmdQueue = null;
        protected Guid? PerformingCommand = null;

        /// <summary>
        /// Ritorna il mapper degli eventi del dispositivo corrente, in base al tipo di costruttore e alla versione del firmware
        /// </summary>
        protected DeviceEventsInfoMapper EventInfoMapper { get { return DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString(), DeviceFirmwareVersion); } }


        public BaseStrategy(StrategyRegistryEnhanced anagrafica)
        {
            this.anagrafica = anagrafica;
            //Se manca il protocol carico quelli di default
            TimeLimitToSkipSetClock = TimeLimitsCache.DefaultTimeCostraint(ConnectionType.Default);
        }

        public BaseStrategy(IBaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandscontainer)
        {
            this.anagrafica = anagrafica;
            //this.commands = commandscontainer.News;
            this.baseProtocol = protocol;
            this.availableCommands = commandscontainer;
            if (commandscontainer != null)
            {
                commands = new List<StrategyCommand>(availableCommands.News);   //TODO: da rimuovere quando tutti i metodi useranno availableCommands
                commands.AddRange(availableCommands.Runnings);                  //TODO: da rimuovere quando tutti i metodi useranno availableCommands
            }

            //I limiti per il set del clock sono scelti in base al tipo di comunicazione, al servizio e alla presenza del 
            //modulo per la lettura dei parametri da app.config
            ConnectionType ConnectionType = GetConnectionType(protocol, anagrafica.MCI);
            ServiceType Service = GetService(anagrafica.COST);

            TimeLimitToSkipSetClock = TimeLimitsCache.GetTimeConstraint(anagrafica.DISCO, ConnectionType, Service);
            UseRedisForDtmCache = SacApplication.Current.Options.UseRedisForDtmCache;
        }

        /// <summary>
        /// Individua, se possibile, il servizio del meter (Gas, Elettrico ecc). Altrimenti torna ServiceType.All
        /// </summary>
        /// <param name="Service"></param>
        /// <param name="ConnectionType"></param>
        public ServiceType GetService(Costruttore Cost)
        {
            try
            {
                return PersistentStoreGlobals.GetServiceForCostruttore(Cost).Value;
            }
            catch
            {
                return ServiceType.All; //Dovrebbe bastare per impedire problemi nel caso di TerranovaProtocol
            }
        }
        /// <summary>
        /// Individua, se possibile, il tipo di connessione (GPRS, NB-IoT, RF). Altrimenti ritorna Default
        /// </summary>
        /// <param name="protocol"></param>
        /// <param name="Mci"></param>
        /// <returns></returns>
        public ConnectionType GetConnectionType(IBaseProtocol protocol, InboundCommunicationMode Mci)
        {
            if (protocol != null)
                return baseProtocol.ConnectionType;
            else
            {
                //Provo a ricavarlo dall'anagrafica (MCI)
                //Non posso usare sempre l'MCI perchè sia GPRS che NBIOT sono PuntoPunto
                if (Mci == InboundCommunicationMode.MultiPunto)
                    return ConnectionType.RF;
                else
                    return ConnectionType.Default;
            }
        }

        public void SetCommandsToExecute(CommandsContainer commandsContainer)
        {
            this.availableCommands = commandsContainer;
            if (commandsContainer != null)
            {
                commands = new List<StrategyCommand>(availableCommands.News);   //TODO: da rimuovere quando tutti i metodi useranno availableCommands
                commands.AddRange(availableCommands.Runnings);                  //TODO: da rimuovere quando tutti i metodi useranno availableCommands
            }
        }

        public List<MeterCommandResult> CommandExecutionStatusDone => availableCommands.DoneOk;
        public List<MeterCommandResult> CommandExecutionStatusFailed => availableCommands.DoneFail;
        public List<StrategyCommand> CommandExecutionStatusUndone => availableCommands.News;
        public List<StrategyCommand> CommandExecutionStatusRunning => availableCommands.Runnings;

        //Durante una fase iniziale rimane il campo commands che però dovrebbe essere rimosso in favore della struttura contenute nel CommandsContainer
        //TODO: da rimuovere quando tutti i metodi useranno availableCommands. Attualmente è usato dalle seguenti strategie: 
        //FIO-ECU_Socket_Rx_Strategy, GasNaturalStrategy ....
        protected List<StrategyCommand> commands;

        public DeviceFirmwareVersion DeviceFirmwareVersion;

        protected CommandsContainer availableCommands;
        protected StrategyRegistryEnhanced anagrafica;

        protected IBaseProtocol baseProtocol;

        public IBaseProtocol Protocol => baseProtocol;

        //protected bool isNotConfigured; Esclusivo di CTR, spostata in CTRbase
        //protected ushort sacIndirizzo;

        protected BaseDataManager BaseDataMan { get; set; }

        public IBaseDataManager DataManager => BaseDataMan;

        public abstract IStrategyResult Execute(CommunicationMode communicationMode);
        public abstract void Terminate();
        public virtual void End() { }
        public virtual void OffLineExecute(IStrategyResult sr) //Inserita per non dover chiamare le funzioni di Post Process del Datamanger
        {
            if (BaseDataMan != null)
                //Preferisco passare l'intera struttura DTM per consentire alla strategia/datamanager di modificare quello che ritiene necessario
                BaseDataMan.ProcessDati(sr, anagrafica.Parameters);
            else
                LoggerManager.Info("ID {0} - Device with no DataManager!!!", anagrafica.Registry.IDTLT);
            if (sr.MeterInfo != null && !string.IsNullOrEmpty(sr.MeterInfo.VF))
                anagrafica.Parameters.parameters.VF = sr.MeterInfo.VF;
        }

        public virtual void ApplyModule(IStrategyResult sr)
        {
            NetworkMonitoringHandle(sr);
            return;
        }

        /// <summary>
        /// Popola il NetworkMonitoring con i valori letti se presenti, se è un meter gas e se il modulo è attivo
        /// </summary>
        /// <param name="sr"></param>
        public void NetworkMonitoringHandle(IStrategyResult sr)
        {
            //Se il modulo R-XDMNP per l'acquisizione del Network Monitoring è attivo aggiungo le informazioni
            //alla StrategyResult altrimenti rimangono in internalinfo e non vengono ne inviate all'MDM ne scritte sul DB del SAC

            if (sr.InternalInfo.NetMonitoring == null)
                return;

            if ((ModulesCache.IsAuthorized(anagrafica.DISCO, ModulesCache.MODULOINFORMAZIONIRETE)))
            {
                sr.CurrentDeviceConfiguration.NetworkMonitoring = JsonConvert.SerializeObject(sr.InternalInfo.NetMonitoring);
            }
        }

        /// <summary>
        /// Popola la StrategyResult con le informazioni che la strategia ha acquisito e desidera mantenere per le successive operazioni
        /// </summary>
        /// <param name="sr"></param>
        public virtual void UpdateTraceMeasureDTM(IStrategyResult sr)
        {
            sr.TM = BuildUpdatedTm();
            //Simone§ sarebbe opportuno salvare qui i CODEVE
        }

        public TMR BuildUpdatedTm()
        {
            return TraceMeasureUpdater.UpdateTraceMeasureDTM(anagrafica, GrandezzaPerTraceMeasure);
        }

        public void RemoveTodayTmFor(OutType ot, DateTime communicationStartTime)
        {
            if (anagrafica.Parameters.MeasuresRange.ContainsKey(OutType.Qb_h))
            {
                DateTime CurrentConventionalGasDay = (communicationStartTime - TimeSpan.FromHours(anagrafica.OFGC)).Date;
                anagrafica.Parameters.MeasuresRange[OutType.Qb_h].RemoveSingleDay(CurrentConventionalGasDay);
            }
        }

        public virtual int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Tot_Vb_g:
                case OutType.Tot_Vm_g:
                case OutType.EP_15:
                    return 0;
                case OutType.Tot_Vme_g:
                case OutType.P_h:
                    return 1;
                case OutType.DFA:
                case OutType.T_h:
                    return 2;
                case OutType.Qm_1h:
                    return 3;
                case OutType.Qb_h:  //Spostata sul 4 perchè alcuni meter (Es. FIORENTINI_RSE_NBIOT) potrebbero avere la curva oraria
                    return 4;
                //Da controllare
                //Qbc_max_g (ELSTER_THEMISPLUS)
                //Tot_Vb_h, Tot_Vm_h (ELSTER_EK280)
                default:
                    return -1;  //Si potrebbe passare di qui nel caso il dizionario delle TraceMeassures non fosse stato popolato dalla Strategia (ad es. la vecchia quesry che tirava su tutte le letture)
            }
        }

        public DaysInterval GetMensile(DateTime timestamp)
        {
            DateTime primoDelMese = new DateTime(timestamp.Year, timestamp.Month, 1);
            ushort usGiorniDelMese = (ushort)DateTime.DaysInMonth(timestamp.Year, timestamp.Month);
            return new DaysInterval(primoDelMese, usGiorniDelMese);
        }

        public string IDTLT
        {
            get
            {
                return anagrafica?.Registry.IDTLT ?? "UNKNOWN";
            }
        }

        //------------------------------------------------------------------------------------------------

        //Forse sarebbe meglio predisporre delle variabli password / username / profile anzichè passarli come parametri a tutte le funzioni

        /// <summary>
        /// Pubblicazione delle funzioni all'esterno della strategy
        /// </summary>
        /// <param name="rt">Richiesta da eseguire</param>
        /// <param name="sr">Struttura per i risultati (per le Get) o i parametri (per le Set)</param>
        /// <param name="passw"></param>
        /// <returns>Esito esecuzione</returns>
        public virtual bool ExecuteRequest(Request rt, IStrategyResult sr, byte[] passw)
        {
            throw new NotImplementedException("Metodo 'ExecuteRequest' non implementato per questo dispositivo");
        }

        /// <summary>
        /// Pubblicazione delle funzioni all'esterno della strategy
        /// </summary>
        /// <param name="rt">Richiesta da eseguire</param>
        /// <param name="sr">Struttura per i risultati (per le Get) o i parametri (per le Set)</param>
        /// <param name="passw"></param>
        /// <returns>Esito esecuzione</returns>
        public virtual bool ExecuteRequest(Request rt, IStrategyResult sr, byte[] passw, byte byChannel)
        {
            throw new NotImplementedException("Metodo 'ExecuteRequest' non implementato per questo dispositivo");
        }

        public enum Request
        {
            GetClock,
            SetClock,
            GetIndirizzo,
            SetIndirizzo,
            GetMeterInfo,
            GetStato,
            SetStato,
            SetNuovoIdentificativo,
            GetInternalSoftwareInfo,
            GetGestioneAutomaticaOraLegale,
            SetGestioneAutomaticaOraLegale,
            GetChangeBatteriesInfo,
            SetChangeBatteriesInfo,
            ResetCodaEventi,
            GetEvents,
            //GetCurves,
            //GetTotals,
            SetWuW,
            GetDataByCategoryAndSla,

            GetALL_PA,
            GetAn_CORR,
            GetBatterieAutonomiaResidua,
            GetCCID,
            GetDiagnostica,
            GetDiagnosticaPrivata,
            GetDisco,
            GetGiornoGas,
            GetGprsDce,
            GetInboundDataCP,
            GetNEM,
            GetPIN,
            GetRifTelServer,
            GetSacReference,
            GetSerialNumber,
            GetShiftClock,
            GetStatoValvola,
            GetTOT_VB,
            GetTOT_VBE,
            GetTOT_VM,
            GetTOT_VME,
            GetVFA,
            GetVFM,
            GetWakeUP,

            GetTraceC_Qb_h,
            GetTraceC_Qm_h,
            GetTraceC_P_h,
            GetTraceC_T_h
        }

        #region Configuration ===================================================================================================

        protected bool IsInitRequired
        {
            get
            {
                //Lucio: Verificare se il controllo sul PUPP è necessario o no (sicuro non è necessario, però per ora lo lasciamo)
                return (anagrafica.Parameters.parameters.DTUPP == DateTime.MinValue && anagrafica.PUPP != 0);
            }
        }

        [Flags]
        public enum PeriodicUpdate
        {
            None = 0,
            Parameters = 1,     //Lenti  PUPP (~30gg) Configuration Parameter
            Informations = 2,   //Veloci PUPD (~10gg) Dati Meter
        }

        protected PeriodicUpdate GetAskDataPeriods()
        {
            PeriodicUpdate result = PeriodicUpdate.None;
            //A regime: chiedo gli oggetti del primo gruppo (informazioni 'veloci' in base alla DTUPD e gli oggetti del secondo (parametri 'lenti') in base alla DTUPP
            if (anagrafica.PUPD != 0 && DateTime.Today.Subtract(anagrafica.Parameters.parameters.DTUPD).TotalDays >= anagrafica.PUPD)
            {
                result = PeriodicUpdate.Informations;
            }
            if (anagrafica.PUPP != 0 && DateTime.Today.Subtract(anagrafica.Parameters.parameters.DTUPP).TotalDays >= anagrafica.PUPP)
            {
                result |= PeriodicUpdate.Parameters;
            }
            return result;
        }

        //Codice spostato qui dal DLMS per essere usato nel FIO
        //È presente una versione simile (ma con diversi parametri) per il CTR
        protected PeriodicUpdate AskForPeriodicData(IStrategyResult sr, ref bool bResultFilled)
        {
            sr.Bookmark = BookMarks.Periodics;
            PeriodicUpdate periods = GetAskDataPeriods();
            LoggerManager.Debug($"ID {anagrafica.Registry.IDTLT} - Periodic data to read: {periods}");
            if (periods.HasFlag(PeriodicUpdate.Informations)) //PUPD   instantDataUpdated
            {
                AskForMeterInformation(sr, ref bResultFilled);
                sr.ComunicInfo.informations = anagrafica.Parameters.parameters.DTUPD == DateTime.MinValue ? ComInfo.PeriodicDataRead.First : ComInfo.PeriodicDataRead.Done;
                anagrafica.Parameters.parameters.DTUPD = sr.ComunicInfo.LastInstantPeriodicRequest(false, anagrafica.PUPP).Value.Date;
            }
            if (periods.HasFlag(PeriodicUpdate.Parameters)) //PUPP
            {
                AskForMeterConfigurationParameters(sr, ref bResultFilled);
                sr.ComunicInfo.parameters = anagrafica.Parameters.parameters.DTUPP == DateTime.MinValue ? ComInfo.PeriodicDataRead.First : ComInfo.PeriodicDataRead.Done;
                anagrafica.Parameters.parameters.DTUPP = sr.ComunicInfo.LastParameterPeriodicRequest(false, anagrafica.PUPD).Value.Date;
            }
            return periods;
        }

        protected virtual void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Info("ID {0} - Method 'AskForMeterInformation' not defined for this strategy ({1})", sr.IDTLT, LogHelper.GetStringAfterLastChar(this.GetType().ToString(), '.'));
        }

        protected virtual void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Info("ID {0} - Method 'AskForMeterConfigurationParameters' not defined for this strategy ({1})", sr.IDTLT, LogHelper.GetStringAfterLastChar(this.GetType().ToString(), '.'));
        }

        #endregion

        /// <summary>
        /// Determina se e come impostare il clock. Applicata per tutti i meter elettrici
        /// </summary>
        /// <param name="LockDST">Indica se si vuole impedire il set del clock nei giorni di cambio ora legale e solare</param>
        /// <returns></returns>
        protected ClockHandler.AdjustPolicy FindPolicy(bool LockDST)
        {
            if (IsSetClockEnabled())
            {
                if (availableCommands.News.Select(t => t.Key).Contains("SET_CLOCK"))
                {
                    LoggerManager.Info("ID {0} - Set clock will be perfomed by command", anagrafica.Registry.IDTLT);
                    return ClockHandler.AdjustPolicy.Postponed;
                }
                else
                {
                    if (LockDST)
                    {
                        DateTime TimeToSet = DateTime.Now;
                        if ((TimeToSet.Date == CalendarHelper.GetEndOfDaylightSaving(TimeToSet.Year).Date) || (TimeToSet.Date == CalendarHelper.GetStartOfDaylightSaving(TimeToSet.Year).Date))
                        {
                            LoggerManager.Info("ID {0} - Set clock is not allowed today because of the DST change", anagrafica.Registry.IDTLT);
                            return ClockHandler.AdjustPolicy.Never;
                        }
                    }
                    return ClockHandler.AdjustPolicy.IfNeeded;
                }
            }
            else
            {
                LoggerManager.Info("ID {0} - Set clock is not allowed because meter configuration", IDTLT);
                return ClockHandler.AdjustPolicy.Never;
            }
        }

        /// <summary>
        /// Se NCLK="X" il set del clock è inibito
        /// </summary>
        /// <returns></returns>
        public bool IsSetClockEnabled()
        {
            return (anagrafica.Registry.NCLK != "X");
        }

        public bool IsCommunicationBroken
        {
            get
            {
                return (executeResult == MeterCommunicationResult.KO_HostDisconnected ||
                        executeResult == MeterCommunicationResult.KO_NoAnswer ||
                        executeResult == MeterCommunicationResult.NOK_HostDisconnected ||
                        executeResult == MeterCommunicationResult.NOK_HostNotResponding);
            }
        }

        /// <summary>
        /// Aggiornamento della Trace Measures con le misure lette, se erano già note la misura è inutile e viene rimossa dalla lista
        /// </summary>
        /// <param name="ot"></param
        protected List<MeasureDescriptor> TraceMeasuresUpdate(OutType ot)
        {
            List<MeasureDescriptor> Result = new List<MeasureDescriptor>();

            if (BaseDataMan is MeasureStorageDataManager xx)
            {
                foreach (MeasureDescriptor item in xx.MeasuresAcquired(ot))
                {
                    if (anagrafica.Parameters.MeasureAcquiredWithPeriod(ot, item.Timestamp_R))
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - Acquired measure {ot} for {item.Timestamp_R}");
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - Already known {ot} measure for {item.Timestamp_R}");
                        xx.ClearMeasuresContainer(item);
                        Result.Add(item);
                    }
                }
            }

            return Result;
        }

        protected List<MeasureDescriptor> TraceMeasuresUpdate(OutType[] ot)
        {
            List<MeasureDescriptor> Result = new List<MeasureDescriptor>();
            if (BaseDataMan is MeasureStorageDataManager xx)
            {
                foreach (MeasureDescriptor item in xx.MeasuresAcquired(ot[0]))
                {
                    if (anagrafica.Parameters.MeasureAcquiredWithPeriod(ot[0], item.Timestamp_R))
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - Acquired measure {ot} for {item.Timestamp_R}");
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - Already known {ot} measure for {item.Timestamp_R}");
                        xx.ClearMeasuresContainer(item, ot.Skip(1));
                        Result.Add(item);
                    }
                }
            }
            return Result;
        }


        protected List<MeasureDescriptor> TraceMeasuresUpdateSubDay(OutType ot, TimeSpan period)
        {
            List<MeasureDescriptor> MeasuresDeleted = new List<MeasureDescriptor>();

            if (BaseDataMan is MeasureStorageDataManager)
            {
                MeasureStorageDataManager xx = BaseDataMan as MeasureStorageDataManager;
                foreach (var item in xx.MeasuresAcquired(ot).GroupBy(t => (xx.BaseTime.ConvertRemoteToConventionalTime(t.Timestamp_R) - period).Date))
                {
                    int x = item.Count();
                    if (anagrafica.Parameters.MeasureAcquired(ot, item.Key))
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - Acquired {x} measure {ot} for {item.Key}");
                    else
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - Skipping {x} already known {ot} measure for {item.Key}");
                        foreach (MeasureDescriptor md in item)
                        {
                            xx.ClearMeasuresContainer(md);

                        }
                        MeasuresDeleted.Add(new MeasureDescriptor() { Grandezza = ot, Timestamp_R = item.Key });

                    }
                }
            }
            return MeasuresDeleted;
        }

        public class MeasureGroup
        {
            public OutType MainMeasure { get; }
            public List<OutType> LinkedMeasure { get; }

            public MeasureGroup(OutType main, List<OutType> linked)
            {
                MainMeasure = main;
                LinkedMeasure = linked;
            }
            public MeasureGroup(params OutType[] outType)
            {
                MainMeasure = outType[0];
                LinkedMeasure = outType.ToList();
            }
        }

        /// <summary>
        /// Inserisce le misure nelle tracemeasure, se già presenti le rimuove dalla StrategyResult
        /// </summary>
        /// <param name="sr"></param>
        protected virtual void InsertTmOrRemoveMeasures(IStrategyResult sr)
        {
            //Versione base per dispositivi gas standard, implementare la specializzazione
            //se servisse controllare altre grandezze 
            InsertTmOrRemoveMeasures(sr, OutType.Tot_Vb_g);
            InsertTmOrRemoveMeasures(sr, OutType.Tot_Vme_g);

            //Per alcuni meter per i quali è presente la curva oraria delle portate va controllata anche la Qb_h
            if (sr.Trace?.Count > 0)
                InsertTmOrRemoveTrace(sr, OutType.Qb_h);
        }

        protected void InsertTmOrRemoveMeasures(IStrategyResult sr, OutType Grandezza)
        {
            List<MeasureDescriptor> MeasureDeleted = TraceMeasuresUpdate(Grandezza);
            if (MeasureDeleted.Count > 0)
            {
                foreach (MeasureDescriptor item in MeasureDeleted)
                    sr.Readings.RemoveAll(t => t.PhysicalQuantity == item.Grandezza && t.Timestamp == item.Timestamp_R);
            }
        }

        protected void InsertTmOrRemoveMeasures(IStrategyResult sr, MeasureGroup Grandezze)
        {
            //Controllo la grandezza principale, in MeasureDeleted ci sono tutte le misure (per quella grandezza) che erano già presenti
            List<MeasureDescriptor> MeasureDeleted = TraceMeasuresUpdate(Grandezze.MainMeasure);
            if (MeasureDeleted.Count > 0)
            {

                List<OutType> lpf = Grandezze.LinkedMeasure.Where(t => DeviceParameters.IsBillingMeasure(t)).ToList();

                // Devo togliere dalla strategyResult le misure collegate (attenzione che però rimangono nel MeasureContainer)
                foreach (MeasureDescriptor item in MeasureDeleted)
                {
                    sr.Readings.RemoveAll(t => Grandezze.LinkedMeasure.Contains(t.PhysicalQuantity) && t.Timestamp == item.Timestamp_R);
                    if (lpf.Count > 0)
                    {
                        //Si suppone che se ho già letto il totalizzatore giornaliero ho letto anche i valori pf di quel mese, potrebbe non essere vero per tutte le strategie                   
                        sr.Readings.RemoveAll(t => lpf.Contains(t.PhysicalQuantity) && t.Timestamp.Month == item.Timestamp_R.Month);
                    }
                }
            }
        }

        /// <summary>
        /// Inserisce la trace nella TraceMeasure oppure la cancella dalla StrategyResult se già presente
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="Grandezza"></param>
        protected virtual void InsertTmOrRemoveTrace(IStrategyResult sr, OutType Grandezza)
        {
            List<MeasureDescriptor> MeasureDeleted = TraceMeasuresUpdateSubDay(Grandezza, DataHelper.GetSamplePeriod(Grandezza));
            if (MeasureDeleted.Count > 0)
            {
                // In MeasureDeleted sono presenti solo e MeasureDescriptor con la data di riferimento della trace           
                sr.Trace.RemoveAll(t => t.PhysicalQuantity == Grandezza && MeasureDeleted.Exists(k => k.Timestamp_R == t.ReferenceDate));
            }
        }

        /// <summary>
        /// Inserisce la trace nella TraceMeasure oppure la cancella dalla StrategyResult se già presente
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="Grandezza"></param>
        protected void InsertTmOrRemoveTrace(IStrategyResult sr, MeasureGroup Grandezze)
        {
            //Ricavo la periodicità della trace dalla lettera finale dell'OutType (Riccardo to do)
            //Per ora suppongo sia _h

            List<MeasureDescriptor> MeasureDeleted = TraceMeasuresUpdateSubDay(Grandezze.MainMeasure, TimeSpan.FromHours(1));
            if (MeasureDeleted.Count > 0)
            {
                // In MeasureDeleted sono presenti solo e MeasureDescriptor con la data di riferimento della trace                          
                sr.Trace.RemoveAll(t => Grandezze.LinkedMeasure.Contains(t.PhysicalQuantity) && MeasureDeleted.Exists(k => k.Timestamp_R == t.ReferenceDate));
            }
        }

        protected void SetCommunicationResultForCallWithParameters(IStrategyResult sr)
        {
            //Sono qui per un test di chiamata con parametri, è solo un test di comunicazione e se ho fatto
            //l'identificazione possiamo uscire con OK_OK
            sr.Bookmark = BookMarks.Logout;
            sr.CommunicationResult = MeterCommunicationResult.OK_OK;
        }

        public void UpdateDtmOnRedis()
        {
            if (UseRedisForDtmCache)
            {
                if (redis == null)
                    redis = SacApplication.Current.GetRedis();
                redis.WriteParameters(anagrafica.IDTLT, anagrafica.Parameters.parameters);
            }
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public abstract class CommandsFromMDM<T> where T : BaseCommandFromMDM
    {
        public string ErrorMessage { get; protected set; }
        public List<T> Encode(StrategyCommand sc)
        {
            try
            {
                //sc.Key = MapCommand.RevertMapping(sc.Key);
                MdmCommand CommandCode = (MdmCommand)Enum.Parse(typeof(MdmCommand), sc.Key, true);
                return Encode(CommandCode, sc.Value);
            }
            catch (ArgumentException) //Sollevata da 'Enum.Parse' in caso di stringa non riconosciuta come comando
            {
                LoggerManager.Warn($"Command unknown: {sc.Command}:{sc.Key}({sc.Value})");
                return null;
                //return OldFormatCommand(sc);
            }
            catch (Exception ex)
            {
                //Log errore nel parsing
                ErrorMessage = $"Exception parsing command '{sc.Key}': {ex.Message}";
                return null;
            }
        }

        //************************************************************************

        protected virtual List<T> Encode(MdmCommand CommandCode, string value)
        {
            int iParameterRequired = -1;
            //int iBadParameter = 0; TODO (Simone) potrebbe essere utile per tenere traccia del parametro che è non valido
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.RAW:
                        iParameterRequired = 2;
                        if (sValues.Length == 2)
                        {
                            return Command_RAW(sValues[0], sValues[1]);
                        }
                        break;
                    case MdmCommand.RIFTEL10:
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            ushort porta;
                            ushort.TryParse(sValues[2], out porta); //Il terzo parametro potrebbe non essere esplicitamente valorizzato, in tal caso assumo 0
                            return Command_RifTel10(sValues[0], sValues[1], porta);
                        }
                        break;
                    case MdmCommand.WAKEUP1: //Versione ridotta della AUTOCONNECT, qui mancano i parametri della data ed è prevista una sola finestra
                        iParameterRequired = 8;
                        if (sValues.Length == 8)
                        {
                            CallingWindow cw = new CallingWindow();

                            cw.type = sValues[0][0];
                            cw.intervalInSeconds = int.Parse(sValues[1]);

                            cw.start_year = 0xFFFF;
                            cw.start_month = 0xFF;
                            cw.start_day = 0xFF;
                            cw.start_weekDay = 0xFF;

                            cw.start_hour = byte.Parse(sValues[2]);
                            cw.start_minute = byte.Parse(sValues[3]);
                            cw.start_second = byte.Parse(sValues[4]);
                            cw.end_hour = byte.Parse(sValues[5]);
                            cw.end_minute = byte.Parse(sValues[6]);
                            cw.end_second = byte.Parse(sValues[7]);
                            return Command_WakeUp1(cw);
                        }
                        break;
                    case MdmCommand.PDR:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            return Command_PDR(sValues[0]);
                        }
                        break;
                    case MdmCommand.OFG:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            byte OraFineGiornoGas = byte.Parse(sValues[0]);
                            if (OraFineGiornoGas >= 24)
                                throw new Exception("Not a valid hour");
                            return Command_OFG(OraFineGiornoGas);
                        }
                        break;
                    case MdmCommand.DSTHANDLING:
                        iParameterRequired = 5;
                        if (sValues.Length == 5)
                        {
                            int iEnable = int.Parse(sValues[0]);
                            byte byStartMonth = byte.Parse(sValues[1]);
                            byte byStartDay = byte.Parse(sValues[2]);
                            byte byEndMonth = byte.Parse(sValues[3]);
                            byte byEndDay = byte.Parse(sValues[4]);
                            //Occorre accettare come valido il valore di mese uguale a zero per significare la data CEE standard
                            if (byStartMonth > 12 ||
                                byEndMonth > 12 ||
                                (byStartMonth != 0 && byStartDay > DateTime.DaysInMonth(2001, byStartMonth)) ||
                                (byStartMonth != 0 && byEndDay > DateTime.DaysInMonth(2001, byEndMonth)))
                                throw new Exception("Not a valid date");
                            return Command_DSTHandling(iEnable != 0, byStartMonth, byStartDay, byEndMonth, byEndDay);
                        }
                        break;
                    case MdmCommand.NIGHT_CONSUMPTION:
                        iParameterRequired = 4;
                        if (sValues.Length == 4)
                        {
                            byte liters = byte.Parse(sValues[0]);
                            byte startHours = byte.Parse(sValues[1]);
                            byte stopHours = byte.Parse(sValues[2]);
                            byte remainingDay = byte.Parse(sValues[3]);
                            return Command_NightConsumption(liters, startHours, stopHours, remainingDay);
                        }
                        break;
                    case MdmCommand.FLOW_THRESHOLD_SETTINGS:
                        iParameterRequired = 2;
                        if (sValues.Length == 2)
                        {
                            byte leak = byte.Parse(sValues[0]);
                            byte inverseFlux = byte.Parse(sValues[1]);
                            return Command_FlowThresholdSettings(leak, inverseFlux);
                        }
                        break;
                    case MdmCommand.WATER_CONSUMPTION:
                        iParameterRequired = 2;  // Da chiedere se arrivano 1 o 2 parametri da MDM
                        if (sValues.Length == 2)
                        {
                            ushort maxLiterHourConsumtion = ushort.Parse(sValues[0]);
                            ushort maxDaysAtZeroConsumption = ushort.Parse(sValues[1]);
                            return Command_WaterConsumption(maxLiterHourConsumtion, maxDaysAtZeroConsumption);
                        }
                        break;
                    case MdmCommand.WATER_FREEZING_GUARD_TEMP:
                        iParameterRequired = 2;
                        if (sValues.Length == 2)
                        {
                            double airfreeguard = double.Parse(sValues[0]);  // short airfreeguard, short waterfreeguard
                            double waterfreeguard = double.Parse(sValues[1]);
                            return Command_WaterFreezingGuardTemp(airfreeguard, waterfreeguard);
                        }
                        break;
                    default:
                        ErrorMessage = string.Format("Command '{0}' is not used by this type of device", CommandCode);
                        return null;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = string.Format("Exception parsing command '{0}': {1}", CommandCode, ex.ToString());
                return null;
            }
            ErrorMessage = string.Format("Wrong number of parameters for '{0}' command: provided {1} instead of {2}", CommandCode, sValues.Length, iParameterRequired);
            return null;
        }

        protected virtual List<T> Command_RAW(string sAddress, string sPayload) // Rimosso il comento default(T) e ritornato una lista vuota perché crea code smell su SQ
        {
            ErrorMessage = "'RAWcommand' command not implemented";
            return new List<T>();
        }
        protected virtual List<T> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            ErrorMessage = "'RIFTEL10' command not implemented";   //TODO descrivere il tipo T in modo da dare evidenza alla mancanza
            return new List<T>();
        }
        protected virtual List<T> Command_WakeUp1(CallingWindow cw)
        {
            ErrorMessage = "'WakeUp1' command not implemented";   //TODO descrivere il tipo T in modo da dare evidenza alla mancanza
            return new List<T>();
        }
        protected virtual List<T> Command_PDR(string sPDRcode)
        {
            ErrorMessage = "'PDR' command not implemented";   //TODO descrivere il tipo T in modo da dare evidenza alla mancanza
            return new List<T>();
        }
        protected virtual List<T> Command_NightConsumption(byte liters, byte startHours, byte stopHours, byte remainingDay)
        {
            ErrorMessage = "'RAWcommand' command not implemented";
            return new List<T>();
        }
        protected virtual List<T> Command_FlowThresholdSettings(byte leak, byte inverseFlow)
        {
            ErrorMessage = "'RAWcommand' command not implemented";
            return new List<T>(); ;
        }
        protected virtual List<T> Command_OFG(byte OraFineGiornoGas)
        {
            ErrorMessage = "'OFG' command not implemented";   //TODO descrivere il tipo T in modo da dare evidenza alla mancanza
            return new List<T>(); ;
        }
        protected virtual List<T> Command_DSTHandling(bool bEnable, byte byStartMonth, byte byStartDay, byte byEndMonth, byte byEndDay)
        {
            ErrorMessage = "'DSTHandling' command not implemented";
            return new List<T>();
        }

        protected virtual List<T> Command_WaterConsumption(ushort maxLiterHourConsumtion, ushort maxDaysAtZeroConsumption)
        {
            ErrorMessage = "'Water Consumption' command not implemented";
            return new List<T>();
        }

        protected virtual List<T> Command_WaterFreezingGuardTemp(double airfreeguard, double waterfreeguard)
        {
            ErrorMessage = "'Water Freezing Guard' command not implemented";
            return new List<T>(); ;
        }
    }
    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                              C L O C K    H A N D L E R S                                          ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public abstract class ClockHandler
    {
        protected readonly long MAX_TICKS_FOR_LAG = TimeSpan.FromSeconds(6).Ticks;
        public ClockHandler(BaseStrategy ActiveStrategy)
        {
            this.ActiveStrategy = ActiveStrategy;

            // ActiveStrategy.TimeLimitToSkipSetClock potrebbe contenere i valori letti da app.config,
            //i valori di default per il tipo di comunicazione o quelli imposta esplicitamente dalla strategia
            LimitToSkipSetClock = ActiveStrategy.TimeLimitToSkipSetClock;
        }

        protected BaseStrategy ActiveStrategy;
        public TimeSetConstraint LimitToSkipSetClock;

        protected bool EnableTimeZoneHandling;
        //Enumerato pubblico per informare il generatore di richieste dei multipunto se è il caso o meno di generare richiete di shift
        //TODO (Simone) Potrebbe valere la pena di integrare in un nuovo gestore per dispositivi multipunto? Così da evitare di rendere pubbliche queste informazioni
        public enum ClockSync
        {
            NotRequired,
            Required,
            OutOfRange
        }
        public enum AdjustPolicy
        {
            Always,             //Sempre, a prescindere dall'asincronia o meno del clock
            IfNeeded,           //Solo se lo sfasamento è superiore al limite minimo
            IfNeededLimited,    //Solo se lo sfasamento è superiore al limite minimo ed inferiore al limite massimo
            Never,              //Mai, ma viene segnalata l'eventuale asincronia se lo sfasamento è superiore al limite minimo
            Postponed           //Il clock non viene rimesso anche se ce ne fosse bisogno perchè verrà fatto in fondo alla strategia tramite comando SET_CLOCK
        }

        protected ClockHandler()
        {
            EnableTimeZoneHandling = false;
        }

        public bool AdjustClock(IStrategyResult sr, AdjustPolicy adjust_policy, bool FixForSimpleRoundtripTime)
        {
            ClockValue cv;
            if (!ReadClockSyncroInfo(out TimeSpan TimeDifference, out TimeSpan NetLag, out cv))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Fail to read clock");
                return false;
            }

            bool result;
            try
            {
                if (FixForSimpleRoundtripTime)
                    TimeDifference += NetLag;   //Attenzione al segno
                else
                    NetLag = TimeSpan.Zero;
                sr.MeterInfo.ClockDisplacement = TimeDifference.TotalSeconds;
                result = SetConditionedClock(TimeDifference, NetLag, adjust_policy);
                result &= AdjustTMZ(cv, adjust_policy);
                if ((!result) && (!sr.DiagnosticInformation.Contains(MeterDiag.Disallineamento_clock)))
                    sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Could not adjust clock value: {1}", ex, sr.IDTLT, ex.Message);
                result = false;
            }
            return result;
        }

        public bool AdjustTMZ(ClockValue cv, AdjustPolicy adjust_policy)
        {
            if (!CheckTmzOk(cv, adjust_policy))
                return SetTmz(cv);
            return true;
        }

        protected virtual bool CheckTmzOk(ClockValue cv, AdjustPolicy adjust_policy)
        {
            return true;
        }
        protected virtual bool SetTmz(ClockValue cv)
        {
            return true;
        }

        //Si incrocia la necessità di sincronizzare con la possibilità di farlo
        public bool SetConditionedClock(TimeSpan tsDifference, TimeSpan NetLag, AdjustPolicy adjust_policy)
        {
            bool SyncResult;

            ClockSync Sync = CheckClock(tsDifference);

            if (adjust_policy == AdjustPolicy.Always
                || Sync == ClockSync.Required && (adjust_policy == AdjustPolicy.IfNeeded || adjust_policy == AdjustPolicy.IfNeededLimited)
                || Sync == ClockSync.OutOfRange && adjust_policy == AdjustPolicy.IfNeeded)
            {
                if (adjust_policy == AdjustPolicy.Always)
                    LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} - Unconditioned set clock. Time difference is {tsDifference.TotalMinutes:0.0} minutes");
                else
                    LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} - Time difference is {tsDifference.TotalMinutes:0.0} minutes, sync is required");
                SyncResult = SetClock(NetLag, tsDifference);
            }
            else if (adjust_policy == AdjustPolicy.Postponed)
            {
                SyncResult = true; //Se il comando fallirà non ci sarà l'informazione MeterDiag.Disallineamento_clock
                LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} - Set clock is postponed and will be perfomed by command. Time difference is {tsDifference.TotalMinutes:0.0} minutes");
            }
            else
            {
                SyncResult = (Sync == ClockSync.NotRequired);
                if (adjust_policy == AdjustPolicy.Never)
                    LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} - Set clock is inhibited. Time difference is {tsDifference.TotalMinutes:0.0} minutes, clock {(SyncResult ? " aligned" : " misaligned")}");
                else
                    LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} - Time difference is {tsDifference.TotalMinutes:0.0} minutes, sync skipped, clock {(SyncResult ? " aligned" : " misaligned")}");
            }
            return SyncResult;
        }

        public ClockSync CheckClock(TimeSpan tsDifference)
        {
            //In base alla differenza eseguo per l'azione adeguata
            if (tsDifference.Duration() < LimitToSkipSetClock.Lower)
            {
                //LoggerManager.Debug("ID {0} - Time difference ({1:0.0} minutes) too low, do nothing", ActiveStrategy.KPDR, tsDifference.TotalMinutes);
                return ClockSync.NotRequired;
            }
            if (tsDifference.Duration() > LimitToSkipSetClock.Upper)
            {
                //LoggerManager.Warn("ID {0} - Time difference ({1:0.0} minutes) too high, unable to be remotely set", ActiveStrategy.KPDR, tsDifference.TotalMinutes);
                return ClockSync.OutOfRange;
            }
            //LoggerManager.Debug("ID {0} - Time difference ({1:0.0} minutes) in range to be set", ActiveStrategy.KPDR, tsDifference.TotalMinutes);
            return ClockSync.Required;
        }

        /// <summary>
        /// Lettura informazioni sull'orario del dispositivo
        /// </summary>
        /// <param name="TimeDifference">Differenza tra ora esatta ed orologio del device (non tiene conto della latenza della rete)</param>
        /// <param name="NetLag">Stima della latenza della rete</param>
        /// <returns>Se la lettura è andata a buon fine</returns>
        public abstract bool ReadClockSyncroInfo(out TimeSpan TimeDifference, out TimeSpan NetLag, out ClockValue cv);

        /// <summary>
        /// scrittura dell'ora nel dispositivo
        /// </summary>
        /// <param name="NetLag">Stima del ritardo introdotto dalla rete di comunicazione</param>
        /// <param name="tsDifference">Sfasatura dell'ora del dispositivo: usato solo in caso di comunicazione asincrona</param>
        /// <returns></returns>
        protected abstract bool SetClock(TimeSpan NetLag, TimeSpan tsDifference);

        public bool SetClock()
        {
            return SetClock(TimeSpan.Zero, TimeSpan.Zero);
        }
    }
}
