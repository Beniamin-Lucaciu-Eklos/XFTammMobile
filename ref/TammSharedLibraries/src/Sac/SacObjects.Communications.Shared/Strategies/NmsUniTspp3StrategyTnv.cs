using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using static SACObjects.Communications.Protocols.DlmsProtocolTnv;

namespace SACObjects.Communications.Strategies
{
    public class NmsUniTspp3StrategyTnv : DlmsUnitsStrategyTnv, IEnrollManager
    {

        /// <summary>
        /// Abilita la funzionalità di blacklist
        /// </summary>
        public static bool EnableBlacklistFeature =
            bool.TryParse(ConfigurationManager.AppSettings["EnableBlacklistFeature"], out bool result) && result;


        protected const int MISSING_DAYS_TO_EXCLUSION = 70;

        protected PeriodicUpdate TimeToRequestFor;
        public int DetectionsCleared;

        const int BLACKLISTBATCHSIZE = 100; //To be defined

        #region Opzioni

        protected class BroadcastOptions
        {
            public bool PAD_ARRAY_ELEMENT_TO_MAX = false;                           //Ma chi lo usa?!!?!?
            public int PDU_PER_ENTRY_IN_BROADCAST_COMMAND_QUEUE = 100;              //Per la norma del 2014 è 100
            public int MAX_NUMBER_OF_BROADCAST_PDU_PER_SESSION = 99999;             //Usato spesso in debug
            public int MAX_NUMBER_OF_ELEMENTS_PER_SET = -1;                         //Il -1 implica un calcolo in funzione della Max PDU size
        }
        protected BroadcastOptions Broadcast_Options;

        //Nelle FAQ il TTL è diventata una scadenza anziché una durata
        protected bool Option_CommandExpirationTimeInsteadOfTimeToLive;

        //Alcuni dispositivi non implementano la Set a blocchi ed altri vanno in Timeout. Vista la possibilità di
        //arruolare a gruppi, gli arruolamenti di massa vengono spezzati in gruppi di questo massimo numero:
        protected int SINGLE_ENROLLMENT_REQUEST_SIZE;

        //Alcuni dispositivi non consentono l'accesso selettivo alle Detections
        protected virtual bool SelectiveAccessToDetection { get { return true; } }

        protected virtual UInt32 BlackListCapacity(UInt32 WhiteList) => WhiteList * 2;

        #endregion

        public NmsUniTspp3StrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands, INmsNetworkManager networkManager = null)
            : base(protocol, anagrafica, commands)
        {
            //Inizializzazione informazioni specifiche --------------------------------------------------------------
            base.BaseDataMan = new NmsDlmsUniTsDataManagerTnv(TimeZoneHelper.OFG_STANDARD_GAS, (TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DST != DSTValue.Disabled);
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
            PresetContext = new DlmsContextInfo() { NegotiatedMaxPduSize = 65536, ConformanceBit_BlockTransferWithGet = true };
            base.ManSecLvl = ManagementSecurityLevel.Pre_established;
            GestoreClock = new ClockHandlerUnixTnv(this);
            protocol.InactivityTimeouts.WaitingBody = TimeSpan.FromSeconds(10);    //Potrebbero arrivare pacchetti molto voluminosi e forse il timeout standard di 5 secondi è troppo stretto.
            base.MaxNumberOfMessagesPerDownloadSession = 2500;
            TimeToRequestFor = PeriodicUpdate.None;
            SINGLE_ENROLLMENT_REQUEST_SIZE = 250;    //500 Olivetti aveva difficoltà con un numero così grande
            Option_CommandExpirationTimeInsteadOfTimeToLive = false;
            dlmsProtocolTnv.InvokeIdCheck = true;
            //SelectiveAccessToDetection = true;
            DetectionsCleared = 0;
            Broadcast_Options = new BroadcastOptions();

            // Usa il networkManager fornito o crea un'istanza predefinita
            manager = networkManager ?? SacApplication.Current.CreateNmsNetworkManager(this, ((MeasureStorageDataManager)BaseDataMan).BaseTime);


        }

        protected override UInt32? FrameCounterReadLocal()
        {
            return null;
        }

        protected INmsNetworkManager manager;

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            //LoggerManager.Info("Start method");
            //Start strategia ---------------------------------------------------------------------------------------
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.Concentrator);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;

            sr.InternalInfo.Network = new NetworkInfo();
            sr.Bookmark = BookMarks.Login;
            try
            {
                sr.CommunicationResult = AssociateForManagement();
                if (sr.CommunicationResult != MeterCommunicationResult.OK_OK)
                    return sr;
                PrepareStartingInfo(communicationMode, sr);
                //----------------------------------------------------
                ManageGW(sr);                                         //Gestione del Concentratore

                Network_Read(sr);                                     //LETTURE
                ManageGdM_Read(sr);                                   //Fase di lettura per dar tempo all'algoritmo di procedere
                //SCRITTURE
                Network_Apply(sr);                                    //Gestione arruolamenti
                ManageGdM_Apply(sr);                                  //Fase di scrittura con i nuovi arruolamenti
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {IDTLT} - Exception {ex.Message}", ex);
                //Preferisco non rilanciare l'eccezione per dar modo al SessionManager di loggare eventuali risultati
                if (sr.CommunicationResult == MeterCommunicationResult.OK_OK)
                {
                    sr.CommunicationResult = (executeResult != MeterCommunicationResult.OK_OK) ? executeResult : MeterCommunicationResult.NOK_HostNotResponding; //quale altro result assegnare?
                }
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error("ID {0} - Strategy terminated for {1}", anagrafica.IDTLT, executeResult);
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        /// <summary>
        /// Esecuzione del PostProcessing e costruzione della struttura dati riepilogativa del NetworkManager
        /// </summary>
        /// <param name="sr">StrategyResult temporanea prodotta dalla Execute</param>
        /// <returns>La struttura dati tipica del Network</returns>
        public static NetworkCommunication[] ExtractNetworkResult(IStrategyResult sr)
        {
            //NetworkResult_169 nr = new NetworkResult_169();

            //nr.KPDR = sr.IDTLT;
            //nr.CommunicationStartTime = sr.CommunicationStartTime;
            //nr.CommunicationEndTime = sr.CommunicationEndTime;
            //nr.CommunicationResult = sr.CommunicationResult;
            //nr.Avvistamenti = sr.InternalInfo.Network.Avvistamenti;
            //nr.PushedDataQueue = sr.InternalInfo.Network.ComunicazioniGdM;
            //nr.CommandsResponses = sr.InternalInfo.Network.EsitiComandiGdM;

            List<NetworkCommunication> result = new List<NetworkCommunication>();

            List<PushMessage> x = new List<PushMessage>();
            if (sr.InternalInfo.Network.ComunicazioniGdM != null)
                x.AddRange(sr.InternalInfo.Network.ComunicazioniGdM);
            if (sr.InternalInfo.Network.EsitiComandiGdM != null)
                x.AddRange(sr.InternalInfo.Network.EsitiComandiGdM.Cast<PushMessage>());
            foreach (var item in x.GroupBy(t => t.IDTLT))
            {
                NetworkCommunication tmp = new NetworkCommunication();
                tmp.Esito = MeterCommunicationResult.OK_OK;
                tmp.InfoData.AddRange(item.OrderBy(t => t.UtcTimestamp));
                result.Add(tmp);
            }
            return result.ToArray();
        }

        #region Gateway ===================================================================

        /// <summary>
        /// FUnzione di Test provvisoria per provare i comandi sul GW reale
        /// </summary>
        private void Test(IStrategyResult sr)
        {
            object black_list;
            LoggerManager.Debug($"Id {sr.IDTLT} - Reading the Black list entries_in_use");
            AskValue(DlmsObjectId.BlackList, DlmsAttributeId.Attr7, out black_list);

            LoggerManager.Debug($"Id {sr.IDTLT} - Reading the Black list profile_entries");
            AskValue(DlmsObjectId.BlackList, DlmsAttributeId.Attr8, out black_list);

            LoggerManager.Debug($"Id {sr.IDTLT} - Reading the White list profile_entries");
            AskValue(DlmsObjectId.WhiteList, DlmsAttributeId.Attr8, out black_list);
        }

        private void ManageGW(IStrategyResult sr)
        {
            LoggerManager.Debug("Id {0} - Begin of GW management", sr.IDTLT);
            sr.Bookmark = BookMarks.Clock;
            GestoreClock.AdjustClock(sr, ClockHandler.AdjustPolicy.IfNeeded, false); //Il RoundTripTime dovrebbe essere compensato dal GW, sarà così? qui comunque lo disabilito lato SAC
            bool someDataCollected = false;
            TimeToRequestFor = AskForPeriodicData(sr, ref someDataCollected);
            if (RequiredInfoAvailable(sr))
            {
                AskSingleEventLog(sr);  //TODO Simone
                SendCommands(sr, new UniTsGWCommandsFromMdmTnv(this));
                //Test(sr);
            }
            else
                LoggerManager.Warn($"{sr.IDTLT} - Event collection and commands skipped for Unknown Firmware Version");

            LoggerManager.Debug($"Id {sr.IDTLT} - End of GW management");
        }


        #region BlackList
        public List<DlmsRequestData> Command_BlackList(string operation, string tkt, out string ErrorMessage)
        {
            //operation può avere solo questi valori:
            //"I" (Inserimento)
            //"S" (Cancellazione selettiva)
            //"C" (Cancellazione totale)

            if (!EnableBlacklistFeature)
            {
                ErrorMessage = "Blacklist feature is disabled in the configuration.";
                return null;
            }

            if (string.IsNullOrEmpty(operation))
            {
                ErrorMessage = "Operation not specified";
                return null;
            }

            //Forza la rilettura della blackList. Il comando potrebbe fallire e quindi non essere necessario ma
            //meglio farlo una volta in più che una in meno
            manager.ForceBlackListRead = true;

            switch (operation)
            {
                case "I":
                    return CommandInsertBlackList(tkt, out ErrorMessage);
                case "S":
                    return CommandSelectiveResetBlackList(tkt, out ErrorMessage);
                case "C":
                    return CommandResetBlackList(out ErrorMessage);
                default:
                    ErrorMessage = $"Operation {operation} not supported";
                    return null;
            }


        }
        public List<DlmsRequestData> CommandInsertBlackList(string tkt, out string ErrorMessage)
        {
            //Lettura dalla tabella BLACKLIST di tutti i device da inserire in black list
            IEnumerable<string> deviceList = manager.GetBlackList(tkt);
            if (deviceList == null || !deviceList.Any())
            {
                LoggerManager.Debug($"ID {IDTLT} - No devices to insert in the Black List");
                ErrorMessage = "No devices to insert in the Black List";
                return null;
            }
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();

            //Controllo che non si sfori il numero massimo di device da inserire in black list
            //Questo controllo è necessario per l'Urmet mentre potrebbe non essere necessario per gli altri concentratori.
            //Però in questo modo la lista rimane sotto il controllo dell'operatore che potrà scegliere quali device eliminare
            //mentre se ci si affida al meccanismo FIFO della blacklist non si ha il controllo.

            object black_list;
            LoggerManager.Debug($"Id {IDTLT} - Reading the Black list entries_in_use");
            AskValue(DlmsObjectId.BlackList, DlmsAttributeId.Attr7, out black_list);

            UInt32 entries_in_use = (UInt32)black_list; //Sarebbe un double long unsigned
            int totalDevice = deviceList.Count() + (int)entries_in_use;

            object white_list;
            LoggerManager.Debug($"Id {IDTLT} - Reading the White list profile_entries");
            AskValue(DlmsObjectId.WhiteList, DlmsAttributeId.Attr8, out white_list);

            UInt32 WhiteListCapacity = (UInt32)white_list;

            LoggerManager.Info($"Id {IDTLT} - The real White list profile_entries is {WhiteListCapacity}");

            if (totalDevice > BlackListCapacity(WhiteListCapacity))
            {
                LoggerManager.Error($"ID {IDTLT} - The number of devices to insert in the Black List ({totalDevice}) exceeds the maximum capacity ({BlackListCapacity(WhiteListCapacity)})");
                ErrorMessage = $"The number of devices to insert in the Black List ({totalDevice}) exceeds the maximum capacity ({BlackListCapacity(WhiteListCapacity)})";
                return null;
            }

            // Divide in blocchi da BLACKLISTBATCHSIZE (100) 
            var deviceBatches = deviceList
                .Select((device, index) => new { device, index })
                .GroupBy(x => x.index / BLACKLISTBATCHSIZE, x => x.device);

            // Richiama InsertBlackListSingleCommand per ogni blocco
            foreach (var batch in deviceBatches)
            {
                lRequests.Add(InsertBlackListSingleCommand(batch));
            }
            ErrorMessage = null;
            return lRequests;

        }

        private DlmsRequestData InsertBlackListSingleCommand(IEnumerable<string> deviceList)
        {
            DataParametersBuilder builder = new();
            builder.OpenArray();
            foreach (string item in deviceList)
            {
                builder.AddOctetString(item);                         //formattato come PM1 Peer MAC Address
            }
            builder.CloseArray();
            return new DlmsSetRequestData(DlmsObjectId.Black_Listed_Devices, DlmsAttributeId.Attr2, builder.Lista);

        }

        public List<DlmsRequestData> CommandSelectiveResetBlackList(string tkt, out string ErrorMessage)
        {
            //Lettura dalla tabella BLACKLIST di tutti i device da cancellare dalla black list
            IEnumerable<string> deviceList = manager.GetBlackList(tkt);
            if (deviceList == null || !deviceList.Any())
            {
                LoggerManager.Debug($"ID {IDTLT} - No devices to cancel from the Black List");
                ErrorMessage = "No devices to cancel from the Black List";
                return null;
            }
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();


            // La selective cancellation viene eseguita per un device alla volta
            foreach (var SysT in deviceList)
            {
                lRequests.Add(SelectiveReset(SysT));
            }
            ErrorMessage = null;
            return lRequests;
        }

        protected DlmsRequestData SelectiveReset(string SysT)
        {
            MacAddress st = new MacAddress(StringByteHelper.StringToByteArray(SysT));
            List<DlmsDataParameter> selectiveReset = UniTsMacRangeDescriptor(st, st);
            return new DlmsActionRequestData(DlmsObjectId.BlackList, DlmsMethodId.MethodMeno3, selectiveReset);
        }


        public List<DlmsRequestData> CommandResetBlackList(out string ErrorMessage)
        {
            ErrorMessage = null;
            return new List<DlmsRequestData>()
            {
                new DlmsActionRequestData(DlmsObjectId.BlackList, DlmsMethodId.Method1, DataParametersBuilder.SingleElementList((byte)0))
            };
        }

        #endregion


        protected void AskSingleEventLog(IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Events;
            //Iseguenti due valori potrebbero essere passati come parametri
            LogSource src = LogSource.standard;
            DlmsObjectId logProfileId = DlmsObjectId.Event_Log_Std;

            UInt16 lastKnown = (UInt16)codeves.GetLastKnown(src);   //Get begin
            UInt16? cnt = GetEventEnd();                            //Get end
            if (cnt.HasValue)
            {
                List<MeterEvent> lme = ReadEvents(logProfileId, DlmsObjectId.EventCounter, ref lastKnown, cnt.Value);
                codeves.SetLastKnown(src, lastKnown);
                sr.Events.AddRange(lme);
                //Update begin if possible
            }
        }

        protected virtual UInt16? GetEventEnd()
        {
            object tmp;
            if (AskValue(DlmsObjectId.EventCounter, DlmsAttributeId.Attr2, out tmp))
                return (UInt16)tmp;
            return null;
        }

        #region Periodiche
        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica veloce (ogni PUPD giorni)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
        }
        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica lenta (ogni PUPP giorni)
        /// </summary>
        /// <param name="EntityToRead"></param>
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.ActiveFirmwareIdentifier0, DlmsAttributeId.Attr2));
        }

        #endregion

        #endregion

        #region Network ===================================================================

        void Network_Apply(IStrategyResult sr)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {IDTLT} - Network Management (phase 2) skipped for {executeResult}");
                return;
            }
            sr.Bookmark = BookMarks.Network_Write;
            LoggerManager.Debug($"ID {IDTLT} - Begin of network management (phase 2)");
            manager.Network_Apply();
            LoggerManager.Debug($"ID {IDTLT} - End of network management (phase 2)");
        }

        void Network_Read(IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Network_Read;
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                if ((DetectionsCleared & 1) != 0)
                    manager.SkipDetectionsRead(DetectionsList.NotEnrolled);
                if ((DetectionsCleared & 2) != 0)
                    manager.SkipDetectionsRead(DetectionsList.Enrolled);
                manager.Network_Read(anagrafica.IDTLT, anagrafica.CAPACITY, !SelectiveAccessToDetection || TimeToRequestFor.HasFlag(PeriodicUpdate.Informations));

                if (sr.ComunicInfo.informations == ComInfo.PeriodicDataRead.Done)
                { //Se è giorno di periodiche ma non ho letto tutte le liste, rischedulo le periodiche
                    if (!manager.AllDetectionsRead)
                        sr.ComunicInfo.informations = ComInfo.PeriodicDataRead.NotDone;
                }
                else if (manager.ForceBlackListRead && !manager.AllDetectionsRead)
                {
                    //Se c'è un comando che ha apportato variazioni alla black list ma non sono riuscito a rileggere tutte le liste
                    //devo programmare una periodica per la prossima comunicazione
                    sr.ComunicInfo.informations = ComInfo.PeriodicDataRead.Booked;
                }
            }
            else
                LoggerManager.Info($"ID {IDTLT} - Network Management (phase 1) skipped for {executeResult}");
        }

        /// <summary>
        /// Rimozione dalle liste del GW delle detection troppo vecchie
        /// </summary>
        /// <param name="Detections">Lista delle detection che viene ripulita</param>
        /// <returns>Richieste di disarruolamento per gli eventuali GdM che fossero stati arruolati</returns>
        bool IEnrollManager.RemoveDetection(MacAddress mID, FSAType FSA)
        {
            List<DlmsDataParameter> selectiveReset = UniTsMacRangeDescriptor(mID, mID);
            DlmsObjectId list_to_clean = (FSA == FSAType.Enrolled) ? DlmsObjectId.DetectedListEnrolled : DlmsObjectId.DetectedListNotEnrolled;
            DlmsReceivedData ReceivedData = MethodInvoke(list_to_clean, DlmsMethodId.MethodMeno3, selectiveReset);
            return ReceivedData.DlmsResult == DlmsResult.Success;
        }

        public virtual List<IStatusCommand> CheckEnrollmentFailure(List<INetworkDetections> newDetections) //Interfaccia IEnrollManager
        {
            return new List<IStatusCommand>();
        }

        /// <summary>
        /// rimozione dalla White List di alcuni MacAddress
        /// </summary>
        /// <param name="elencoDismissioni">Lista dei comandi da applicare per la dismissione di GdM</param>
        /// <returns>Indicatore di completo successo</returns>
        public List<IStatusCommand> DismissRequest(List<MacAddress> meters_to_dismiss) //Interfaccia IEnrollManager
        {
            if (!meters_to_dismiss.Any())
                return new List<IStatusCommand>();

            List<IStatusCommand> result = new List<IStatusCommand>(meters_to_dismiss.Count);
            DateTime timestamp = DateTime.Now;
            LoggerManager.Info("ID {0} - Sending commands to dismiss {1} Gdm", anagrafica.IDTLT, meters_to_dismiss.Count);
            foreach (MacAddress meter in meters_to_dismiss)
            {
                LoggerManager.Debug("ID {0} - Dismissing GdM {1}", anagrafica.IDTLT, meter.AsIDTLT);
                List<DlmsDataParameter> selectiveReset = UniTsMacRangeDescriptor(meter, meter);

                IStatusCommand comando = SacApplication.Current.CreateStatusCommand();

                comando.CNCID = anagrafica.IDTLT;
                comando.DTC = timestamp;
                comando.FSA = FSAType.Visible;
                comando.mID = meter;
                comando.Success = (MethodInvoke(DlmsObjectId.WhiteList, DlmsMethodId.MethodMeno3, selectiveReset).DlmsResult == DlmsResult.Success);
                result.Add(comando);
            }
            return result;
        }

        /// <summary>
        /// Descrittore per il reset selettivo come (forse) inteso da UNI-TS
        /// </summary>
        /// <param name="MacAddress">Indirizzo MAC del GdM</param>
        /// <returns>Lista di paramteri DLMS</returns>
        protected List<DlmsDataParameter> UniTsMacRangeDescriptor(MacAddress MacAddress1, MacAddress MacAddress2)
        {
            DataParametersBuilder builder = new DataParametersBuilder();
            builder.OpenStructure();
            builder.OpenStructure();
            builder.AddLongUnsigned(43);                //Classe
            builder.AddOctetString("0001190200FF");     //ObisCode
            builder.AddInteger(2);                      //Attributo                    
            builder.AddLongUnsigned(0);                 //Data Index
            builder.CloseStructure();
            builder.AddOctetString(MacAddress1.Indirizzo);
            builder.AddOctetString(MacAddress2.Indirizzo);
            builder.OpenArray();
            builder.CloseArray();
            builder.CloseStructure();
            return builder.Lista;
        }
        protected List<DlmsDataParameter> UniTsUnixTimeRangeDescriptor(UInt32 startTime, UInt32 endTime)
        {
            DataParametersBuilder builder = new DataParametersBuilder();
            builder.OpenStructure();
            builder.OpenStructure();
            builder.AddLongUnsigned(1);                //Classe
            builder.AddOctetString("0000010100FF");     //ObisCode
            builder.AddInteger(2);                      //Attributo                    
            builder.AddLongUnsigned(0);                 //Data Index
            builder.CloseStructure();
            builder.AddDoubleLongUnsigned(startTime);
            builder.AddDoubleLongUnsigned(endTime);
            builder.OpenArray();
            builder.CloseArray();
            builder.CloseStructure();
            return builder.Lista;
        }


        const UInt16 PHYSICAL_CHANNEL_INFORMATION_PLAN = 0;
        const byte PHY_TRANSMITTING_ERPOWER = 63;
        protected const byte WHITE_LIST_CONTROL_INFORMATION_DEFAULT = 0;
        protected const byte LIGHT_SYNC_ENABLED = 1;
        protected const byte NO_GAS_SERVICE = 0x80;

        /// <summary>
        /// Inserimento in White List (tramite 'White Listed Devices') dei dispositivi da arruolare. Se gli inserimenti sono tanti vengono effettuate richieste multiple
        /// </summary>
        /// <param name="lac">Lista dei comandi</param>
        /// <returns>Indicatore di successo</returns>
        List<IStatusCommand> IEnrollManager.EnrollRequest(List<MacAddress> meter_to_eroll)
        {
            List<IStatusCommand> result = new List<IStatusCommand>(meter_to_eroll.Count);
            if (!meter_to_eroll.Any())
                return result;

            for (int i = 0; i < meter_to_eroll.Count; i += SINGLE_ENROLLMENT_REQUEST_SIZE)
            {
                IEnumerable<MacAddress> part = meter_to_eroll.Skip(i).Take(SINGLE_ENROLLMENT_REQUEST_SIZE);
                LoggerManager.Debug("ID {0} - Enrolling {1} devices starting from {2}", anagrafica.IDTLT, part.Count(), i);
                if (!EnrollPartRequest(part, result))
                    break;
            }
            return result;
        }

        protected DlmsResult Enrollment_Result;
        protected bool EnrollPartRequest(IEnumerable<MacAddress> meter_to_enroll, List<IStatusCommand> commands)
        {
            DataParametersBuilder builder = new DataParametersBuilder();
            builder.OpenArray();
            foreach (MacAddress item in meter_to_enroll)
            {
                builder.OpenStructure();
                builder.AddOctetString(item.Indirizzo);                         //formattato come PM1 Peer MAC Address
                builder.AddUnsigned(PHY_TRANSMITTING_ERPOWER);                  //formattato come PhyTransmittingERPower
                builder.AddLongUnsigned(PHYSICAL_CHANNEL_INFORMATION_PLAN);     //formattato come Physical Channel Information Plan
                builder.AddUnsigned(Build_WhiteListControlInformation(item));   //formattato come White List Control Information
                builder.CloseStructure();
            }
            builder.CloseArray();

            Enrollment_Result = SendSetRequest(DlmsObjectId.White_Listed_Devices, DlmsAttributeId.Attr2, builder.Lista);

            DateTime timestamp = DateTime.Now;
            foreach (MacAddress item in meter_to_enroll)
            {
                IStatusCommand comando = SacApplication.Current.CreateStatusCommand();

                comando.mID = item;
                comando.FSA = FSAType.Enrolled;
                comando.DTC = timestamp;
                comando.Success = Enrollment_Result == DlmsResult.Success;

                commands.Add(comando);
            }

            return (Enrollment_Result == DlmsResult.Success);
        }

        protected virtual byte Build_WhiteListControlInformation(MacAddress mac)
        {
            if (mac.Indirizzo[7] == 0x03) //Servizio Gas
                return WHITE_LIST_CONTROL_INFORMATION_DEFAULT;
            else
                return NO_GAS_SERVICE;
        }

        List<INetworkDetections> IEnrollManager.ImportDetections(FSAType DetectionType, UInt32? lowLimit, UInt32? uppLimit, out bool Completeread)
        {
            DlmsObjectId ObjId;
            switch (DetectionType)
            {
                case FSAType.Enrolled:
                    ObjId = DlmsObjectId.DetectedListEnrolled;
                    break;
                case FSAType.Visible:
                    ObjId = DlmsObjectId.DetectedListNotEnrolled;
                    break;
                case FSAType.BlackListed:
                    ObjId = DlmsObjectId.BlackList;
                    break;
                //Lanciamo un'eccezione?
                default:
                    ObjId = DlmsObjectId.DetectedListNotEnrolled;
                    break;
            }
            return ImportDetections(ObjId, DetectionType, lowLimit, uppLimit, out Completeread);
        }

        //Virtualizzato per permettere la gestione 'fuori norma' del Metergate
        protected virtual List<INetworkDetections> ImportDetections(DlmsObjectId ObjId, FSAType DetectionType, UInt32? lowLimit, UInt32? uppLimit, out bool CompleteRead)
        {
            bool partial_read = lowLimit.HasValue && uppLimit.HasValue;
            object Obj;
            List<INetworkDetections> Detections;
            LoggerManager.Debug("ID {0} - Read the '{1}'", anagrafica.IDTLT, ObjId);

            bool result = partial_read ?
                AskValue(ObjId, DlmsObjectId.UNIXtime, DlmsAttributeId.Attr2, lowLimit, uppLimit, out Obj) :
                AskValue(ObjId, DlmsAttributeId.Attr2, out Obj);

            if (result)
            {
                Detections = NmsDlmsUniTsDataManagerTnv.ExtractDetectionsList(Obj, DetectionType);

                //Conversione di orario da UTC a Remote time come da standard del DB
                foreach (INetworkDetections SingleDetection in Detections)
                {
                    SingleDetection.FirstDetection = dlmsBaseDataManagerTnv.BaseTime.ConvertUTCToRemoteTime(SingleDetection.FirstDetection);
                    SingleDetection.LastDetection = dlmsBaseDataManagerTnv.BaseTime.ConvertUTCToRemoteTime(SingleDetection.LastDetection);
                    SingleDetection.cID = anagrafica.IDTLT;
                }
                LoggerManager.Debug("ID {0} - Received a '{1}' of {2} element(s)", anagrafica.IDTLT, ObjId, Detections.Count);
                CompleteRead = !partial_read;
            }
            else if (partial_read)
            {
                LoggerManager.Debug("ID {0} - Partial read of '{1}' failed", anagrafica.IDTLT, ObjId);
                Detections = new List<INetworkDetections>();
                CompleteRead = false;
            }
            else
            {
                LoggerManager.Debug("ID {0} - Complete read of '{1}' failed: resuming old ones", anagrafica.IDTLT, ObjId);

                INmsEnroller nmsEnroller = SacApplication.Current.GetNmsEnroller();

                Detections = nmsEnroller.GetGw(anagrafica.IDTLT)
                                .DetectionList
                                .Where(t => t.FSAC == DetectionType)
                                .ToList();
                CompleteRead = false;
            }
            return Detections;
        }
        #endregion

        #region Broadcast =================================================================

        public StatoComando LoadTransfer(BroadcastInfoFirmware info)
        {
            StatoComando? Result = ExecuteTransfer(info);
            if (Result.HasValue)
            {
                switch (Result.Value)
                {
                    case StatoComando.Ko:
                        SignalBroadcastFail(IDTLT, PerformingCommand.Value, "FW load failed");  //Oppure anagrafica.IDTLT?
                        break;
                    case StatoComando.Ok:
                        SignalBroadcastSuccess(PerformingCommand.Value);
                        break;
                    case StatoComando.InProgress:
                        SignalBroadcastProgress(PerformingCommand.Value, info.ARGS);
                        break;
                    case StatoComando.Pending:
                    case StatoComando.Canceled:
                    case StatoComando.Timeout:
                    case StatoComando.Waiting:
                    default:
                        LoggerManager.Warn($"ID {IDTLT} - Come mai queso stato??? {Result.Value}");
                        break;
                }
                return Result.Value;
            }
            return StatoComando.InProgress;
        }

        private void SignalBroadcastFail(string cncid, Guid tkt, string failure_reason)
        {
            //Segnalazione di KO del comando del GW
            IComandiDB comandiDB = SacApplication.Current.GetComandiDB();

            comandiDB.UpdateStatoComandi(new List<string>() { tkt.ToString() }, DateTime.Now, null, StatoComando.Ko, StatoComando.Ko, failure_reason);
            //Segnalazione di KO del comando CMD (non dei CMDD) dei GdM
            comandiDB.AbortBroadcastFrom(cncid);
        }
        private void SignalBroadcastSuccess(Guid tkt)
        {
            //Segnalazione di OK del comando del GW
            IComandiDB comandiDB = SacApplication.Current.GetComandiDB();

            comandiDB.UpdateStatoComandi(new List<string>() { tkt.ToString() }, DateTime.Now, null, StatoComando.Ok, StatoComando.Ok, null);
            LoggerManager.Debug("ID {0} - Broadcast ended");
        }

        private void SignalBroadcastProgress(Guid tkt, string args)
        {
            IComandiDB comandiDB = SacApplication.Current.GetComandiDB();

            if (!comandiDB.UpdateArgsCMDD(tkt.ToString(), args, DateTime.Now))
                LoggerManager.Warn($"Id {IDTLT} - Failed to report in CMDD the process progress");  //Andrebbe interrotto tutto il processo?
        }

        public StatoComando? ExecuteTransfer(BroadcastInfoFirmware info)
        {
            DateTime AdessoUtc = DateTime.UtcNow;
            if (cmdQueue == CommandQueue.Inbox)
            {
                if (info.UtcBroadcastBegin <= AdessoUtc)
                {
                    LoggerManager.Warn($"ID {IDTLT} - Too late for broadcast setup");
                    ImageTransferProgress = new DownloadProgress("Br: T.Late");
                    return StatoComando.Ko;
                }
                //set Maintenance Window
                PreProtected_MaintenanceWindow ppMaintWin = new PreProtected_MaintenanceWindow()
                {
                    ChannelAccessInfo = info.ChannelAccessInfo,
                    StartTimeUnix = info.StartTimeUnix,
                    Resolution = info.ResolutionMs,
                    NumberOfFramesInWindow = info.NumberOfFramesInWindow,
                    NumberOfFramesInDrift = info.NumberOfFramesInDrift,
                    NumberOfRepeat = info.Repeat,
                    WindowStartTimes = info.Offsets,
                    TimeBetweenRepeat = info.TimeBeetweenRepeat,
                    RepeaterOffsetTime = 0,
                    SoftAddress = new byte[] { 0, 0, 0, 0, 0, 0 }
                };
                ppMaintWin.IDTLT = anagrafica.IDTLT;
                ppMaintWin.TipoComando = TipoComando.PreProtetto;
                //TODO Simone Prevederre casi per il retry
                DlmsResult esito = SendSetRequest(DlmsObjectId.MaintenanceWindow, DlmsAttributeId.Attr2, MaintenanceWindowParametersBuilder(ppMaintWin).Lista);
                if (esito != DlmsResult.Success)
                    return StatoComando.Ko;
            }
            if (info.UtcBroadcastEnd <= AdessoUtc)
            {
                if (info.Delivered_Frames >= info.Total_Frames)
                {
                    LoggerManager.Info($"ID {IDTLT} - FW Broadcast load completed");
                    ImageTransferProgress = new DownloadProgress("Br: compl");
                    return StatoComando.Ok;
                }
                else
                {
                    LoggerManager.Info($"Id {IDTLT} - FW Broadcast load failed to complete: {info.Total_Frames - info.Delivered_Frames} packets not delivered to GW");
                    ImageTransferProgress = new DownloadProgress("Br: fail");
                    return StatoComando.Ko;
                }
            }
            //Calcolo apertura finestra di carico
            //Finestra di trasmissione (0 based)
            int Wt = (int)((AdessoUtc - info.UtcBroadcastBegin - TimeSpan.FromSeconds(info.Offsets[0])).Ticks / TimeSpan.FromMinutes(info.TimeBeetweenRepeat).Ticks);
            if (Wt < 0)
                Wt = 0;
            //Finestra di consegna (0 based)
            int Wl = Wt / info.LoadRate;
            //La finestra di carico è aperta:
            //dalla fine della ultima trasmissione della finestra di consegna precedente
            //all'inizio della prima trasmissione della finestra di consegna corrente

            DateTime next_opening = info.UtcBroadcastBegin + TimeSpan.FromTicks((Wl * info.LoadRate - 1) * TimeSpan.FromMinutes(info.TimeBeetweenRepeat).Ticks) + info.EndOWindowTransmissionTimestamp;
            DateTime next_closing = info.UtcBroadcastBegin + TimeSpan.FromTicks((Wl * info.LoadRate) * TimeSpan.FromMinutes(info.TimeBeetweenRepeat).Ticks) + TimeSpan.FromSeconds(info.Offsets[0]);
            if ((AdessoUtc > next_opening && AdessoUtc < next_closing) || AdessoUtc < info.UtcBroadcastBegin + TimeSpan.FromSeconds(info.Offsets[0]))
            {
                //Se la finestra precedente non era completa è inutile proseguire
                if (info.Delivered_Frames < info.LoadSize * Wl)
                {
                    LoggerManager.Warn($"ID {IDTLT} - Firmware chunk {Wl} not loaded");
                    ImageTransferProgress = new DownloadProgress("Br: fail");
                    return StatoComando.Ko;
                }
                if ((info.Delivered_Frames == info.LoadSize * Wl) && !ClearBroadcastCommandQueueBuffer())
                    return StatoComando.Ko;

                int missing_frames = Math.Min(info.LoadSize * (Wl + 1), info.Total_Frames) - info.Delivered_Frames;
                LoggerManager.Info($"ID {IDTLT} - PDU broadcast delivered {info.Delivered_Frames} [{info.Delivered_Frames / (double)info.LoadSize:P}]: starting refilling process");

                if (missing_frames > 0)
                {
                    int PDU_transeferred = RefillBroadcastCommand(info.FirmwareId, info.Disco, missing_frames, info.Delivered_Frames);
                    if (PDU_transeferred > 0)
                    {
                        info.Delivered_Frames += PDU_transeferred;
                        missing_frames = Math.Min(info.LoadSize * (Wl + 1), info.Total_Frames) - info.Delivered_Frames;
                        LoggerManager.Info($"ID {IDTLT} - PDU broadcast delivered {info.Delivered_Frames}, window ready at {(double)(info.LoadSize - missing_frames) / (double)info.LoadSize:P}: refill process stopped");
                        ImageTransferProgress = new DownloadProgress("R:" + ((double)(info.LoadSize - missing_frames) / (double)info.LoadSize).ToString("P2"));
                        return StatoComando.InProgress;
                    }
                }
                LoggerManager.Debug($"Id {IDTLT} - Load window {Wl} is open and broadcast PDU have been delivered [{info.Delivered_Frames}], waiting next load window");
            }
            else
            {
                //Verifica eventuale fallimento
                if (info.Delivered_Frames < Wl * info.LoadSize)
                {
                    LoggerManager.Warn($"ID {IDTLT} - Firmware chunk not loaded for window {Wl}");
                    ImageTransferProgress = new DownloadProgress("Br: fail");
                    return StatoComando.Ko;
                }
                LoggerManager.Debug("Id {0} - Broadcast is running", anagrafica.IDTLT);

            }

            ImageTransferProgress = new DownloadProgress("Br running");
            return null;
        }

        protected DataParametersBuilder MaintenanceWindowParametersBuilder(PreProtected_MaintenanceWindow ppMaintWin)
        {
            int number_of_transmission_window = ppMaintWin.WindowStartTimes.Length;
            if (number_of_transmission_window > 4)
                throw new TimeoutException($"Superato il massimo numero di finestre di trasmissione in una finestra di manutenzione {number_of_transmission_window} invece di 4 ");

            DataParametersBuilder MaintenanceWindowsParameters = new DataParametersBuilder();
            if (Option_MaintenanceWindow.WindowsArray)
                MaintenanceWindowsParameters.OpenArray();
            DlmsUnitsStrategyTnv.PrepareParametersForMaintenanceWindow(MaintenanceWindowsParameters, ppMaintWin, Option_MaintenanceWindow);
            if (Option_MaintenanceWindow.WindowsArray)
                MaintenanceWindowsParameters.CloseArray();
            return MaintenanceWindowsParameters;
        }

        protected int RefillBroadcastCommand(string FirmwareId, string Disco, int refill_frames, int beginning_frame_id)
        {
            //Disponibilità al refill
            LoggerManager.Debug("Id {0} - Refilling {1} packets for FW broadcast beginning from id:{2}", anagrafica.IDTLT, refill_frames, beginning_frame_id);

            IFirmwareDB firmwareDB = SacApplication.Current.GetFirmwareDB();

            List<byte[]> packets = firmwareDB.GetFirmwareBroadcastPackets(FirmwareId, Disco, beginning_frame_id, beginning_frame_id + (refill_frames - 1));
            if (packets == null)
            {
                LoggerManager.Error("Id {0} - No packets to send", anagrafica.IDTLT);
                return -1;
            }
            if (packets.Count != refill_frames)
            {
                LoggerManager.Error("Id {0} - Missing {1} packets between {2} and {3}", anagrafica.IDTLT, refill_frames - packets.Count, beginning_frame_id, beginning_frame_id + (refill_frames - 1));
                return -1;
            }
            int Result = FillBrodcastCommandQueueBuffer(packets, beginning_frame_id);
            LoggerManager.Info("Id {0} - Broadcast command Queue refilled with {1} new frames", anagrafica.IDTLT, Result);
            return Result;
        }

        protected virtual bool ClearBroadcastCommandQueueBuffer()
        {
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddInteger(0);
            DlmsReceivedData ReceivedData = MethodInvoke(DlmsObjectId.BroadcastCommandQueue, DlmsMethodId.Method1, dpb.Lista);
            if (ReceivedData.DlmsResult != DlmsResult.Success)
            {
                LoggerManager.Warn("ID {0} - Failed to clear broadcast command queue", anagrafica.IDTLT);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Inserimento della coda dei comandi broadcast
        /// </summary>
        /// <param name="packets">Lista di frames da inserire</param>
        /// <param name="beginning">Numero del primo frame della lista</param>
        /// <returns>Numero di frame effettivamente trasferiti al concentratore</returns>
        protected virtual int FillBrodcastCommandQueueBuffer(List<byte[]> packets, int beginningId)
        {
            //La PDU dovrebbe essere al max di 229 byte: arrotondo a 230 per tranquillità
            int full_array_per_send = (Broadcast_Options.MAX_NUMBER_OF_ELEMENTS_PER_SET > 0)
                ? Broadcast_Options.MAX_NUMBER_OF_ELEMENTS_PER_SET
                : dlmsProtocolTnv.ContextInfo.NegotiatedMaxPduSize / (Broadcast_Options.PDU_PER_ENTRY_IN_BROADCAST_COMMAND_QUEUE * 230);
            int pdu_per_send = full_array_per_send * Broadcast_Options.PDU_PER_ENTRY_IN_BROADCAST_COMMAND_QUEUE;
            int result = 0;
            //Per default ne mando 100+100 alla volta
            for (int i = 0; i < packets.Count; i += pdu_per_send)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Sending {pdu_per_send} PDU beginning from ID {beginningId + i}");
                int esito = AppendBroadcastCommandQueueElement(packets.Skip(i).Take(pdu_per_send), beginningId + i);
                if (esito == 0)
                    break;
                result += esito;
                if (result >= Broadcast_Options.MAX_NUMBER_OF_BROADCAST_PDU_PER_SESSION)
                    break;
            }
            return result;
        }

        protected int AppendBroadcastCommandQueueElement(IEnumerable<byte[]> packets, int beginning_id)
        {
            int n = packets.Count();
            DataParametersBuilder pb = new DataParametersBuilder();
            pb.OpenCompactArray();
            for (int i = 0; i < n; i += Broadcast_Options.PDU_PER_ENTRY_IN_BROADCAST_COMMAND_QUEUE)
            {
                BuildBroadcastCommandQueueBufferElement(packets.Skip(i).Take(Broadcast_Options.PDU_PER_ENTRY_IN_BROADCAST_COMMAND_QUEUE), beginning_id + i + 1, pb);
            }
            pb.CloseCompactArray();
            if (SendSetRequest(DlmsObjectId.BroadcastCommandQueue, DlmsAttributeId.Attr2, pb.Lista) != DlmsResult.Success)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Failed to load broadcast command queue with frame #{beginning_id}");
                return 0;
            }
            return n;
        }

        protected void BuildBroadcastCommandQueueBufferElement(IEnumerable<byte[]> packets, int beginning_id, DataParametersBuilder pb)
        {
            pb.OpenStructure();
            pb.AddDoubleLongUnsigned(0);
            pb.AddDoubleLongUnsigned((UInt32)(beginning_id));
            pb.OpenArray();
            int n = 0;
            foreach (byte[] item in packets)
            {
                pb.Add(item);
                n++;
            }
            //Padding dell'ultimo elemento:
            //Olivetti aveva un override specifico per non farlo
            //Metergate ha elementi con una sola PDU, inutile parlare di padding
            //Urmet lo sto provando ora ....
            //Ma a chi è venuto in mente????
            //Per ora lo lascio ma probabilmente è inutile
            if (Broadcast_Options.PAD_ARRAY_ELEMENT_TO_MAX)
                for (int x = n; x < Broadcast_Options.PDU_PER_ENTRY_IN_BROADCAST_COMMAND_QUEUE; x++)
                    pb.AddOctetString("");
            pb.CloseArray();
            pb.CloseStructure();
        }

        #endregion

        #region Gruppi di Misura ==========================================================

        public void ManageGdM_Read(IStrategyResult sr)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - GdM  Management (phase 1) skipped for {executeResult}");
                return;
            }
            sr.Bookmark = BookMarks.NetDevices_Read;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Start of GdM management (phase 1)");

            if (ReadPushDataQueue(sr))
            {
                ClearPushDataQueue(sr.InternalInfo.Network.ComunicazioniGdM.Max(t => t.UtcTimestamp));
            }
            if (ReadResponseQueue(sr))
            {
                //Il NM non deve aggiornare il DB in base all'esito del comando, passa la palla al SAC che, alla fine, aggiornerà il DB (si spera), Fino ad allora il comando rimane W/I
                //UpdateStatusCommandsReceived(sr.InternalInfo.Network.EsitiComandiGdM);
                ClearResponseQueue();
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - End of GdM management (phase 1)");
        }
        public void ManageGdM_Apply(IStrategyResult sr)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - GdM  Management (phase 2) skipped for {executeResult}");
                return;
            }
            sr.Bookmark = BookMarks.NetDevices_Write;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Start of GdM management (phase 2)");
            manager.GdM_Apply(anagrafica.IDTLT, MAX_Command_Buffer_Size);
            //UpdateCommands(sr, lc);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - End of GdM management (phase 2)");
        }

        protected const DlmsObjectId PUSH_DATA_QUEUE = DlmsObjectId.Dbase_Billing_Period_Schema1;
        private const DlmsObjectId RESPONSE_QUEUE = DlmsObjectId.AdditionalReadoutProfile7;
        private const DlmsObjectId COMMAND_QUEUE = DlmsObjectId.AdditionalReadoutProfile6;
        private const DlmsObjectId COMMAND_BUFFER = DlmsObjectId.AdditionalReadoutProfileE;

        protected virtual bool ReadPushDataQueue(IStrategyResult sr)
        {
            LoggerManager.Debug("ID {0} - Reading PUSH DATA QUEUE", anagrafica.IDTLT);
            int TotalRead = AskArrayForImmediateProcess(PUSH_DATA_QUEUE, DlmsAttributeId.Attr2, sr);
            LoggerManager.Debug("ID {0} - Read a PUSH DATA QUEUE of {1} element(s)", anagrafica.IDTLT, TotalRead);
            return TotalRead > 0;
        }
        protected void ClearPushDataQueue(DateTime timestamp)
        {
            //Per ora effettuo un Reset totale ma sarebbe meglio operare l'estrazone dei dati, ricavare il massimo UnixTime ed operare un Reset selettivo precedente quell'orario            
            LoggerManager.Debug("ID {0} - Cleaning PUSH DATA QUEUE", anagrafica.IDTLT);

            //Metodo selettivo per la cancellazione parziale della PUSH QUEUE
            LoggerManager.Debug("ID {0} - Modificare per  cancellare le PUSH precedenti al {1}UTC", anagrafica.IDTLT, timestamp);
            DlmsReceivedData ReceivedData = MethodInvoke(PUSH_DATA_QUEUE, DlmsMethodId.Method1, null);

            LoggerManager.Debug("ID {0} - Clean of PUSH DATA QUEUE reports {1}", anagrafica.IDTLT, ReceivedData.DlmsResult);
        }

        private bool ReadResponseQueue(IStrategyResult sr)
        {
            LoggerManager.Debug("ID {0} - Reading RESPONSE QUEUE", anagrafica.IDTLT);
            return LoadValue(sr, RESPONSE_QUEUE, DlmsAttributeId.Attr2); //L'estrazione non può essere svolta in PP perchè il SAC deve cancellare gli elementi letti
        }
        protected virtual void ClearResponseQueue()
        {
            //UNI/TS 6.4.11.4: "Il SAC deve effettuare un reset della coda una volta che abbia a disposizione i dati memorizzati nel buffer"
            //       6.4.11.4.3 Ripristino selettivo: Il buffer deve poter essere ripristinato in base a: - PM1 Peer MAC Address; - PM1 Request Identifier.
            //Per semplicità cancello tutto nella speranza che non arrivino esiti nel frattempo.            
            //In alternativa, non avendo un reset selettivo sul Time dovrei eseguire una Action per ogni Esito ricevuto
            DlmsReceivedData ReceivedData = MethodInvoke(RESPONSE_QUEUE, DlmsMethodId.Method1, null);    //TODO PERICOLO! //Simone//
            LoggerManager.Debug("ID {0} - Clearing RESPONSE QUEUE report {1}", anagrafica.IDTLT, ReceivedData.DlmsResult);

            ////oppure, se accettasse un'array di valori
            //DataParametersBuilder dataParameter = new DataParametersBuilder();
            //dataParameter.OpenArray();
            //foreach (var item in ((NMS_Dlms_Terranova_DataManager)_DataManager).EsitiComandiGdM)
            //{
            //    dataParameter.Add(item.Id);
            //}
            //dataParameter.CloseArray();
            //MethodInvoke(anagrafica.IDTLT, DlmsObjectId.AdditionalReadoutProfile7, DlmsMethodId.Method1, dataParameter.Lista); //Magari!
        }

        protected virtual int MAX_Command_Buffer_Size
        {
            get
            {
                return dlmsProtocolTnv.ContextInfo.NegotiatedMaxPduSize;
            }
        }

        public bool SendCommands(List<IComandoNM> listCmdNm)     //Interfaccia IEnrollManager
        {
            try
            {
                List<NmsDlmsUniTsDataManagerTnv.GdMCommandTnv> Comandi = new List<NmsDlmsUniTsDataManagerTnv.GdMCommandTnv>();
                DateTime adessoUTC = DateTime.UtcNow;
                TimeSpan MaxTimeToLive = TimeSpan.FromDays(3);
                TimeSpan TimeToLive;
                foreach (IComandoNM cmdNM in listCmdNm)
                {
                    TimeToLive = (cmdNM.DTE.HasValue) ? cmdNM.DTE.Value - DateTime.Now : MaxTimeToLive; //Ipotesi che DTE sia espressa nella TimeZone del NM
                    if (TimeToLive < TimeSpan.Zero)
                    {
                        LoggerManager.Warn("Command expired in sending phase: TTL increased");
                        TimeToLive = TimeSpan.FromMinutes(1);   //È successo qualcosa di strano, metto un minuto per evitare che qualche GW si possa incartare
                    }

                    byte[] PeerMacAddress = DlmsProtocolTnv.GetSysT(cmdNM.IDTLT);
                    foreach (IComandoDetails cmdd in cmdNM.Details)
                    {
                        Comandi.Add(new NmsDlmsUniTsDataManagerTnv.GdMCommandTnv()
                        {
                            Payload = cmdd.DAT,
                            RequestPriority = NmsDlmsUniTsDataManagerTnv.GdMCommandTnv.PM1RequestPriority.Normal,   //2
                                                                                                                    //RequestPriority = 1,     //high
                            Id = NmsDlmsUniTsDataManagerTnv.EncodeRequestIdentifier(cmdd.TKT, cmdd.IFC),
                            ExpirationTime = (UInt32)(Option_CommandExpirationTimeInsteadOfTimeToLive ? EpochLibrary.Unix.FromDateTime(adessoUTC + TimeToLive) : TimeToLive.TotalSeconds),
                            //Timestamp = adessoUTC,
                            MACAddress = PeerMacAddress
                        });
                    }
                }
                bool result = AddToCommandQueue(Comandi);
                DelayBetweenCommandBlocks();
                return result;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception {ex.Message}", ex);
                return false;
            }
        }





        /// <summary>
        /// Inserisce un ritardo tra un blocco di comandi e l'altro per dare tempo al GW di memorizzarli nella propria Command Queue (usato per Metergate)
        /// </summary>
        public virtual void DelayBetweenCommandBlocks()
        {
            //Do nothing
        }

        private bool AddToCommandQueue(IEnumerable<NmsDlmsUniTsDataManagerTnv.GdMCommandTnv> cmd)
        {
            int n = cmd.Count();
            if (n == 0)
            {
                LoggerManager.Debug("ID {0} - No commands to send", anagrafica.IDTLT);
                return true;
            }
            DataParametersBuilder dataParameter = new DataParametersBuilder();
            dataParameter.OpenArray();
            foreach (NmsDlmsUniTsDataManagerTnv.GdMCommandTnv item in cmd)
            {
                dataParameter.OpenStructure();
                //dataParameter.Add((UInt32)NMS_Dlms_Terranova_DataManager.DateTimeToUnixTimestamp(item.Timestamp));
                dataParameter.Add(item.MACAddress);
                //dataParameter.Add(item.RequestPriority);                                            // ENUM ?
                dataParameter.AddEnum((byte)item.RequestPriority);
                dataParameter.Add(item.Id);
                dataParameter.Add(item.Payload);
                dataParameter.Add(item.ExpirationTime);
                dataParameter.CloseStructure();
            }
            dataParameter.CloseArray();
            LoggerManager.Debug("ID {0} - Sending {1} commands", anagrafica.IDTLT, n);
            return SendSetRequest(COMMAND_BUFFER, DlmsAttributeId.Attr2, dataParameter.Lista) == DlmsResult.Success;
        }

        #endregion

        #region Aggiornamento firmware ====================================================

        protected override uint GetImageBlockSize()
        {
            return AskImageBlockSize();
        }
        #endregion Aggiornamento firmware ====================================================

        public override void OffLineExecute(IStrategyResult sr) //Inserita per non dover chiamare le funzioni di Post Process del Datamanger
        {
            //Dobbiamo processare i comandi perchè l'ID del comando è diverso dal TKT sul db
            CompleteCommands(sr);
            base.OffLineExecute(sr);
        }

        private static void CompleteCommands(IStrategyResult sr)
        {
            if (!RetrieveAllCommandsTicket(sr.IDTLT, sr.InternalInfo.Network.EsitiComandiGdM))
            {
                //Rimuovo le responses non identificate
                sr.InternalInfo.Network.EsitiComandiGdM.RemoveAll(t => t.Tkt == Guid.Empty);
            }
        }

        /// <summary>
        /// Recupero degli estremi del comando
        /// </summary>
        /// <param name="id">Gateway che riporta l'esito del comando</param>
        /// <param name="responses">Lista delle risposte ai comandi</param>
        /// <returns>Indicazione della avvenuta decodifica completa, la presenza di elementi sconosciuti (da rimuovere) è data dal TKT rimasto vuoto</returns>
        private static bool RetrieveAllCommandsTicket(string gwId, IEnumerable<CommandResponseMessage> responses)
        {
            if (responses == null) return true;

            if (!responses.Any()) return true;

            //Dizionario <CommandId, [CMDD]>
            Dictionary<string, List<ICommandIdentifier>> waitingCommands = GetWaitingCommandsDiz(gwId); //Con questo dizionario identifico tutte le risposte ai comandi dei misuratori (salvo rare eccezioni)
            bool all_commands_detected = true;
            foreach (CommandResponseMessage item in responses)
            {
                bool esito;
                try
                {
                    UInt32 RequestIdentifier = (UInt32)item.FC;
                    (string ssubTkt, byte FCLowByte) = NmsDlmsUniTsDataManagerTnv.DecodeRequestIdentifier(RequestIdentifier);
                    if (!waitingCommands.TryGetValue(ssubTkt, out List<ICommandIdentifier> cmdd))
                    {
                        //Se qualche comando non è nel diz lo cerco direettamente sul DB
                        LoggerManager.Warn($"ID {gwId} - No pending command found in CMD with Id {RequestIdentifier:x8} from this GW");
                        cmdd = GetCommandIdentifiersFor(ssubTkt, item.IDTLT);
                    }
                    esito = ConfigResponse(gwId, item, cmdd, FCLowByte, RequestIdentifier);
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($"ID {gwId} - Exception processing command response with id={item.FC:x8}: {ex.Message}", ex);
                    esito = false;
                }
                if (!esito)
                {
                    item.Tkt = Guid.Empty;
                    all_commands_detected = false;
                }
            }
            return all_commands_detected;
        }

        public static bool ConfigResponse(string gwid, CommandResponseMessage crm, List<ICommandIdentifier> lci, byte FClow, UInt32 RequestIdentifier)
        {
            ICommandIdentifier tmp = lci.OrderBy(t => t.IFC).FirstOrDefault(t => (t.IFC % 256) == FClow);

            if (tmp == null)
                return false;

            crm.Tkt = tmp.TKT;
            crm.FC = tmp.IFC;
            int maxFC = lci.Max(t => t.IFC);

            //Alcuni controlli che venivano fatti nel NM ora sono spostati nel ReceivingService per semplificare l'interfacciamento con altri NM
            //item.LastCMDD = ((tmp.IFC == maxFC) && (tmp.TYP != TipoComando.Broadcast));
            crm.LastOfTkt = (tmp.IFC == maxFC);
            LoggerManager.Debug($"ID {gwid} - Received response [{RequestIdentifier:x8}] for TKT {tmp.TKT} / FC {tmp.IFC} - last FC: {crm.LastOfTkt}");

            //if ((tmp.CMDK == "MaintenanceWindow") || (tmp.CMDK == "EnableFWImageTransfer"))
            //    item.Tipo = TipoComando.ConfigurazionePDR;  // Imposto ConfigurazionePDR; basta che sia diverso da Broadcast per usare il meccanismo standard di CMD set in caso di fallimento di un CMDD
            //else
            crm.Tipo = tmp.TYP;

            crm.CMDK = tmp.CMDK;
            crm.ARGS = tmp.ARGS;
            return true;
        }

        /// <summary>
        /// Preparazione Dizionario di lavoro con le informazioni per i comandi assegnati al GW
        /// </summary>
        /// <param name="gateway">GW assegnatario del comando</param>
        /// <returns>Dizionario delle informazioni organizzate con l'ID come chiave</returns>
        private static Dictionary<string, List<ICommandIdentifier>> GetWaitingCommandsDiz(string gateway)
        {
            IComandiDB comandiDB = SacApplication.Current.GetComandiDB();

            List<ICommandIdentifier> WaitingAnswer = comandiDB.GetWaitingCommands(gateway);
            return WaitingAnswer.GroupBy(t => t.TKT.ToString().Substring(0, 6)).ToDictionary(k => k.Key, k => k.ToList());
        }

        /// <summary>
        /// Recupera da DB i CMDD del misuratore indicato con tkt che comincia con i byte indicati 
        /// </summary>
        /// <param name="ssubTkt"></param>
        /// <param name="idtlt"></param>
        /// <returns></returns>
        private static List<ICommandIdentifier> GetCommandIdentifiersFor(string ssubTkt, string idtlt)
        {
            IComandiDB comandiDB = SacApplication.Current.GetComandiDB();
            return comandiDB.GetFullTKT(ssubTkt, idtlt);
        }


    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                              C U S T O M      C O M M A N D S                                      ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class UniTsGWCommandsFromMdmTnv : UniTsCommandsFromMdmTnv
    {
        public UniTsGWCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy) { }

        /// <summary>
        /// Esegue la ricerca della stringa Key per verificare se corrisponde ad un Comando implementato, in caso affermativo effettua il
        /// parse dei parametri e prepara la lista di messaggi da inviare per l'esecuzione della richiesta.
        /// In caso di anomalia viene riportato il valore 'null' e la variabile ErrorMessage contiene la descrizione dell'anomalia.
        /// </summary>
        /// <param name="sKey">Comando da implementare</param>
        /// <param name="value">Stringa di parametri</param>
        /// <returns>Se il comando e i parametri sono validi riporta la lista dei messaggi</returns>
        protected override List<DlmsRequestData> Encode(MdmCommand CommandCode, string value)
        {
            int RequiredParameters;
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.CLEARDETECTIONLISTS:
                        RequiredParameters = 1;
                        if (sValues.Length == 1)
                        {
                            int iIndex = int.Parse(sValues[0]);
                            return Command_ClearDetectionLists(iIndex);
                        }
                        break;
                    case MdmCommand.BROAD:
                        RequiredParameters = 14;
                        if (sValues.Length == 14)
                        {
                            UInt16 ChannelAccessInfo = UInt16.Parse(sValues[0]);
                            uint StartTimeUnix = uint.Parse(sValues[1]);
                            UInt16 ResolutionMs = UInt16.Parse(sValues[2]);
                            UInt16 NumberOfFramesInWindow = UInt16.Parse(sValues[3]);
                            UInt16 NumberOfFramesInDrift = UInt16.Parse(sValues[4]);
                            UInt16 Repeat = UInt16.Parse(sValues[5]);

                            UInt16 WindowsRepeatPeriod = UInt16.Parse(sValues[6]);

                            string[] sOffs = sValues[7].Split(',');
                            UInt16[] Offsets = new UInt16[sOffs.Length];
                            for (int i = 0; i < sOffs.Length; i++)
                            {
                                Offsets[i] = UInt16.Parse(sOffs[i]);
                            }
                            string FirmwareId = sValues[8];
                            string Disco = sValues[9];
                            int LoadRate = int.Parse(sValues[10]);
                            int LoadSize = int.Parse(sValues[11]);
                            int FirmwarePackets = int.Parse(sValues[12]);
                            int Alreadytrasferred = int.Parse(sValues[13]);

                            return Command_Broadcast(ChannelAccessInfo,
                                                     StartTimeUnix,
                                                     ResolutionMs,
                                                     NumberOfFramesInWindow,
                                                     NumberOfFramesInDrift,
                                                     Repeat,
                                                     WindowsRepeatPeriod,
                                                     Offsets,
                                                     FirmwareId,
                                                     Disco,
                                                     LoadRate,
                                                     LoadSize,
                                                     FirmwarePackets,
                                                     Alreadytrasferred);
                        }
                        break;
                    case MdmCommand.RADIO_CHANNEL:
                        RequiredParameters = 1;
                        if (sValues.Length == 1)
                        {
                            UInt16 channel_selection = UInt16.Parse(sValues[0]);
                            return Command_RadioChannel(channel_selection);
                        }
                        break;
                    case MdmCommand.BLACKLIST_MGT:
                        RequiredParameters = 2;
                        //sValues[0] => "I"
                        //sValues[1] => GUID c4d1a61c-c4c4-4556-8c5f-da83e15294a1
                        if (sValues.Length == 2)
                        {
                            List<DlmsRequestData> Result = (currentStrategy as NmsUniTspp3StrategyTnv).Command_BlackList(sValues[0], sValues[1], out string Error);

                            if (Result == null)
                                ErrorMessage = Error;

                            return Result;
                        }
                        break;
                    default:
                        return base.Encode(CommandCode, value);
                }
            }
            catch (Exception ex)
            {
                //Log errore nel parsing
                ErrorMessage = $"Exception parsing command '{CommandCode}': {ex.Message}";
                return null;
            }
            ErrorMessage = $"Wrong number of parameters for '{CommandCode}' command: provided {sValues.Length} instead of {RequiredParameters}";
            return null;
        }

        protected List<DlmsRequestData> Command_ClearDetectionLists(int index)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            switch (index)
            {
                case 1:
                    //lRequests.Add(new DlmsActionRequestData(DlmsObjectId.DetectedListNotEnrolled, DlmsMethodId.Method1, DataParametersBuilder.SingleElementList((byte)0)));
                    lRequests.Add(new DlmsClearDetectionsActionRequestDataTnv(DlmsObjectId.DetectedListNotEnrolled, DlmsMethodId.Method1, DataParametersBuilder.SingleElementList((byte)0), 1));
                    break;
                case 2:
                    //lRequests.Add(new DlmsActionRequestData(DlmsObjectId.DetectedListEnrolled, DlmsMethodId.Method1, DataParametersBuilder.SingleElementList((byte)0)));
                    lRequests.Add(new DlmsClearDetectionsActionRequestDataTnv(DlmsObjectId.DetectedListEnrolled, DlmsMethodId.Method1, DataParametersBuilder.SingleElementList((byte)0), 2));
                    break;
                case 3:
                    lRequests.Add(new DlmsClearDetectionsActionRequestDataTnv(DlmsObjectId.DetectedListNotEnrolled, DlmsMethodId.Method1, DataParametersBuilder.SingleElementList((byte)0), 1));
                    lRequests.Add(new DlmsClearDetectionsActionRequestDataTnv(DlmsObjectId.DetectedListEnrolled, DlmsMethodId.Method1, DataParametersBuilder.SingleElementList((byte)0), 2));
                    break;
                default:
                    break;
            }
            return lRequests;
        }

        protected List<DlmsRequestData> Command_RadioChannel(UInt16 channel)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>
            {
                new DlmsSetRequestData(DlmsObjectId.PhysicalChannelInformationPlan, DlmsAttributeId.Attr2, DataParametersBuilder.SingleElementList(channel))
            };
            return lRequests;
        }


        protected List<DlmsRequestData> Command_Broadcast(UInt16 ChannelAccessInfo,
            uint StartTimeUnix,
            UInt16 ResolutionMs,
            UInt16 NumberOfFramesInWindow,
            UInt16 NumberOfFramesInDrift,
            UInt16 Repeat,
            UInt16 WindowsRepeatPeriod,
            UInt16[] Offsets,
            string FirmwareId,
            string Disco,
            int LoadRate,
            int LoadSize,
            int FirmwarePackets,
            int Alreadytrasferred)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>
            {
                new DlmsFirmwareBroadcast(ChannelAccessInfo,
                    StartTimeUnix,
                    ResolutionMs,
                    NumberOfFramesInWindow,
                    NumberOfFramesInDrift,
                    Repeat,
                    WindowsRepeatPeriod,
                    Offsets,
                    FirmwareId,
                    Disco,
                    LoadRate,
                    LoadSize,
                    FirmwarePackets,
                    Alreadytrasferred)
            };
            return lRequests;
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                         C U S T O M      A C T I O N   R E Q U E S T                               ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    //TODO (Simone) Il seguente codice implementa una azione specifica per il comando di Pulizia delle Detection
    //potrebbe essere modificata per tornare di utilità generale
    public class DlmsClearDetectionsActionRequestDataTnv : DlmsActionRequestData
    {
        readonly int Parameter;

        public DlmsClearDetectionsActionRequestDataTnv(DlmsObjectId objectId, DlmsMethodId Meth, List<DlmsDataParameter> value, int parameter)
            : base(objectId, Meth, value)
        {
            this.Parameter = parameter;
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategyTnv strategy)
        {
            StatoComando result = base.PerformRequest(sID, strategy);
            if (result == StatoComando.Ok)
                (strategy as NmsUniTspp3StrategyTnv).DetectionsCleared |= Parameter;
            return result;
        }
    }
}
