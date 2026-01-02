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
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4SamgasStrategyTnv : DlmsUniTspp4StrategyTnv
    {
        /// <summary>
        /// Indica se la lettura dell'ICCID della SIM è abilitata. Di default è disabilitata.
        /// Verrà settata sulla base di costruttore e versione firmware del meter.
        /// </summary>
        public bool EnableICCID { get; protected set; } = false;

        /// <summary>
        /// Indica quale obis deve essere usato per l'ICCID. Viene settato contestualmente al flag che abilita la lettura dell'ICCID.
        /// </summary>
        public DlmsObjectId ObisICCID { get; protected set; } = DlmsObjectId.IntegratedCircuitCardID; //Default per FIORENTINI_HM_ICON_GPRS

        public DlmsUniTspp4SamgasStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            //base.MAX_DAYS_NUMBER_PER_REQUEST_OF_HOUR = 1;    //Di solito le curve orarie non vengono chieste ma in caso occorre non eccedere
            base.MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 10;

            //Al massimo 5 Eventi in un singolo pacchetto
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 5;

            base.AutoconnectWindowTimeUTC = false;
            dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(20);
            protocol.InvokeIdCheck = true;
            DeviceFirmwareVersion = new SamgasFirmwareVersion(anagrafica.VF);
            BaseDataMan = new DlmsUniTspp4SamgasDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ, DeviceFirmwareVersion);
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Assuming VF is {DeviceFirmwareVersion}");
            CreateDlmsBlockRequestHelper(BaseDataMan as DlmsDataManagerTnv);
            blockRequestHelper.maxDaysNumberPerRequestOfDay = MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY;

        }

        /// <summary>
        /// ImageBlockSize dei meter Fiorentini dipendente dalla versione firmware e dal tipo di meter
        /// </summary>
        protected uint FiorentiniImageBlockSize;

        protected virtual double MaxDefaultConnectionLenghtInSecondsWithSuperCap { get { return 150; } }  //Da mail di Federico Bruni del lunedì 27/02/2023 11:30 (e successivo colloquio telefonico)

        protected int? MaxBlocksThisCommunication = null;

        protected override void PreSetFirmwareUpdateParameters()
        {
            if (DeviceFirmwareVersion.IsAtLeast(8, 2))
            {
                CreateParametersForSupercap();
            }
            else
            {
                CreateStandardParameters();
            }
        }

        /// <summary>
        /// Determines whether the ICCID feature should be enabled for Fiorentini devices based on the specified
        /// constructor and version.
        /// </summary>
        /// <remarks>This method enables the ICCID feature for Fiorentini devices when the constructor is
        /// <see cref="Costruttore.FIORENTINI_HM_ICON_GPRS"/>. For <see cref="Costruttore.TEXNOPARK_GPRS"/>, the feature
        /// is enabled only if the version string matches one of the predefined supported versions.</remarks>
        /// <param name="cost">The constructor type, which specifies the device manufacturer or model.</param>
        /// <param name="vf">The version string to evaluate for compatibility. Must match one of the supported versions for certain
        /// constructors.</param>
        private bool ConditionalEnableICCIDForFiorentini(Costruttore cost, string vf, string disco)
        {
            if (cost == Costruttore.FIORENTINI_HM_ICON_GPRS)
            {
                ObisICCID = DlmsObjectId.IntegratedCircuitCardID;
                return true;
            }

            if (cost == Costruttore.TEXNOPARK_GPRS)
            {
                List<string> SupportedVersions = new List<string> { "0215/0571", "0215/0572", "0217/0575", "2.15/5.71", "2.15/5.72", "2.15/5.75" };
                if (SupportedVersions.Contains(vf))
                {
                    ObisICCID = DlmsObjectId.IntegratedCircuitCardIDTexnopark;
                    return true;
                }
            }
            return false;
        }

        //Nuova versione di FIORENTINI_RSE_GSM, occorre limitare la comunicazione e impostare il block size a 450
        protected void CreateParametersForSupercap()
        {
            MaxConnectionLengthInSeconds = (int)GetMaxConnectionLength();
            MaxNumberOfMessagesPerDownloadSession = GetMaxNumberOfBlocks();
            FiorentiniImageBlockSize = 450;
        }

        //Vecchie versioni, nessuna limitazione, pacchetto da 198
        protected void CreateStandardParameters()
        {
            MaxConnectionLengthInSeconds = 36000; // 10 ore (praticamente non limitata)
            MaxNumberOfMessagesPerDownloadSession = 2500; //esteso su richiesta Cerami/Ferrari in telefonata del 29/01/2016
            FiorentiniImageBlockSize = 198;
        }

        //TMBL [SHARING ConfigurationManager]
        protected int GetMaxNumberOfBlocks()
        {
            return SacApplication.Current.Options.MaxBlocksDownloadSession ?? 2500;  //Disabilitiamo per default la limitazione del numero di pacchetti, rimane solo quella sulla lunghezza della comunicazione
        }

        //TMBL [SHARING ConfigurationManager]
        protected double GetMaxConnectionLength()
        {
            var maxConnectionLength = SacApplication.Current.Options.MaxConnectionLengthInSeconds;

            if (maxConnectionLength is null)
                maxConnectionLength = MaxDefaultConnectionLenghtInSecondsWithSuperCap; //Diverso per GPRS ed NB-IoT

            return maxConnectionLength.Value;
        }

        protected override void SetParameterForGlobalscript(DataParametersBuilder paramBuilder, byte parameter)
        {
            paramBuilder.Add(parameter);
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTsSamgasCommandsFromMdmTnv(this);
            }
        }

        protected override bool ReadClock(IStrategyResult sr, out TimeSpan ClockOffset, out TimeSpan NetLag)
        {
            //In caso di errore nella lettura della push ipotizzo un errore di FrameCounter e ne tento la rilettura in chiaro
            if (base.ReadClock(sr, out ClockOffset, out NetLag))
                return true;
            //A questo punto possono succedere 2 cose:
            // 1) il meter ha risposto con una CF21 ed abbiamo allineato il FC, abbiamo rifatto la richiesta e tutto è regolare
            // 2) il meter non ha risposto perchè aveva già ricevuto 3 frame counter sbagliati, in questo caso executeResult = NOK_HostNotResponding
            if (executeResult == MeterCommunicationResult.NOK_HostNotResponding || executeResult == MeterCommunicationResult.NOK_SecurityError)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Error reading daily measures. Updating FrameCounter before try again");
                RefreshRemoteManagmentFC();
                return base.ReadClock(sr, out ClockOffset, out NetLag);
            }
            else
                return false;
        }

        protected override bool DeviceNotConfigured
        {
            get
            {
                try
                {
                    return base.DeviceNotConfigured;
                }
                catch (InvalidOperationException)
                {
                    RefreshRemoteManagmentFC();
                    return base.DeviceNotConfigured;
                }
            }
        }

        //Il FIORENTINI aggiorna il contatore eventi DOPO avere registrato l'evento nel logbook (il primo evento contiene lo 0 e l'ultimo è CNT - 1)
        //In sostanza i progressivi degli eventi sono zero-based
        protected override bool CheckMetrologicalEvents(IStrategyResult sr, ushort cnt)
        {
            if (cnt == 0)
                return false;
            return base.CheckMetrologicalEvents(sr, (ushort)(cnt - 1));
        }

        protected override DlmsObjectId GetCFToRead(bool PrepaidMode)
        {
            //Nota: la proprietà IsUNITSPP è un'informazione che dipende dal protocollo e quindi
            //non basta per gestire eventuali meter che implementano le CF48 ma che non spediscono
            //le push (ci sono?)
            //Se il meter FIORENTINI ha fatto la push non eseguo mai la GetCFToRead, se non ha fatto
            //la push allora IsUNITSPP=false e quindi l'if seguente non serve
            if (dlmsProtocolTnv.IsUNITSPP)
                return PrepaidMode ? DlmsObjectId.CompactFrame49 : DlmsObjectId.CompactFrame48;

            if (PrepaidMode)
                return DlmsObjectId.CompactFrame20;
            else
                return (HourlyLoadProfiles.IsImplemented) ? DlmsObjectId.CompactFrame97 : DlmsObjectId.CompactFrame17;
        }

        protected override bool DBaseReadRequired { get { return DeviceFirmwareVersion.IsAtLeast(1, 23); } }

        protected override bool MetrologicalEventReadRequired { get { return DeviceFirmwareVersion.IsAtLeast(1, 22); } } //Così non richiede eventi se la versione è vecchia o sconosciuta

        ////#region Eventi


        protected override List<MeterEvent> ReadEvents(DlmsObjectId logProfileId, DlmsObjectId CounterId, ref UInt16 LastKnownCodeEve, UInt16 CurrentCodEve)
        {
            if (anagrafica.COST == Costruttore.FIORENTINI_RSE_NBIOT
                || anagrafica.COST == Costruttore.FIORENTINI_RSV_NBIOT
                || anagrafica.COST == Costruttore.FIORENTINI_SSM_NTC_NBIOT
                || anagrafica.COST == Costruttore.FIORENTINI_SSM_ICON250_LTE
                || anagrafica.COST == Costruttore.FIORENTINI_SSM_ICON_NBIOT
                || anagrafica.COST == Costruttore.FIORENTINI_HM_ICON_NBIOT
                || anagrafica.COST == Costruttore.FIORENTINI_HM_ICON_GPRS)
                return base.ReadEvents(logProfileId, CounterId, ref LastKnownCodeEve, CurrentCodEve);

            //L'algoritmo prevede di leggere un intero blocco dal più vecchio al più recente
            //Se la risposta non contiene eventi il metodo termina
            //Gli eventi ricevuti vengono estratti e ne viene calcolato il MAX
            //ed il metodo viene nuovamente invocato

            UInt16 FirstMissingEventCode = (UInt16)(LastKnownCodeEve + 1);
            List<MeterEvent> lMeterEvents = new List<MeterEvent>();
            List<MeterEvent> tmp;
            while (FirstMissingEventCode <= CurrentCodEve)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - First event to read is #{FirstMissingEventCode}, last event to read is #{CurrentCodEve}");
                //ushort LastMissing = (ushort)Math.Min(CurrentCodEve, FirstMissingEventCode + 5);
                ushort LastMissing = CurrentCodEve; //<- Da verificare per le ultime versioni FW ... sfrutta una non conformità al DLMS delle prime versioni FW
                tmp = ReadEventsBlock(logProfileId, CounterId, FirstMissingEventCode, LastMissing);
                if (tmp == null) //c'è stato un errore nel processo di lettura, il CurrentCodEve potrebbe non essere stato raggiunto
                    return lMeterEvents;
                if (tmp.Count == 0)
                {
                    //Il device segnala che non ci sono più eventi disponibili quando invece mi sarei aspettato il Codeve segnalato come presente dalla CF
                    //È una anomalia che non si dovrebbe presentare mai
                    lMeterEvents.AddRange(FillWithDummy(FirstMissingEventCode, LastMissing, logProfileId));
                    break;
                }
                LastKnownCodeEve = (ushort)tmp.Max(t => t.ProgressivoEvento);
                FirstMissingEventCode = (ushort)(LastKnownCodeEve + 1);
                lMeterEvents.AddRange(tmp);
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - {lMeterEvents.Count} event(s) retrieved from {CounterId}");
            return lMeterEvents;
        }


        //////Questo metodo è specifico per il FIORENTINI per ovviare il problema delle N richieste che andrebbero comunque fatte anche in assenza di eventi
        ////protected override List<MeterEvent> ReadEvents(DlmsObjectId logProfileId, DlmsObjectId CounterId, ref UInt16 LastKnownCodeEve, UInt16 CurrentCodEve)
        ////{
        ////    if (anagrafica.COST == Costruttore.FIORENTINI_RSE_NBIOT
        ////        || anagrafica.COST == Costruttore.FIORENTINI_RSV_NBIOT
        ////        || anagrafica.COST == Costruttore.FIORENTINI_SSM_NTC_NBIOT
        ////        || anagrafica.COST == Costruttore.FIORENTINI_SSM_ICON250_LTE
        ////        || anagrafica.COST == Costruttore.FIORENTINI_SSM_ICON_NBIOT
        ////        || anagrafica.COST == Costruttore.FIORENTINI_HM_ICON_NBIOT)
        ////        return base.ReadEvents(logProfileId, CounterId, ref LastKnownCodeEve, CurrentCodEve);

        ////    //L'algoritmo prevede di leggere un intero blocco dal più vecchio al più recente
        ////    //Se la risposta non contiene eventi il metodo termina
        ////    //Gli eventi ricevuti vengono estratti e ne viene calcolato il MAX
        ////    //ed il metodo viene nuovamente invocato

        ////    UInt16 FirstMissingEventCode = (UInt16)(LastKnownCodeEve + 1);
        ////    List<MeterEvent> lMeterEvents = new List<MeterEvent>();
        ////    List<MeterEvent> tmp;
        ////    while (FirstMissingEventCode <= CurrentCodEve)
        ////    {
        ////        LoggerManager.Debug($"ID {anagrafica.IDTLT} - First event to read is #{FirstMissingEventCode}, last event to read is #{CurrentCodEve}");
        ////        tmp = ReadEventsBlock(logProfileId, CounterId, FirstMissingEventCode, (ushort)Math.Min(CurrentCodEve, FirstMissingEventCode + 5));
        ////        if (tmp == null) //c'è stato un errore nel processo di lettura, il CurrentCodEve potrebbe non essere stato raggiunto
        ////            return lMeterEvents;
        ////        if (!tmp.Any())
        ////        {
        ////            //Il device segnala che non ci sono più eventi disponibili quando invece mi sarei aspettato il Codeve segnalato come presente dalla CF
        ////            //È una anomalia che cmq non si dovrebbe maipresentare
        ////            LoggerManager.Warn($"ID {anagrafica.IDTLT} - Event #{CurrentCodEve} is not available in the device!");
        ////            lMeterEvents.Add(new MeterEvent() { ProgressivoEvento = CurrentCodEve, Descrizione = "ATTENZIONE: l'evento non è più disponibile sul dispositivo", DataEvento = DateTime.Now, HexEvento = "FF" });
        ////            break;
        ////        }
        ////        LastKnownCodeEve = (UInt16)(tmp.Max(t => t.ProgressivoEvento));
        ////        FirstMissingEventCode = (UInt16)(LastKnownCodeEve + 1);
        ////        //LoggerManager.Debug("ID {0} - Max loaded event is {1}", anagrafica.IDTLT, FirstMissingEventCode - 1);
        ////        lMeterEvents.AddRange(tmp);
        ////    }
        ////    LoggerManager.Debug($"ID {anagrafica.IDTLT} - {lMeterEvents.Count} event(s) retrieved from {CounterId}");
        ////    return lMeterEvents;
        ////}

        ////#endregion Eventi

        #region Gestione custom della valvola per i prepagati

        /// <summary>
        /// Chiusura personalizzata per data nel futuro nelle versioni FW precedenti la 1.28
        /// </summary>
        /// <param name="sr"></param>
        /// <returns></returns>
        protected override MeterCommandResult PerformValveDisconnection(IStrategyResult sr, double? balance, bool? vacationMode)
        {
            MeterCommandResult mcr = PreBuildUnsolicitedCommandResultPrepay(true, balance, vacationMode);
            PreProtected_DisconnectControl ppdc = new PreProtected_DisconnectControl
            {
                IDTLT = anagrafica.IDTLT,
                ClosingWithSnapshot = true,
                OpenValidityTime = 0xFFF0,
                Password = PrepaidPin
            };

            LoggerManager.Debug($"Id {anagrafica.IDTLT} - Chiusura valvola");
            if (DeviceFirmwareVersion.IsAtLeast(1, 28))
            {
                //Chiusura con snapshot tramite CF9
                ppdc.Operation = "CC";
                //Il device potrebbe avere uno shift del clock ... ne devo tenere conto per non correre il rischio di settare una data nel passato
                ppdc.ActivationDate = DateTime.Now.AddSeconds(30) + TimeSpan.FromSeconds(sr.MeterInfo.ClockDisplacement ?? 30);
                List<DlmsRequestData> code = SpecificCommandHandler.CommandDisconnectControl(ppdc);   //Attenzione, con il Prepagato potrebbe creare possibilità di frode
                mcr.Esito = code[0].PerformRequest(IDTLT, this);
            }
            else
            {
                //Chiusura con snapshot tramite CF9
                ppdc.Operation = "CAP";
                ppdc.ActivationDate = new DateTime(2014, 1, 1);
                List<DlmsRequestData> code = SpecificCommandHandler.CommandDisconnectControl(ppdc);   //Attenzione, con il Prepagato potrebbe creare possibilità di frode
                mcr.Esito = code[0].PerformRequest(IDTLT, this);
                if (mcr.Esito == StatoComando.Ok)
                {
                    LoggerManager.Debug($"Id {anagrafica.IDTLT} - Abilitazione riapertura per consentire PIN nei FIORENTINI");
                    mcr.Esito = code[1].PerformRequest(IDTLT, this);
                }
            }
            return mcr;
        }

        /// <summary>
        /// Snapshot personalizzata per bug nelle versioni FW precedenti la 1.28 che non effettuano lo snapshot contestuale alla chiusura
        /// </summary>
        /// <param name="sr"></param>
        protected override void OnValveClosed(IStrategyResult sr)
        {
            if (DeviceFirmwareVersion.IsAtLeast(1, 28))
            {
                base.OnValveClosed(sr);
            }
            else
            {
                //Inutile invocare la lettura dello SNAPSHOT perché non è stato fatto
                //Si potrebbe rimediare con una autolettura ma ci sono problemi con il Counter che perderebbe l'allineamento                
                //_DataManager.AutoBuildSnapshot(sr);
            }
        }

        protected override void ValveAlreadyClose(IStrategyResult sr, double? balance, bool? vacationMode)
        {
            if (DeviceFirmwareVersion.IsAtLeast(1, 28))
            {
                // Do nothing
            }
            else
            {
                LoggerManager.Info($"ID {sr.IDTLT} - Valve enabled to open with PIN");
                PerformValveReconnection(sr, balance, vacationMode);           //Inserire il PIN previsto
            }
        }


        #endregion

        #region Periodiche

        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            base.SetCustomEntitiesForPeriodicConfigurationRead(EntitiesToRead);
            EntitiesToRead.Add((DlmsObjectId.AutoConnect, DlmsAttributeId.Attr5));

            if (EnableICCID && ModulesCache.IsAuthorized(anagrafica.DISCO, ModulesCache.MODULOICCID))
                EntitiesToRead.Add((ObisICCID, DlmsAttributeId.Attr2)); //ICCID della SIM
        }

        /// <summary>
        /// Metodo per la selezione degli OBIS da leggere con la periodica .
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            if (DeviceFirmwareVersion.IsAtLeast(1, 22))
            {
                EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
                EntitiesToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
                EntitiesToRead.AddRange(PgvInfoGroup);
            }
            else
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Meter information not collected as VF < 1.22");
        }

        #endregion

        #region DBase

        protected override int GetMaxDays(DateTime Today)
        {
            //La DTI verrà controllata dopo e quindi qui non viene considerata

            //ActivationDate potrebbe mancare perchè non è stata inserita su Redis
            //Quindi HourlyLoadProfiles.ActivationDate = MinValue
            if (HourlyLoadProfiles.ActivationDate == DateTime.MinValue)
                return MAX_DAYS_TRACE_STORED;

            //La data potrebbe essere nel futuro, non chiedo niente
            if (HourlyLoadProfiles.ActivationDate >= Today)
                return 0;

            //Caso normale: Today > ActivationDate
            int DaysFromActivation = (int)(TimeSpan.FromTicks(Today.Ticks) - TimeSpan.FromTicks(HourlyLoadProfiles.ActivationDate.Ticks)).TotalDays;

            return (DaysFromActivation > MAX_DAYS_TRACE_STORED) ? MAX_DAYS_TRACE_STORED : DaysFromActivation;
        }

        protected override bool DBCustomAcquisition()
        {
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

            //Caso specifico di lettura profili orari a mezze giornate
            bool dataCollected = false;
            DlmsDataManagerHelper.DlmsProfileElement profileElement = (BaseDataMan as DlmsUniTspp4SamgasDataManagerTnv).GetUNITShour_Profile();
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Custom read for obis {profileElement.Obis} (12H)");

            int requested_days = 0,        //Numero di richieste dati esaudite: da limitare per non allungare la comunicazione e la successiva scrittura dati sul DB
                received_days = 0;    //numero di richieste totali: da limitare per non allungare la comunicazione

            IEnumerable dbIterator = GetDBIterator(profileElement.Periodo);
            OutType[] lGrandezzeLoggate = profileElement.CapturedEntity.Select(ot => ot.GrandezzaTM).ToArray();

            foreach (DateTime dt in dbIterator)
            {
                if (lGrandezzeLoggate.Where(t => t != OutType.None).All(k => IsMeasurePresent(k, dt)))
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Data available for {dt:d}");
                    continue;
                }

                DateTime dtCoreTime, dtStartTime1, dtEndTime1, dtStartTime2, dtEndTime2;

                //Lettura prima mezza giornata
                dtCoreTime = dlmsBaseDataManagerTnv.BaseTime.ConvertRemoteToUTC(dt + dlmsBaseDataManagerTnv.BaseTime.OFG);
                dtStartTime1 = dtCoreTime + TimeSpan.FromHours(1); //1 per fine ora
                dtEndTime1 = dtCoreTime + TimeSpan.FromHours(12);
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking {profileElement.Obis} for records between {dtStartTime1} and {dtEndTime1}");
                bool DataAcquired = ReadSelection(profileElement.Obis, dtStartTime1, dtEndTime1);

                if (DataAcquired)
                {
                    //Attenzione: probabilmente se questa seconda richiesta non va a buon fine le misure vengono marcate 0-null
                    dtStartTime2 = dtCoreTime + TimeSpan.FromHours(13); //12 per metà giornata + 1 per fine ora
                    dtEndTime2 = dtCoreTime + TimeSpan.FromHours(24);
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking {profileElement.Obis} for records between {dtStartTime2} and {dtEndTime2}");
                    DataAcquired = ReadSelection(profileElement.Obis, dtStartTime2, dtEndTime2);

                    if (DataAcquired)    //Se non ho avuto errori memorizzo il giorno, se ho errori irrecuperabili considero il giorno salvato lo stesso, per non richiederlo di continuo.
                    {
                        dataCollected = true;
                        UpdateTraceMeasures(profileElement, dtStartTime1, dtEndTime2);  //TODO (Simone): se non ci ha mandato alcun giorno non dobbiamo comunque evitare di richiederli?
                        received_days++;
                    }
                }
                requested_days++;

                if (executeResult != MeterCommunicationResult.OK_OK)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Skipping procedure for communication error ({executeResult})");
                    break;
                }
                //Per limitare il traffico giornaliero interrompo le letture dopo un certo numero
                //Se le richieste non hanno avuto esito positivo (caso di 0-null) le peso la metà delle altre
                // received_days + (requested_days - received_days) / 2  ---------> (received_days + requested_days) / 2
                if ((received_days + requested_days) / 2 >= MAX_NUMBER_OF_TRACEDAYS_PER_SESSION)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Interrupt requests to save time after {received_days} days received and {requested_days} days requested");
                    break;
                }
            }
            return dataCollected;
        }

        #endregion

        #region Aggiornamento Firmware

        protected override string FirmwareActivationDate(DateTime ActivationDate)
        {
            //TODO (Simone) Verificare il numero di versione richiesto
            if (DeviceFirmwareVersion.IsAtLeast(1, 21))
                return DlmsDataManagerTnv.DateToCosemString(ActivationDate);
            else
                return DlmsDataManagerTnv.DateTimeToCosemString(ActivationDate.Date);
        }

        protected override uint GetImageBlockSize()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Image block size is {FiorentiniImageBlockSize}");
            return FiorentiniImageBlockSize;
        }

        #endregion

        protected override DlmsUniTsPxxDataManagerTnv.DlmsScript SetupDlmsScript(string obisCode, UInt16 Selector)
        {
            return DeviceFirmwareVersion.IsAtLeast(3)  //Le nuove versioni sono maggiormente aderenti alla norma
            ? new DlmsUniTsPxxDataManagerTnv.DlmsScript(obisCode, Selector)
            : new DlmsUniTsPxxDataManagerTnv.UniTsCustomDlmsScript(obisCode, Selector);
        }
        protected override DateTime CustomizedActivationDate(DateTime activation_date)
        {
            // versione maggiore o uguale a 3.
            return DeviceFirmwareVersion.IsAtLeast(3) ? (BaseDataMan as MeasureStorageDataManager).BaseTime.ConvertRemoteToUTC(activation_date) : activation_date;
        }

        public override void ApplyModule(IStrategyResult sr)
        {
            //Nel caso il modulo non sia attivo le curve presenti nella sr vanno cancellate
            if (!HourlyLoadProfiles.IsAuthorized)
            {   // FIORENTINI_RSE_GSM solo gli UNITS-12, FIORENTINI_RSE_NBIOT, TEXNOPARK_GPRS, FIORENTINI_HME_GPRS
                sr.Trace.Clear();
            }
            base.ApplyModule(sr);
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class UniTsSamgasCommandsFromMdmTnv : UniTsCommandsFromMdmTnv
    {
        public UniTsSamgasCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy)
        {
            //Nothing custom in constructor
        }

        /// <summary>
        /// Generates a list of DLMS request data objects for reading the Integrated Circuit Card ID (CCID).
        /// </summary>
        /// <remarks>This method creates a DLMS GET request targeting the Integrated Circuit Card ID
        /// (CCID) attribute.
        public override List<DlmsRequestData> CommandCCIDReading()
        {
            //La versione qui presente è inserita per TEXNOPARK e FIORENTINI_HM_ICON_GPRS che non seguono la catena di derivazione
            //della UNITS-12 e -13, ma hanno comunque la ICCID.
            if (currentStrategy is DlmsUniTspp4SamgasStrategyTnv FiorentiniGprsStrategy && FiorentiniGprsStrategy.EnableICCID)
            {
                List<DlmsRequestData> Requests = new List<DlmsRequestData>();
                DataParametersBuilder dpb = new DataParametersBuilder();
                Requests.Add(new DlmsGetRequestData(FiorentiniGprsStrategy.ObisICCID, DlmsAttributeId.Attr2, dpb.Lista));
                return Requests;
            }

            throw new InvalidOperationException("Set ICCID_READING not allowed for this type of device. It is just for HM_ICON_GPRS and TEXNOPARX (based on firmware version)");
        }

        protected override void BuildParameterForPdrSet(DataParametersBuilder dpb, string sPDRcode)
        {
            if (currentStrategy.DeviceFirmwareVersion.IsAtLeast(3))
                dpb.AddVisibleString(sPDRcode.ReplaceNonAsciiWith("-"));
            else
                dpb.AddOctetString(sPDRcode.GetAsciiBytes("-"));
        }

        public override List<DlmsRequestData> CommandDisconnectControl(PreProtected_DisconnectControl mcr)
        {
            List<DlmsRequestData> Result;
            if (currentStrategy.DeviceFirmwareVersion.IsAtLeast(3))  //Le nuove versioni sono maggiormente aderenti alla norma
            {
                return base.CommandDisconnectControl(mcr);
            }

            if (mcr.Operation == "CAP")
            {
                //Il FIORENTINI non ammette la schedulazione di più comandi, solo l'ultimo ha efficacia (almeno così sembra da UNA prova fatta)
                if (mcr.ActivationDate > DateTime.Now)   //TODO:capire bene il riferimento di ActivationDate (dovrebbe esseere remoto) quindi convertirlo in UTC e poi confrontare con UtcNow
                {
                    LoggerManager.Warn("Id {0} - CAP command with Activation Date in the future is not implemented in FIORENTINI", mcr.IDTLT);
                    return new List<DlmsRequestData>();
                }
                mcr.Operation = "CC";
                Result = base.CommandDisconnectControl(mcr);
                mcr.Operation = "AR";
                Result.AddRange(base.CommandDisconnectControl(mcr));
            }
            else
                Result = base.CommandDisconnectControl(mcr);
            return Result;
        }

        protected override DataParametersBuilder composeAutoConnectParametersList(CallingWindow[] cwArray)
        {
            DataParametersBuilder listaParametri = new DataParametersBuilder();
            listaParametri.OpenArray();
            int size = cwArray.Length;
            if (size > 4)
                LoggerManager.Warn("Too many autoconnect windows, keeping only the first 4");
            for (int i = 0; i < size && i < 4; i++)
                FillCallingWindowParamList(listaParametri, cwArray[i]);
            for (int i = size; i < 4; i++)
                FillUnusedWindowParamList(listaParametri, i);
            listaParametri.CloseArray();
            return listaParametri;
        }

        /// <summary>
        /// Preparazione valori per una finestra 'dummy' da inserire secondo le indicazioni del costruttore (mail: Roberto Dossena lunedì 23/05/2016 14:31)
        /// </summary>
        /// <param name="n">Indice per diffeenziare le finestre</param>
        /// <returns>Struttura riempita come da indicazioni</returns>
        private void FillUnusedWindowParamList(DataParametersBuilder listaParametri, int n)
        {
            string tmp = (n % 24).ToString("X2");
            listaParametri.OpenStructure();
            listaParametri.AddOctetString("07DF010104" + tmp + "0000008000FF");
            listaParametri.AddOctetString("07DF010104" + tmp + "0500008000FF");
            listaParametri.CloseStructure();
        }

        protected override void NullifyAuthenticationCredentials(DataParametersBuilder data) // Ovveride per Username e Password con lunghezza 0
        {
            data.OpenStructure();
            data.AddOctetString(string.Empty);
            data.AddOctetString(string.Empty);
            data.CloseStructure();
        }
    }
}
