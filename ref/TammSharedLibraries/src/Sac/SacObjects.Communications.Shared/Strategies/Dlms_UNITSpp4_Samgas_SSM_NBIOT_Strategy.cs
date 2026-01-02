using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_UNITSpp4_Samgas_SSM_NBIOT_Strategy : Dlms_UNITSpp4_Samgas_NBIOT_Strategy
    {
        protected ModuleManagement HandleStatistics;

        public Dlms_UNITSpp4_Samgas_SSM_NBIOT_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            HandleStatistics = GetHandleStatistics();
            
            BaseDataMan = new Dlms_UNITSpp4_Samgas_SSM_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ, DeviceFirmwareVersion, HandleStatistics.IsAuthorized, anagrafica.Parameters );

            IsGetWithListSupported = true;  //In realtà è superfluo perchè nella base il test è stato condizionato dal COST (dovuto alla convivenza di RSE e SSM_ICON)
            ConfigurationRequired = false;

            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 5;
            MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = DeviceFirmwareVersion.IsAtLeast(2, 11) ? (ushort)1 : (ushort)5;
            HourlyLoadProfiles.IsImplemented = true;
            //CreateDlmsBlockRequestHelper(BaseDataMan as Dlms_DataManager);
            blockRequestHelper = new DlmsSSMBlockRequestHelper(anagrafica, (Dlms_DataManager)BaseDataMan, LOAD_TODAY_UNCOMPLETE_TRACES, HandleStatistics)
            {
                maxDaysNumberPerRequestOfDay = MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY,
                maxDaysNumberPerRequestOfQuarter = MAX_DAYS_NUMBER_PER_REQUEST_OF_QUARTERHOUR,  //Rimane CONST finchè non avremo necessità di modificarlo
                maxDaysNumberPerRequestOfHour = MAX_DAYS_NUMBER_PER_REQUEST_OF_HOUR
            };

            //Per gli SSM è stato verificato che il frame counter associato alla ExceptionResponse è corretto e può essere usato per 
            //aggiornare quello del SAC e rifare la richiesta
            protocol.UpdateFCFromExceptionResponse = true;

        }

        protected override void PreSetFirmwareUpdateParameters()
        {
            // CreateParametersForSupercap();
            MaxConnectionLengthInSeconds = GetMaxConnectionLength();
            MaxNumberOfBlocksPerDownloadSession = GetMaxNumberOfBlocks();
            FiorentiniImageBlockSize = 198;
        }

        protected override bool RequiredInfoAvailable(IStrategyResult sr)
        {
            //Per l'SSM_ICON250_LTE è fondamentale sapere la versione firmware per capire se è il modello nuovo
            //con le DailyStatistics oppure no. Se non è conosciuta la leggo come prima cosa.
            if (DeviceFirmwareVersion?.IsUnknown == true)
            {
                sr.Bookmark = BookMarks.Configuration;
                List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>()
                {
                    (DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2),
                    (DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2)
                };
                if (!MultipleRequestLoad(Requests, sr))
                    return false;

                DeviceFirmwareVersion.Renew(sr.MeterInfo.VF);

                //Ricarico l'HandleStatistics, il corretto DlmsProfileElement nel DataManager e il blockRequestHelper
                //Nota: non posso ricreare un nuovo DataManager perchè il Measurecontainer già contiene la push iniziale
                //Inoltre la generazione di un DataManager è molto onerosa visto che deve instanziare tutte le classi padre
                HandleStatistics = GetHandleStatistics();
                (blockRequestHelper as DlmsSSMBlockRequestHelper).RefreshHandleStatistics(HandleStatistics);
                (BaseDataMan as Dlms_UNITSpp4_Samgas_SSM_DataManager).GetActualDBases(HandleStatistics.IsAuthorized);
                MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = DeviceFirmwareVersion.IsAtLeast(2, 11) ? (ushort)1 : (ushort)5;
                return !DeviceFirmwareVersion.IsUnknown;
            }
            return true;
        }

        protected override bool MeasureTraceUpdateByCF(bool result, DlmsObjectId CFObjectID)
        {
            //Per alcune CF potrebbe essere richiesto di non proseguire con la normale strategia ma uscire immediatamente
            switch (CFObjectID)
            {
                case DlmsObjectId.CompactFrame73:
                    TraceMeasuresUpdate(OutType.P_avg_g);
                    return false;
                default:
                    return result;
            }
        }

        protected ModuleManagement GetHandleStatistics()
        {
            return new ModuleManagement()
            {
                IsImplemented = DeviceFirmwareVersion.IsAtLeast(2, 11), //mail di Federico Aavellina di venerdì 23/12/2022 09:44
                IsModuleActive = ModulesCache.IsAuthorized(anagrafica.DISCO, ModulesCache.MODULODATISTATISTICI), //Il modulo è attivo se è presente su Redis
                ActivationDate = ModulesCache.Date(anagrafica.DISCO, ModulesCache.MODULODATISTATISTICI) //La data serve solo per limitare lo storico
            };
        }

        #region block request helper
        public class DlmsSSMBlockRequestHelper : DlmsBlockRequestHelper
        {
            protected ModuleManagement HandleStatistics;

            public DlmsSSMBlockRequestHelper(StrategyRegistryEnhanced anagrafica, Dlms_DataManager dataManager, bool loadUncomplete, ModuleManagement HandleStat) : base(anagrafica, dataManager, loadUncomplete)
            {
                HandleStatistics = HandleStat;
            }

            public void RefreshHandleStatistics(ModuleManagement HandleStat)
            {
                HandleStatistics = HandleStat;
            }

            protected override OutType OneForAll(DlmsDataManagerHelper.DlmsProfileElement profileElement)
            {
                if (HandleStatistics.IsAuthorized)
                    return OutType.P_avg_g;
                else
                    return base.OneForAll(profileElement);
            }

            protected override (DateTime dtBeginCollection, DateTime dtEndCollection) computeBlockRequestDates(DataHelper.Period period)
            {
                (DateTime dtBeginCollection, DateTime dtEndCollection) = base.computeBlockRequestDates(period);

                //Se leggo il Daily profile devo limitare i giorni alla data di attivazione del modulo (se attivo)
                //TODO così non riesco a tappare i buchi dei totalizzatori giornalieri precedenti l'attivazione del modulo
                if (period == DataHelper.Period.Day && HandleStatistics.IsAuthorized && dtBeginCollection < HandleStatistics.ActivationDate)
                    dtBeginCollection = HandleStatistics.ActivationDate; //La ActivationDate non può essere nel futuro                
                return (dtBeginCollection, dtEndCollection);
            }
        }

        #endregion block request helper

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new UniTs_SAMGAS_SSM_NBIOT_CommandsFromMDM(this);
            }
        }

        protected override DlmsObjectId GetCFToRead(bool PrepaidMode)
        {
            return DlmsObjectId.CompactFrame02;    // (Previous day data)     
        }
        protected override bool MetrologicalEventReadRequired { get { return true; } }

        public override void UpdateTraceMeasureDTM(IStrategyResult sr)
        {
            //Prima di fare l'update delle trace measure elimino l'eventuale curva parziali di oggi (arrivata con la CF3) per poterla leggere completa domani
            //Utilizzo la CommunicationStartTime per essere più accurato (rispetto a Now)
            RemoveTodayTmFor(OutType.Qb_h, sr.CommunicationStartTime);

            ////Prima di fare l'update delle trace measure mi assicuro che 
            ////non ci sia una curva del giorno gas attuale (parziale arrivata con la CF3)
            ////e nel caso la tolgo per poterla leggere completa il giorno successivo)
            //DaysIntervalsCollection D_Interval;
            //if (anagrafica.Parameters.MeasuresRange.TryGetValue(OutType.Qb_h, out D_Interval))
            //{
            //    //In sr.CommunicationStartTime.Date c'è l'ora d'inizio comunicazione in ora remote
            //    //Se, ad esempio l'OFG=6 e la comunicazione è alle 02:30 del 29 allora il giorno gas attuale è 28
            //    //Se chiama alle 10:30 del 29 il giorno gas attuale è 29
            //    DateTime CurrentGasDay = sr.CommunicationStartTime.Date;
            //    if (sr.CommunicationStartTime.Hour <= anagrafica.OFGC)
            //        CurrentGasDay = CurrentGasDay.AddDays(-1);
            //    D_Interval.RemoveSingleDay(CurrentGasDay);
            //}
            base.UpdateTraceMeasureDTM(sr);
        }

        //Mantengo l'ordine uguale alla versione precedente con i preprotetti
        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Tot_Vb_g:
                    return 0;
                case OutType.Tot_Vme_g:
                    return 1;
                case OutType.Qb_h:
                    return 2;
                case OutType.T_h:
                    return 3;
                case OutType.P_avg_g:
                    return HandleStatistics.IsAuthorized ? 4 : -1;
                default:
                    return -1;
            }
        }

        #region periodiche

        /// <summary>
        /// Metodo per la selezione degli OBIS da leggere con la periodica.
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
        }

        //Parametri di configurazione da leggere ogni PUPP giorni con le periodiche (lunghe)
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2));
            EntitiesToRead.AddRange(PgvInfoGroup);
            EntitiesToRead.Add((DlmsObjectId.AlarmMask, DlmsAttributeId.Attr2));
        }


        #endregion

        #region Profili orari

        protected override bool DBaseReadRequired { get { return true; } }

        protected override bool DBCustomAcquisition()
        {

            // Occorre leggere l'OBIS Proprietary Hourly Load Profile 7-0:99.98.128.9 che contiene i totalizzatori orari, le temperature orarie e le pressioni orarie

            //Mantengo l'autorizzazione, potrebbe servire per gli ICON_NBIOT europei
            if (!HourlyLoadProfiles.IsAuthorized)
                return false;

            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Skipping procedure for communication error ({executeResult})");
                return false;
            }

            if (anagrafica.DTI.Date >= DateTime.Today)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Skipping procedure for invalid start date ({anagrafica.DTI.Date})");
                return false;
            }


            bool dataCollected = false;
            DlmsDataManagerHelper.DlmsProfileElement profileElement = Dlms_UNITSpp4_Samgas_SSM_DataManager.UNITShour_ProfileElementSSM;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Custom read for obis {profileElement.Obis}");

            // int requested_days = 0;        //Numero di richieste dati esaudite: da limitare per non allungare la comunicazione e la successiva scrittura dati sul DB
            int received_days = 0;    //numero di richieste totali: da limitare per non allungare la comunicazione

            IEnumerable dbIterator = GetDBIterator(profileElement.Periodo);
            OutType[] lGrandezzeLoggate = profileElement.CapturedEntity.Select(ot => ot.GrandezzaTM).ToArray();

            foreach (DateTime dt in dbIterator)
            {
                if (lGrandezzeLoggate.Where(t => t != OutType.None).All(k => IsMeasurePresent(k, dt)))
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Data available for {dt:d}");
                    continue;
                }

                DateTime dtCoreTimeUTC, dtStartTime, dtEndTime, EndOfGasDayUTC;

                //Lettura del load profile di un giorno in 4 step di 6 ore
                const int numeroOreRichieste = 6;

                //Siccome potrebbe essere necessario ricostruire la curva delle portate a partire da quella dei totalizzatori,
                //la prima richiesta conterrà anche l'ultimo campione del giorno precedente per poter fare la differenza
                bool firstRequest = true;

                dtCoreTimeUTC = ThisDataManager.BaseTime.ConvertRemoteToUTC(dt + ThisDataManager.BaseTime.OFG);
                EndOfGasDayUTC = ThisDataManager.BaseTime.ConvertRemoteToUTC(dt.AddDays(1) + ThisDataManager.BaseTime.OFG);

                bool doit = true;
                int step = 0;

                //Memorizzo le date delle richieste effettuate per facilitare il rollback nel caso di acquisizione parziale a causa di errore
                List<string> RequestDate = new List<string>();

                //Se manca il giorno 03/05 devo chiedere da 03/05 ore 06:00 a 04/05 ore 06:00
                //perchè il giorno gas 03/05 inizia alle ore 07:00 e finisce il 04/05 alle ore 06:00 e mi serve anche il campione precedente

                while (doit)
                {   //Remote time (TMZ=4 estivo)            UTC 
                    //06:00 -> 13:00                        04:00 -> 11:00   -> contiene un campione in più per ricostruire le portate
                    //14:00 -> 20:00                        12:00 -> 18:00
                    //21:00 -> 03:00                        19:00 -> 01:00
                    //04:00 -> 06:00                        02:00 -> 04:00

                    int AskOneMoreSampleForCreateDemandsFromTotalizer = firstRequest ? -1 : 0;

                    dtStartTime = dtCoreTimeUTC + TimeSpan.FromHours(1 + AskOneMoreSampleForCreateDemandsFromTotalizer + step * numeroOreRichieste);
                    dtEndTime = dtCoreTimeUTC + TimeSpan.FromHours((step + 1) * numeroOreRichieste);

                    firstRequest = false;

                    //Mi fermo alla fine del giorno gas
                    if (dtEndTime >= EndOfGasDayUTC)
                    {
                        dtEndTime = EndOfGasDayUTC;
                        doit = false;
                    }
                    int iArrayElements;
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking {profileElement.Obis} for records between {dtStartTime} and {dtEndTime}");
                    try
                    {
                        iArrayElements = ReadSelection(profileElement.Obis, dtStartTime, dtEndTime);
                        RequestDate.Add(dtStartTime.ToString());
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error($"ID {anagrafica.IDTLT} - {ex.Message}");
                        //Serve solo per non saltare troppo lontano prima di fare la cancellazione dei dati parziali relativi al giorno gas chiesto
                        iArrayElements = -1;
                    }
                    if (iArrayElements < 0)
                    {
                        ThisDataManager.ElementsForPostProcess.RemoveAll(t => RequestDate.Contains(t.Request.lParamList[0].value));

                        if (executeResult != MeterCommunicationResult.OK_OK)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Skipping procedure for communication error ({executeResult})");

                        }
                        //Che errore può essere? Comunque continuo regolarmente
                        return dataCollected;
                    }
                    step++;
                }
                //uscita senza errori
                dataCollected = true;
                UpdateTraceMeasures(profileElement, dt, dt.AddDays(1).AddSeconds(-1));// Nota, questa aggiorna solo la TM della T_h, non la Qb_h
                
                received_days++;

                //Per limitare il traffico giornaliero interrompo le letture dopo un certo numero
                if (received_days >= MAX_NUMBER_OF_TRACEDAYS_PER_SESSION)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Interrupt requests to save time after {received_days} days received");
                    break;
                }
            }
            return dataCollected;
        }

        #endregion

        #region Eventi

        protected override bool CheckMetrologicalEvents(IStrategyResult sr, UInt16 cnt)
        {
            bool result = CheckAlarmEvents(sr);
            result |= CheckMetrological(sr, cnt);
            return result;
        }

        protected bool CheckAlarmEvents(IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Events;
            bool result = false;
            List<MeterEvent> lme;
            int AlarmInCF01 = 0;

            //Se non è arrivata una CF01 o in futuro una CF con l'Alarm Counter non leggo gli alarm
            if (sr.InternalInfo.EventCounters?[0] != null)
            {
                //Il FIORENTINI ha il Porgressivo evento che inizia da zero quindi l'EventCounter è sempre uno in più
                //Ad esempio se ci sono 2 allarmi, il Eventcounter sarà 2 e gli eventi presenti avranno counter 0 e 1
                uint MaxProgressiveAlarm;//= (sr.InternalInfo.EventCounters[0].Value == 0) ? 0 : sr.InternalInfo.EventCounters[0].Value - 1;
                if (sr.InternalInfo.EventCounters[0].Value > 1)
                    MaxProgressiveAlarm = sr.InternalInfo.EventCounters[0].Value - 1;
                else
                    MaxProgressiveAlarm = 0;

                AlarmInCF01 = sr.Events.Count(t => t.SourceQueue == 2);
                ushort lastKnown = (ushort)codeves.GetLastKnown(LogSource.metrological_alarm);
                LoggerManager.Debug($"ID {sr.IDTLT} - Last known alarm: {lastKnown}");

                if (lastKnown >= MaxProgressiveAlarm)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} - All alarms are already known");
                }
                else
                {
                    //Tolgo quelli già arrivati
                    int Max = (int)(MaxProgressiveAlarm - AlarmInCF01);
                    //Conversione da int a ushort ma non crea problemi perchè deriva da numeri ushort
                    ushort MaxtoRead = (ushort)((Max >= 0) ? Max : 0);

                    if (lastKnown >= MaxtoRead)
                    {
                        //Con gli allarmi arrivati nella CF01 sono in pari
                        LoggerManager.Debug($"ID {sr.IDTLT} - No new alarm to read");
                    }
                    else
                    {
                        //Mi mancano alcuni allarmi, procedo alla lettura da lastKnown fino a MaxtoRead
                        //Potrei finire per rileggere alcuni eventi arrivati con la CF01 in una comunicazione precedente se non ero riuscito
                        //a leggere tutti gli allarmi mancanti, rischio accettabile
                        LoggerManager.Debug($"ID {sr.IDTLT} - There are {MaxtoRead - lastKnown} alarms to read");

                        lme = ReadEvents(DlmsObjectId.EventLogAlarmSsm, DlmsObjectId.Event_Counter_for_Alarm_log, ref lastKnown, MaxtoRead);
                        sr.Events.AddRange(lme);

                        //Controllo se li ho letti tutti
                        if (lastKnown == MaxtoRead)
                        {
                            codeves.SetLastKnown(LogSource.metrological_alarm, MaxProgressiveAlarm);
                        }
                        else
                        {
                            //Purtroppo il PushRT aggiorna la DTM con il max del progressivo quindi si creerebbe un buco
                            // Allora marchiamo quelli arrivati con la CF01 in modo che non vengano usati per il calcolo del CODEVE
                            codeves.SetLastKnown(LogSource.metrological_alarm, lastKnown);
                            foreach (MeterEvent Eve in sr.Events.Where(t => t.SourceQueue == 2))
                            {
                                Eve.ExcludeFromCodeve = true;
                            }
                        }
                        result = lme.Any();
                    }
                }
            }

            return result;
        }

        protected bool CheckMetrological(IStrategyResult sr, UInt16 cnt)
        {
            //cnt mi aspetto che sia sempre presente perchè è in tutte le CF
            //Controllo se mancano eventi metrologici considerando anche quelli già letti (caso della CF01) 
            UInt16 EventsInCF01 = (UInt16)sr.Events.Count(t => t.SourceQueue == 1);
            UInt16 MaxProgressive = (cnt == 0) ? (UInt16)0 : (UInt16)(cnt - 1);

            bool result = false;

            UInt16 lastKnown = (UInt16)codeves.GetLastKnown(LogSource.metrological);
            LoggerManager.Debug($"ID {sr.IDTLT} - Last known metrological event: {lastKnown}");

            int Max = MaxProgressive - EventsInCF01; //Tolgo quelli già arrivati
            UInt16 MaxtoRead = (UInt16)((Max > 0) ? Max : 0);

            if (lastKnown >= MaxtoRead)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - No new Metrological Events to read");
            }
            else
            {
                List<MeterEvent> lme = ReadEvents(DlmsObjectId.EventLogMetSsm, DlmsObjectId.MetrologicalEventCounter, ref lastKnown, MaxtoRead); //In caso di errore ritorna cmq una lista vuota
                if (lastKnown + EventsInCF01 == MaxProgressive)
                {
                    //Li ho letti tutti
                    codeves.SetLastKnown(LogSource.metrological, MaxProgressive);
                }
                else
                {
                    //Purtroppo il PushRT aggiorna la DTM con il max del progressivo quindi si creerebbe un buco
                    // Allora marchiamo quelli arrivati con la CF01 in modo che non vengano usati per il calcolo del CODEVE
                    codeves.SetLastKnown(LogSource.metrological, lastKnown);
                    foreach (MeterEvent Eve in sr.Events.Where(t => t.SourceQueue == 1))
                    {
                        Eve.ExcludeFromCodeve = true;
                    }
                }
                sr.Events.AddRange(lme);
                result = lme.Any();
            }
            return result;
        }

        protected override int MaxSize()
        {
            return 4;
        }

        #endregion

        #region comandi

        protected override Dlms_UNITSpxx_DataManager.DlmsScript Setup_DLMS_script(string obisCode, UInt16 Selector)
        {
            return new Dlms_UNITSpxx_DataManager.DlmsScript(obisCode, Selector);
        }

        public override bool CanUseLastKnownEvent(LogSource logbook)
        {
            //Nel caso di eventi per Earthquake il contatore va letto dal meter
            return logbook != LogSource.commparameter;
            //Al momento andrebbe letto anche per gli allarmi ma tanto non c'è il comando di recupero
        }

        protected override DateTime CustomizedActivationDate(DateTime activation_date)
        {
            return (BaseDataMan as MeasureStorageDataManager).BaseTime.ConvertRemoteToUTC(activation_date);
        }

        #endregion

    }


    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class UniTs_SAMGAS_SSM_NBIOT_CommandsFromMDM : UniTs_SAMGAS_XXX_NBIOT_CommandsFromMDM
    {
        public UniTs_SAMGAS_SSM_NBIOT_CommandsFromMDM(DlmsBaseStrategy strategy) : base(strategy)
        { }

        protected override List<DlmsRequestData> Command_Set_PGV(string bits, UInt16 DaysWithoutComm, UInt32 TamperingAttempts)
        {
            //Il comando dovrebbe fallire già nella creazione del comando quindi qua non si dovrebbe mai arrivare qui!
            ErrorMessage = "SET PGV not available for FIORENTINI_SSM_ICON250_LTE devices, use PGVUS";
            return null;
        }

        protected override List<DlmsRequestData> Command_Set_PGVUS(string bits, UInt16 DaysWithoutComm, UInt32 TamperingAttempts)
        {
            //Ad es. 1100 0100 0000 0110;15;3

            //0  CLOSURE_DUE_TO_MISSING_COMMUNICATION
            //1  CLOSURE_DUE_TO_TAMPERING
            //5  CLOSURE_DUE_TO_MEASURE_ERROR
            //13 CLOSURE_DUE_TO_AIR_DETECTION
            //14 CLOSURE_DUE_TO_EARTHQUAKE

            // Deve diventare: 0110 0000 0010 0011

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddLongUnsigned(Convert.ToUInt16(Reverse(bits.PadRight(16, '0')), 2));
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2, dpb.Lista));
            if (DaysWithoutComm != UInt16.MinValue)
            {
                dpb.Clear();
                dpb.OpenArray();
                dpb.AddLongUnsigned(DaysWithoutComm);
                dpb.CloseArray();
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DaysWithoutCommsThreshold, DlmsAttributeId.Attr2, dpb.Lista));
            }
            if (TamperingAttempts != UInt32.MinValue)
            {
                dpb.Clear();
                dpb.OpenArray();
                dpb.AddDoubleLongUnsigned(TamperingAttempts);
                dpb.CloseArray();
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.TamperingAttemptsThreshold, DlmsAttributeId.Attr2, dpb.Lista));
            }
            return lRequests;
        }

        protected override List<DlmsRequestData> Command_Set_ALARMMASK(string bits)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddDoubleLongUnsigned(Convert.ToUInt32(Reverse(bits.PadRight(32, '0')), 2));
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.AlarmMask, DlmsAttributeId.Attr2, dpb.Lista));

            return lRequests;
        }

        protected override void CreatePPP_Setup(List<DlmsRequestData> lRequests, DlmsObjectId PPP_SETUP, string apnU, string apnP)
        {
            //Il FIORENTINI_SSM_ICON250_LTE non implementa il PPP 
            //quindi occorre evitare di spedirlo al meter altrimenti tutto il comando finisce in KO
            //anche se l'APN è stato correttamente aggiornato
        }

        protected override List<DlmsRequestData> Command_Reset_Event_Metrological()
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddInteger(0);
            DlmsRequestData tmp = new DlmsActionRequestData(DlmsObjectId.EventLogMetSsm, DlmsMethodId.Method1, dpb.Lista);
            lRequests.Add(tmp);
            return lRequests;
        }

        public override byte[] GetOBIS(ushort CF_Number)
        {
            //CF2=0-0:66.0.128.2  CF3=0-0:66.0.128.3
            return new byte[] { 0x00, 0x00, 0x42, 0x00, 0x80, (byte)CF_Number };
        }

        protected override void GetScheduler(string[] Par, PreProtected_CF10 CF10, bool utcTime)
        {
            //Il FIORENTINI_SSM_250ICON_LTE non ripulisce in automatico le finestre dello scheduler non utilizzate
            //per cui dobbiamo farlo noi

            base.GetScheduler(Par, CF10, utcTime);

            PropertyInfo PI;
            for (int i = Par.Length; i < 7; i++)
            {
                PI = CF10.GetType().GetProperty($"Scheduler1ExecutionTime{i - 2}");
                PI.SetValue(CF10, new DlmsDateTime());
            }


        }

        protected override List<DlmsRequestData> Command_Set_NBIOTBANDS(string CatM, string Nb)
        {
            //CatM è un vettore di 20 caratteri che rappresentano le 20 bande. Se il valore è 1 la banda va 
            //presa altrimenti no. Ad esempio se il contenuto di CatM è 00000000000000000101 vanno selezionate
            //la B1 e la B3

            //Il formato della stringa è stato verificato nel momento della creazione del comando

            string CatMtoSend = GetCatM(CatM);
            string NbtoSend = GetNbiot(Nb);

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.OpenStructure();

            dpb.AddVisibleString(CatMtoSend);
            dpb.AddVisibleString(NbtoSend);
            dpb.CloseStructure();

            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.NBIoT_BandToUse, DlmsAttributeId.Attr2, dpb.Lista));
            return lRequests;
        }


        protected string GetCatM(string Catm)
        {
            BandsToUse Btu_CatM = new BandsToUse(CreateeMTC());
            for (int i = 0; i < Catm.Length; i++)
            {
                if (Catm.Substring(Catm.Length - 1 - i, 1) == "1")
                    Btu_CatM.Check(i);

            }
            return Btu_CatM.ToString();
        }

        protected string GetNbiot(string Nbiot)
        {
            BandsToUse Btu_Nbiot = new BandsToUse(CreateNB());
            for (int i = 0; i < Nbiot.Length; i++)
            {
                if (Nbiot.Substring(Nbiot.Length - 1 - i, 1) == "1")
                    Btu_Nbiot.Check(i);

            }
            return Btu_Nbiot.ToString();
        }

        public class Band
        {
            public bool Checked;
            public byte[] SingleBand;
        }

        public class BandsToUse
        {
            const int MaxNumberOfByte = 11;
            Band[] ArrayOfbands;

            public BandsToUse(Band[] Bands)
            {
                ArrayOfbands = Bands;
            }

            public void Check(int i)
            {
                ArrayOfbands[i].Checked = true;
            }

            public override string ToString()
            {
                byte[] Result = SumBands();
                return StringByteHelper.ByteArrayToString(Result);
            }

            private byte[] SumBands()
            {
                byte[] Result = new byte[MaxNumberOfByte];
                for (int i = 0; i < MaxNumberOfByte; i++)
                {
                    for (int j = 0; j < ArrayOfbands.Length; j++)
                    {
                        Result[i] += (ArrayOfbands[j].Checked ? ArrayOfbands[j].SingleBand[i] : (byte)0);
                    }
                }
                return Result;
            }
        }

        public Band[] CreateeMTC()
        {
            Band[] eMTC = new Band[20];
            eMTC[0] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000001") };
            eMTC[1] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000002") };
            eMTC[2] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000004") };
            eMTC[3] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000008") };
            eMTC[4] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000010") };
            eMTC[5] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000080") };
            eMTC[6] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000800") };
            eMTC[7] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000001000") };
            eMTC[8] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000020000") };
            eMTC[9] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000040000") };
            eMTC[10] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000080000") };
            eMTC[11] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000001000000") };
            eMTC[12] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000002000000") };
            eMTC[13] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000004000000") };
            eMTC[14] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000008000000") };
            eMTC[15] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000040000000") };
            eMTC[16] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000020000000000000000") };
            eMTC[17] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000800000000000000000") };
            eMTC[18] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0001000000000000000000") };
            eMTC[19] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("1000000000000000000000") };
            return eMTC;
        }

        public Band[] CreateNB()
        {
            Band[] Nbiot = new Band[19];
            Nbiot[0] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000001") };
            Nbiot[1] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000002") };
            Nbiot[2] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000004") };
            Nbiot[3] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000008") };
            Nbiot[4] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000010") };
            Nbiot[5] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000080") };
            Nbiot[6] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000000800") };
            Nbiot[7] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000001000") };
            Nbiot[8] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000020000") };
            Nbiot[9] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000040000") };
            Nbiot[10] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000000080000") };
            Nbiot[11] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000001000000") };
            Nbiot[12] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000008000000") };
            Nbiot[13] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000000000000040000000") };
            Nbiot[14] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000020000000000000000") };
            Nbiot[15] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000400000000000000000") };
            Nbiot[16] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0000800000000000000000") };
            Nbiot[17] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("0001000000000000000000") };
            Nbiot[18] = new Band() { Checked = false, SingleBand = StringByteHelper.StringToByteArray("1000000000000000000000") };
            return Nbiot;
        }


        protected override List<DlmsRequestData> Command_Set_CATMNBPRIORITY(string Priority)
        {
            //Il controllo della stringa è stato fatto al momento della creazione del comando
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddVisibleString(Priority);
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Cat_M_NB_Priority, DlmsAttributeId.Attr2, dpb.Lista));
            return lRequests;
        }

        protected override List<DlmsRequestData> Command_Set_PROVERPULSE(string Pulse)
        {
            //The value is the number of pulses (generated in Prover Mode only) per measure unit (cubic feet).
            //Valid values are from 1 to 50 both included.

            if (!ushort.TryParse(Pulse, out ushort Tmp) || Tmp == 0 || Tmp > 50)
            {
                LoggerManager.Error($"Parameter {Pulse} is invalid for PROVERPULSE");
                return new List<DlmsRequestData>();
            }

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddLongUnsigned(Tmp);
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Prover_Pulse, DlmsAttributeId.Attr2, dpb.Lista));
            return lRequests;
        }

    }

}
