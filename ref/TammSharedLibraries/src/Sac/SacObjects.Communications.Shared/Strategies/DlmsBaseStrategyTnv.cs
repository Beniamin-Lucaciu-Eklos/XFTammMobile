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
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using static SACObjects.Communications.Protocols.DlmsProtocolTnv;

namespace SACObjects.Communications.Strategies
{
    public abstract class DlmsBaseStrategyTnv : BaseStrategy
    {
        #region Costanti ========================================================================================================

        protected const int MAX_NUMBER_OF_TRACEDAYS_PER_SESSION = 30;   //MAX al numero di trace di dati ricevute nelle richieste giornaliere (non a blocchi)

        protected const UInt16 MAX_DAYS_NUMBER_PER_REQUEST_OF_QUARTERHOUR = 3;  //Rimane CONST finchè non avremo necessità di modificarlo

        #endregion

        #region Opzioni

        public DlmsObjectId ImageTransferID { get; protected set; } //Pubblico perchè usato dal comando di reset
        public bool AutoconnectWindowTimeUTC { get; protected set; } //Alcuni meter usano l'OFFSET indefinito di DateTime come UTC, altri come ora Locale
        public int DiconnectionProfileId { get { return anagrafica.CAPACITY; } }
        public InboundCommunicationMode CommunicationType { get { return anagrafica.MCI; } }

        public bool available_valve_scheduler = true;

        protected UInt16 MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = ushort.MaxValue;
        protected UInt16 MAX_DAYS_NUMBER_PER_REQUEST_OF_HOUR = 10;

        protected bool PUBLIC_ASSOCIATION_ACTIVE_DURING_PRESTABILISHED = true;

        //Strumenti per la limitazione della comunicazione
        //Attualmente usati solo nel FW dowload ma andrebbe estesa a tutte le
        //operazioni per evitare di tenere aperta la connessione troppo a lungo
        protected int MaxNumberOfMessagesPerDownloadSession;    //Numero massimo di messaggi (non proprio blocchi di FW) che possono essere trasferiti in una sessione di comunicazione
        protected int MaxConnectionLengthInSeconds;             //Durata massima della connessione in secondi, usata per il download firmware        
        protected DateTime UtcCommunicationBegin;               //Ora approssimativa di inizio comunicazione per limitarne la durata

        protected ReleaseRequestReason? AssociationReleaseRequest;

        /// <summary>
        /// Indica se lo stato della valvola va letto esplicitamente
        /// Serve per prenotare le periodiche dopo una chiusura valvola 
        /// </summary>
        public bool ForceAskStatusValve { get; set; }

        #endregion

        public class ModuleManagementTnv
        {
            /// <summary>
            /// Indica se l'oggetto regolato dal modulo è implementato per quel meter
            /// Ad es. indica se il meter implementa le curve orarie (ricavato dalla CF arrivata o dal costruttore)
            /// </summary>
            public bool IsImplemented { get; set; }

            /// <summary>
            /// Indica se il modulo è attivo, cioè se è presente su Redis. 
            /// Ad es. indica se i consumi orari vanno letti e scritti sul db (dipende dalla presenza del modulo, non dalla data di attivazione)
            /// </summary>
            public bool IsModuleActive { get; set; }

            /// <summary>
            /// Data utilizzata solo per la richiesta dello storico, non definisce se il modulo è autorizzato o meno
            /// </summary>
            public DateTime ActivationDate { get; set; }

            /// <summary>
            /// 
            /// </summary>
            public bool IsAuthorized => IsImplemented && IsModuleActive;
        }

        #region Gestione Codeves ================================================================================================

        protected Codeves codeves;

        public uint GetLastKnownEvent(LogSource src)
        {
            return codeves.GetLastKnown(src);
        }

        #endregion

        #region Gestione DownloadProgress =======================================================================================

        protected DownloadProgress ImageTransferProgress;

        public class DownloadProgress
        {
            uint nTransmittedBlocks;
            uint nTotalBlocks;
            readonly string BroadcastStatus;
            public DownloadProgress(uint IDdaTrasmettere, uint nBlocchiTotali)
            {
                BroadcastStatus = null;
                nTotalBlocks = nBlocchiTotali;
                nTransmittedBlocks = IDdaTrasmettere;
            }
            public DownloadProgress(string sProgress) : this(0, 0)
            {
                if (!string.IsNullOrEmpty(sProgress))
                {
                    if (sProgress.Contains("/"))
                    {
                        string[] sTmp = sProgress.Split('/');
                        if (sTmp.Length == 2)
                        {
                            uint.TryParse(sTmp[0], out nTransmittedBlocks);
                            uint.TryParse(sTmp[1], out nTotalBlocks);
                        }
                    }
                    else
                    {
                        BroadcastStatus = sProgress;
                    }
                }
            }
            public uint NextToTransfer { get { return nTransmittedBlocks; } }
            public void Clear()
            {
                nTransmittedBlocks = nTotalBlocks = 0;
            }

            public static DownloadProgress operator ++(DownloadProgress a)
            {
                a.nTransmittedBlocks += 1;
                return a;
            }

            public double CompletedRatio { get { return (nTotalBlocks == 0) ? -1 : (double)nTransmittedBlocks / (double)nTotalBlocks; } }

            public bool IsRunning { get { return nTotalBlocks != 0 || BroadcastStatus != null; } }

            public bool IsCompleted { get { return nTransmittedBlocks < nTotalBlocks; } }

            public override string ToString()
            {
                if (nTotalBlocks > 0)
                    return $"{nTransmittedBlocks}/{nTotalBlocks}";
                return BroadcastStatus ?? "n/a";
            }
        }

        #endregion

        protected DlmsProtocolTnv dlmsProtocolTnv { get { return (DlmsProtocolTnv)baseProtocol; } }
        public DlmsDataManagerTnv dlmsBaseDataManagerTnv { get { return (DlmsDataManagerTnv)BaseDataMan; } }

        protected DlmsContextInfo PresetContext = null;

        protected DlmsBlockRequestHelperTnv blockRequestHelper;

        //Il seguente delegato servirà per recuperare le proprietà dell'oggetto DLMS in funzione del particolare 'dialetto'
        //Non è semplice usare il meccanismo automatico del polimorfismo perchè il dispositivo HW viene riconosciuto dopo l'identificazione,
        //quando ormai la strategia è già stata scelta. Si sarebbe potuto creare un oggetto specifico per il recupero delle info dell'OBIS-code
        //ma dal momento che sarebbe stato un solo metodo tanto vale uare il delegato.
        //Gli verrà assegnato manualmente (a seguito delle dovute verifiche) il metodo da utilizzare in funzione del dispositivo collegato
        public delegate DlmsFullObject GetDlmsFullObjectDelegate(DlmsObjectId oId);
        public GetDlmsFullObjectDelegate GetDlmsFullObjectForActualDevice;

        public ClockHandlerDlmsTnv GestoreClock;
        public ClockHandler.AdjustPolicy Policy;

        public DlmsBaseStrategyTnv(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            GetDlmsFullObjectForActualDevice = GetDlmsFullObject_Default;
            ImageTransferID = DlmsObjectId.Imagetransfer;
            AutoconnectWindowTimeUTC = true;        //Da normativa sarebbe megliolasciare FALSE come default, ma il codice attuale è come se fosse TRUE
            if (dlmsProtocolTnv != null)
            {
                dlmsProtocolTnv.InvokeIdCheck = false;        //Per conformità al passato disabilito di default il controllo, dopo analisi dei dispositivi sarebbe meglio mettere l'inverso
                dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(10);
            }
            codeves = new Codeves(anagrafica.Parameters.parameters);
            AssociationReleaseRequest = null;
            ForceAskStatusValve = false; //Scelto false come default perchè i costruttori per cui va messo a true sono meno e nel tempo non cresceranno
            UtcCommunicationBegin = DateTime.UtcNow; //Inizializzo l'ora di inizio della comunicazione, usata per limitare la durata della connessione
        }

        protected void CreateDlmsBlockRequestHelper(DlmsDataManagerTnv dlmsDataMan)
        {
            blockRequestHelper = new DlmsBlockRequestHelperTnv(anagrafica, dlmsDataMan, LOAD_TODAY_UNCOMPLETE_TRACES);
            blockRequestHelper.maxDaysNumberPerRequestOfDay = MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY;
            blockRequestHelper.maxDaysNumberPerRequestOfQuarter = MAX_DAYS_NUMBER_PER_REQUEST_OF_QUARTERHOUR;  //Rimane CONST finchè non avremo necessità di modificarlo
            blockRequestHelper.maxDaysNumberPerRequestOfHour = MAX_DAYS_NUMBER_PER_REQUEST_OF_HOUR;
        }

        /// <summary>
        /// Preparazione della StrategyResult con le informazioni
        /// </summary>
        /// <param name="communicationMode">Modo di comunicazione</param>
        /// <returns>La Strategy</returns>
        protected void PrepareStartingInfo(CommunicationMode communicationMode, IStrategyResult sr)
        {
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            ImageTransferProgress ??= new DownloadProgress(anagrafica.Parameters.parameters.DLWFST);
        }

        #region Aggiunte per NbIoT

        /// <summary>
        /// Imposta alcuni parametri di protocollo per gestire correttamente le trasmissioni UDP degli NB-IoT
        /// </summary>
        protected void SetProtocolBehaviourForNbiotDevice()
        {
            dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = GetCommandResponseTimeout();
            dlmsProtocolTnv.InvokeIdCheck = true;
            dlmsProtocolTnv.MAX_TRIES = 1;
        }

        TimeSpan GetCommandResponseTimeout()
        {
            //TMBL [SHARING ConfigurationManager]
            int commandResponseTimeout = SacApplication.Current.Options.NBIoTCommandResponseTimeout;   //in secondi
            if (commandResponseTimeout < 30)
                commandResponseTimeout = 30;

            return TimeSpan.FromSeconds(commandResponseTimeout);
        }

        #endregion Aggiunte per NbIoT

        #region Association requests

        protected enum ManagementSecurityLevel
        {
            Public,
            None,
            Low,
            High,
            Pre_established,
            Custom
        }
        protected ManagementSecurityLevel ManSecLvl;

        protected const UInt16 PUBLIC_CLIENT_ID = 16;
        protected const UInt16 MANAGEMENT_CLIENT_ID = 1;

        //Non sarebbe meglio usare una classe apposita?
        protected virtual MeterCommunicationResult AssociateForManagement()  //Override previsto per AEM_GSM che usa un server address diverso dallo standard
        {
            switch (ManSecLvl)
            {
                //case ManagementSecurityLevel.Public:
                //    return CheckPublicAssociation();
                case ManagementSecurityLevel.None:
                    return dlmsProtocolTnv.AssociationWithSecurityLevelNone(MANAGEMENT_CLIENT_ID);
                case ManagementSecurityLevel.Low:
                    return dlmsProtocolTnv.AssociationWithSecurityLevelLow(anagrafica, MANAGEMENT_CLIENT_ID);
                case ManagementSecurityLevel.High:
                    return dlmsProtocolTnv.AssociationWithSecurityLevelHigh(anagrafica, MANAGEMENT_CLIENT_ID);
                case ManagementSecurityLevel.Pre_established:
                    return ManagementAssociation_Pre_established();
                case ManagementSecurityLevel.Custom:
                    return ManagementAssociationCustom();
                default:
                    throw new ArgumentException($"ID {anagrafica.IDTLT} - Unknown Management Security Level");
            }
        }

        protected virtual UInt32? GetFrameCounter()
        {
            UInt32? Result = FrameCounterReadLocal();
            if (!Result.HasValue)
            {
                Result = FrameCounterReadRemote();
            }
            return Result;
        }

        protected virtual uint? FrameCounterReadLocal()
        {
            return (uint?)anagrafica.Parameters.parameters.FCON;
        }

        protected uint? FrameCounterReadRemote()
        {
            if (dlmsProtocolTnv.IsUNITSPP)
            {
                //Passare pubblica perchè ha identificato senza associazione
                dlmsProtocolTnv.PresetPublicAssociation(anagrafica.IDTLT);
            }
            object obj;
            if (!AskValue(DlmsObjectId.ManagementFrameCounter, DlmsAttributeId.Attr2, out obj))
                return null;
            return (uint)obj;
        }

        protected MeterCommunicationResult CheckPublicAssociation()
        {
            if (dlmsProtocolTnv.FirstAssociationDone)
                return MeterCommunicationResult.OK_OK;
            return dlmsProtocolTnv.AssociationWithSecurityLevelNone(PUBLIC_CLIENT_ID);
        }

        protected MeterCommunicationResult ManagementAssociation_Pre_established()
        {
            //L'associazione prestabilita è ad alto livello di sicurezza quindi occorre usare il frame counter
            //In UNI/TS il FC viene letto tramite associazione pubblica che quindi deve essere effettuata per permetterne la lettura
            if ((executeResult = CheckPublicAssociation()) != MeterCommunicationResult.OK_OK)
                return executeResult;

            uint? frame_counter = GetFrameCounter();
            if (frame_counter == null)
            {
                if (executeResult == MeterCommunicationResult.OK_OK)
                {
                    //Se l'executeresult è rimasto a OK, quindi la comuicazione è andata bene,
                    //meglio chiudere l'associazione e poi interrompere
                    dlmsProtocolTnv.RequestRelease();
                    executeResult = MeterCommunicationResult.NOK_MalformedPacket;
                }
                return executeResult;
            }

            if (!PUBLIC_ASSOCIATION_ACTIVE_DURING_PRESTABILISHED)
            {
                dlmsProtocolTnv.RequestRelease();
            }
            if (!dlmsProtocolTnv.PresetManagementAssociation(anagrafica, frame_counter, GetDeviceSysT, GetSacSysT, PresetContext))
                return MeterCommunicationResult.KO_SecurityMissing;
            return MeterCommunicationResult.OK_OK;
        }

        protected virtual CipheringType GetCipheringType
        {
            get
            {
                return CipheringType.GloGeneralUNITS;
            }
        }

        protected virtual byte[] GetDeviceSysT
        {
            get
            {
                return DlmsProtocol.GetSysT(anagrafica.IDTLT);
            }
        }

        protected virtual byte[] GetSacSysT
        {
            get
            {
                return DlmsProtocol.UNITS_MANAGEMENT_SYSTEM_TITLE;
            }
        }

        protected virtual MeterCommunicationResult ManagementAssociationCustom()
        {
            throw new NotImplementedException($"ID {anagrafica.IDTLT} - The required custom management association is not implemented");
        }
        #endregion Association requests

        #region Wrappers per l'utilizzo di DLMS properties diverse ==============================================================

        /// <summary>
        /// Recupera dall'archivio di default le caratteristiche di un oggetto DLMS
        /// </summary>
        /// <param name="oId">Identificatore dell'oggetto</param>
        /// <returns>Caratteristiche dell'oggetto</returns>
        protected virtual DlmsFullObject GetDlmsFullObject_Default(DlmsObjectId oId)
        {
            DlmsFullObject oResult = new DlmsFullObject(oId, DlmsObjectInfo_Default.GetInfo(oId));
            return oResult;
        }

        #endregion

        #region Firmware Download ===============================================================================================

        public enum DlmsDownloadMode
        {
            WithBlockStatusCheck = 0,
            WithFirstNotTrasnferredBlock = 1
        };

        /// <summary>
        /// Standard COSEM Image Transfer protocol.
        /// Itron implements little part of the protocol, attributes are not visibile, image block size fixed and known in advance
        /// </summary>
        /// <param name="sr"></param>
        /// <returns></returns>
        public virtual StatoComando DownloadFirmware(string sIDTLT, string firmwareFileName, string firmwareSignature, DateTime ActivationDate, string RealSize)
        {
            return DownloadFirmware(sIDTLT, firmwareFileName, firmwareSignature, ActivationDate, DlmsDownloadMode.WithFirstNotTrasnferredBlock, RealSize);
        }

        public virtual StatoComando DownloadFirmware(string sIDTLT, string firmwareFileName, string firmwareSignature, DateTime ActivationDate, DlmsDownloadMode mode, string RealSize)
        {
            string DownloadStep = string.Empty;
            string retVal = string.Empty;
            StatoComando CommandState;
            try
            {
                LoggerManager.Debug($"ID {sIDTLT} - Begin of image transfer process");

                #region Binary file check =====================================================================================

                DownloadStep = "Binary file check";

                //Read binary code to transfer
                uint firmwareFileLength = (uint)availableCommands.FirmwareCache.GetSize(firmwareFileName);
                if (firmwareFileLength == 0)
                {
                    LoggerManager.Warn($"ID {sIDTLT} - Image file {firmwareFileName} not found, transfer aborted");
                    return StatoComando.Ko;
                }
                LoggerManager.Debug($"ID {sIDTLT} - {DownloadStep}: OK. File {firmwareFileName} is {firmwareFileLength} byte long");

                #endregion

                #region Inizializzazione forzata per nuovo comando ============================================================

                if (cmdQueue.Value == CommandQueue.Inbox)
                {
                    // Comando in inbox quindi invio il Security Context
                    if (!SetSecurityContext(firmwareSignature))
                    {
                        LoggerManager.Error($"ID {anagrafica.IDTLT} - Procedure not enabled: image transfer aborted");
                        return StatoComando.Ko;
                    }

                    LoggerManager.Debug($"ID {sIDTLT} - Start downloading firmware");
                    ImageTransferProgress.Clear();  //Forzo la cancellazione dei progressi dell'eventuale aggiornamento precedente
                    anagrafica.DLWFST = null;  //Necessaria perchè alla fine della comunicazione non è garantito che venga aggiornato nel caso di errori di comunicazione
                    //Enable Image Transfer =================================================================================
                    DownloadStep = "Enable Image Transfer";
                    if (!EnableImageTransferProcedure())
                    {
                        if (executeResult == MeterCommunicationResult.NOK_HostNotResponding || executeResult == MeterCommunicationResult.NOK_HostDisconnected)
                        {
                            LoggerManager.Warn($"ID {anagrafica.IDTLT} - time out enabling transfer: image transfer delayed");
                            return StatoComando.InProgress;
                        }
                        LoggerManager.Error($"ID {anagrafica.IDTLT} - Procedure not enabled: image transfer aborted");
                        return StatoComando.Ko;
                    }

                    DownloadStep = "Initiate Image transfer";
                    bool? esito_inizializzazione = image_transfer_initiate(sIDTLT, firmwareSignature, firmwareFileLength, ActivationDate, RealSize);
                    if (!esito_inizializzazione.HasValue)
                    {
                        LoggerManager.Warn($"ID {sIDTLT} - {DownloadStep}: timed out");
                        return StatoComando.InProgress;
                    }
                    if (esito_inizializzazione.Value == false)
                    {
                        LoggerManager.Warn($"ID {sIDTLT} - {DownloadStep}: FAILED");
                        return StatoComando.Ko;   //TODO meglio riportare qualche informazione in più? riprovare il DL? Abortire?
                    }
                    LoggerManager.Debug($"ID {sIDTLT} - {DownloadStep}: success");
                }
                else
                {
                    LoggerManager.Debug($"ID {sIDTLT} - Continue downloading firmware");
                }

                #endregion

                #region Ciclo -------------------------------------------------------------------------------------------------

                if (!ForceSendFirstPacket(firmwareFileName))
                {
                    LoggerManager.Info($"ID {sIDTLT} - Error sending block n. 0");
                    return StatoComando.Ko;
                }

                while (true)
                {
                    DlmsImageTransferstatus CurrentStatus = ImageGetStatus(3, 2000);
                    LoggerManager.Debug($"ID {sIDTLT} - Current download status is: {CurrentStatus}");
                    switch (CurrentStatus)
                    {
                        case DlmsImageTransferstatus.ImageTransferNotInitiated:
                            CommandState = ImageTransferNotInit(ref DownloadStep, firmwareSignature, firmwareFileLength, ActivationDate, firmwareFileName, mode, RealSize);
                            if (CommandState != StatoComando.Ok)
                                return CommandState;
                            break;
                        case DlmsImageTransferstatus.ImageTransferInitiated:
                            //CommandState = ImageTransferInit(ref DownloadStep, firmwareSignature, firmwareFileLength, ActivationDate, firmwareFileName, mode);
                            CommandState = ImageTransferInitiated(ref DownloadStep, firmwareFileLength, firmwareFileName, mode);
                            if (CommandState != StatoComando.Ok)
                                return CommandState;
                            break;
                        case DlmsImageTransferstatus.ImageVerificationInitiated:
                            DownloadStep = "Image verification not completed";
                            LoggerManager.Info($"ID {sIDTLT} - Image verification not completed");
                            return StatoComando.InProgress;
                        case DlmsImageTransferstatus.ImageVerificationSuccessful:
                            DownloadStep = "Image verified with success";
                            LoggerManager.Warn($"ID {sIDTLT} - Image verified with success");
                            switch (ImageActivate())
                            {
                                case StatoComando.Ok:
                                    return StatoComando.Ok;
                                case StatoComando.Ko:
                                    return StatoComando.Ko;
                                case StatoComando.InProgress:
                                    return StatoComando.Ok;       //Il trasferimento è completato, non occorre aspettare il completamento dell'attivazione
                            }
                            break;
                        case DlmsImageTransferstatus.ImageVerificationFailed:
                            DownloadStep = "Image verification failed";
                            LoggerManager.Warn($"ID {sIDTLT} - Image verification failed");
                            ResetDownload();
                            return StatoComando.Ko;
                        case DlmsImageTransferstatus.ImageActivationInitiated:
                            DownloadStep = "Image activation not completed";
                            LoggerManager.Info($"ID {sIDTLT} - Image activation not completed, traansfer successfully completed");
                            return StatoComando.Ok;

                        //Modificato il 23/2, verificare non crei problemi
                        //AEM passa immediatamente in questo stato dopo il completamento del trasferimento
                        //DownloadStep = "Image activation initiated";
                        //LoggerManager.Info("ID {0} - Previous Image activation not completed - Aborting for start a new one", sIDTLT);
                        //ResetDownload();
                        //break;
                        //return StatoComando.InProgress;

                        case DlmsImageTransferstatus.ImageActivationSuccessful:
                            DownloadStep = "Image successfully activated";
                            LoggerManager.Info($"ID {sIDTLT} - Image succesfully activated");
                            return StatoComando.Ok;

                        case DlmsImageTransferstatus.ImageActivationFailed:
                            DownloadStep = "Image activation failed";
                            LoggerManager.Warn($"ID {sIDTLT} - Image activation failed");
                            return StatoComando.Ko;

                        default:
                            DownloadStep = "Unknown Dlms image transfer status";
                            throw new ArgumentException("Unknown Dlms image transfer status: " + CurrentStatus.ToString());
                    }
                }
                #endregion

            }
            catch (System.Net.Sockets.SocketException se)
            {
                LoggerManager.Error($"ID {sIDTLT} - Error while downloading Image at '{DownloadStep}': {se.Message}");
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
                return StatoComando.InProgress;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sIDTLT} - Error while downloading Image at '{DownloadStep}': {ex.Message}", ex);
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
                return StatoComando.Ko;
            }
        }

        /// <summary>
        /// Forza l'invio del primo pacchetto del firmware
        /// </summary>
        /// <returns></returns>
        protected virtual bool ForceSendFirstPacket(string firmwareSignature)
        {
            return true;
        }

        protected virtual bool SetSecurityContext(string firmwareSignature)
        {
            return true;
        }

        protected virtual bool? image_transfer_initiate(string sIDTLT, string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate, string RealSize)
        {
            return ImageTransferInitiate(firmwareSignature, firmwareFileLength, ActivationDate);
        }

        protected virtual StatoComando ImageTransferNotInit(ref string DownloadStep, string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate, string firmwareFileName, DlmsDownloadMode mode, string RealSize)
        {
            return ImageTransferNotInitiated(ref DownloadStep, firmwareSignature, firmwareFileLength, ActivationDate, RealSize);
        }

        //protected  StatoComando ImageTransferInit(ref string DownloadStep, string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate, string firmwareFileName, DlmsDownloadMode mode)
        //{
        //    return ImageTransferInitiated(ref DownloadStep, firmwareFileLength,  firmwareFileName, mode);
        //}

        protected StatoComando ImageTransferNotInitiated(ref string DownloadStep, string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate, string RealSize)
        {
            LoggerManager.Warn($"ID {anagrafica.IDTLT} - Curent status is 'ImageTransferNotInitiated': it should not be! Forcing a new Initiate");
            DownloadStep = "Initiate image transfer";
            bool? esito_inizializzazione = image_transfer_initiate(anagrafica.IDTLT, firmwareSignature, firmwareFileLength, ActivationDate, RealSize);
            if (!esito_inizializzazione.HasValue)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - {DownloadStep}: timed out");
                return StatoComando.InProgress;
            }
            if (esito_inizializzazione.Value == false)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - {DownloadStep}: FAILED");
                return StatoComando.Ko;   //TODO meglio riportare qualche informazione in più? riprovare il DL? Abortire?
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - {DownloadStep}: success");
            return StatoComando.Ok;
        }

        protected StatoComando ImageTransferInitiated(ref string DownloadStep, uint firmwareFileLength, string firmwareFileName, DlmsDownloadMode mode)
        {
            DownloadStep = "Image transfer initiated";
            switch (TransferBlocks(firmwareFileName, firmwareFileLength, mode))
            {
                case StatoComando.Ok:
                    switch (ImageVerify())
                    {
                        case StatoComando.InProgress:
                            return StatoComando.InProgress;
                        case StatoComando.Ok:
                            return StatoComando.Ok;
                        default:
                            ResetDownload();
                            return StatoComando.Ko;
                    }
                case StatoComando.InProgress:
                case StatoComando.Timeout:
                    return StatoComando.InProgress;
                default:
                    return StatoComando.Ko;
            }
        }

        protected virtual bool ImageTransferInitiated()
        {
            //do nothing
            return true;
        }

        protected DlmsImageTransferstatus ImageGetStatus(uint nTries, int MilliseconDelay)
        {
            DlmsImageTransferstatus CurrentStatus = DlmsImageTransferstatus.UnknownStatus;
            if (nTries == 0)
                nTries = 1;
            for (int i = 0; i < nTries; i++)
            {
                CurrentStatus = GetImagetransferStatus();
                switch (CurrentStatus)
                {
                    case DlmsImageTransferstatus.ImageVerificationInitiated:
                    case DlmsImageTransferstatus.ImageActivationInitiated:
                        break;
                    case DlmsImageTransferstatus.ImageTransferInitiated:
                    case DlmsImageTransferstatus.ImageTransferNotInitiated:
                    case DlmsImageTransferstatus.ImageVerificationSuccessful:
                    case DlmsImageTransferstatus.ImageVerificationFailed:
                    case DlmsImageTransferstatus.ImageActivationSuccessful:
                    case DlmsImageTransferstatus.ImageActivationFailed:
                    case DlmsImageTransferstatus.UnknownStatus:
                    default:
                        return CurrentStatus;
                }
                System.Threading.Thread.Sleep(MilliseconDelay);
            }
            return CurrentStatus;
        }

        protected StatoComando TransferBlocks(string firmwareFileName, uint firmwareFileLength, DlmsDownloadMode mode)
        {
            string DownloadStep = "Get Image Block size";

            uint imageBlockSize = GetImageBlockSize();
            if (imageBlockSize == 0)
            {
                if (executeResult == MeterCommunicationResult.NOK_HostNotResponding || executeResult == MeterCommunicationResult.NOK_HostDisconnected)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - time out reading image block size: image transfer delayed");
                    return StatoComando.InProgress;
                }
                LoggerManager.Error($"ID {anagrafica.IDTLT} - ImageBlockSize is 0: image transfer aborted");
                return StatoComando.Ko;
            }
            uint firmwareFileChunks = (uint)Math.Ceiling((double)firmwareFileLength / imageBlockSize);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - {DownloadStep}: {imageBlockSize} (for {firmwareFileChunks} packets)");

            //Check advancing process
            DownloadStep = "Retrieving Image transfer process status";
            uint firstNonTransferredBlock;
            byte[] blocksTranferredStatus;
            CheckDownloadStatus(mode, out blocksTranferredStatus, out firstNonTransferredBlock);
            if (executeResult == MeterCommunicationResult.NOK_HostNotResponding || executeResult == MeterCommunicationResult.NOK_HostDisconnected)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - time out reading image transfer status: image transfer delayed");
                return StatoComando.InProgress;
            }
            return NotTranferredBlockDownloadProgress(firmwareFileName, ref DownloadStep, imageBlockSize, firmwareFileChunks, firstNonTransferredBlock);
        }

        protected virtual StatoComando NotTranferredBlockDownloadProgress(string firmwareFileName, ref string DownloadStep, uint imageBlockSize, uint firmwareFileChunks, uint firstNonTransferredBlock)
        {
            ImageTransferProgress = new DownloadProgress(firstNonTransferredBlock, firmwareFileChunks);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - {DownloadStep}: first non trasferred Image block is #{firstNonTransferredBlock}");
            DownloadStep = "Image blocks transfer";
            return TrasferimentoBlocchi(firstNonTransferredBlock, firmwareFileChunks, imageBlockSize, firmwareFileName);
        }

        protected StatoComando TrasferimentoBlocchi(uint firstNonTransferredBlock, uint firmwareFileChunks, uint imageBlockSize, string firmwareFileName)
        {
            uint top = Math.Min(MaxNumberOfBlocksForThisSession() + firstNonTransferredBlock, firmwareFileChunks);
            for (uint currentBlockID = firstNonTransferredBlock; currentBlockID < top; currentBlockID++) //this to download the entire image in a single session
            {
                if (SessionTimeElapsed())             //this to limit the block trnsefer in a single session
                    return StatoComando.InProgress;
                uint offset = currentBlockID * imageBlockSize;
                int readResult = availableCommands.FirmwareCache.Read(firmwareFileName, offset, imageBlockSize, out byte[] blockdata);
                if (readResult != 0)
                {
                    // TODO: verificare se esiste un != 0 temporaneo
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Segment reading error {firmwareFileName} [error code {readResult}] Transfer aborted reading block n. {currentBlockID}");
                    return StatoComando.Ko;
                }
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Downloading block n. {currentBlockID}");
                //DownloadStep = "Image Blocks Transfer: #" + currentBlockID.ToString();
                DlmsReceivedData TransferResult = ImageBlockTransfer(currentBlockID, blockdata);

                //Gestione di un'eventuale ExceptionResponse
                if (TransferResult.DlmsResult == DlmsResult.ExceptionResponse)
                {
                    //Se non posso usare un eventuale FC fornito dalla Exceptionresponse, metto direttamente in KO.
                    if (!dlmsProtocolTnv.UpdateFCFromExceptionResponse)
                        return StatoComando.Ko;

                    if (!dlmsProtocolTnv.UpdateFrameCounterFromNack(TransferResult))
                        return StatoComando.Ko; //se fallisce l'estrazione del nuovo FC esco. L'ExceptionResponse era dovuta ad altro

                    //Se invece l'ExceptionResponse era dovuta al FrameCounter sbagliato e l'ho aggiornato, riprovo a trasferire il blocco
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Retry for block n. {currentBlockID} with updated FrameCounter");
                    TransferResult = ImageBlockTransfer(currentBlockID, blockdata);
                }

                //Gestione di errori generici
                if (TransferResult.DlmsResult == DlmsResult.NoAnswer || TransferResult.DlmsResult == DlmsResult.TemporaryFailure)
                {
                    // se l'apparato va in timeout (quando si scaricano molti blocchi è normale) non mi risponde alla richiesta di trasferimento blocco
                    // TODO: verificare eventuali drawback
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Exiting while downloading block n. {currentBlockID}, it will continue next time");
                    return StatoComando.InProgress;
                }
                if (TransferResult.DlmsResult != DlmsResult.Success)
                {
                    // l'apparato ha inviato una risposta negativa
                    // TODO: verificare se esiste un != Success temporaneo
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error while downloading block n. {currentBlockID}, transfer aborted");
                    return StatoComando.Ko;
                }
                ImageTransferProgress++;
            }
            return StatoComando.Ok;
        }

        protected bool SessionTimeElapsed()
        {
            if ((DateTime.UtcNow - UtcCommunicationBegin).TotalSeconds >= MaxConnectionLengthInSeconds)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Firmware update will continue next communication");
                return true;
            }
            return false;
        }

        protected uint MaxNumberOfBlocksForThisSession()
        {
            return MaxNumberOfMessagesPerDownloadSession > baseProtocol.MessageSentCounter ? 
                (uint)(MaxNumberOfMessagesPerDownloadSession - baseProtocol.MessageSentCounter) : 0;
        }

        protected virtual StatoComando ImageVerify()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Start remote verify of the transfer");
            DataParametersBuilder methodParamList = new DataParametersBuilder();
            methodParamList.AddInteger(0);
            DlmsReceivedData ReceivedData = MethodInvoke(ImageTransferID, DlmsMethodId.Method3, methodParamList.Lista);
            switch (ReceivedData.DlmsResult)
            {
                case DlmsResult.Success:
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - New Image immediately verified");
                    return StatoComando.Ok;
                case DlmsResult.TemporaryFailure:
                    //Codice rimossoper consentire un po' di attewsa prima di abbandonare
                    //LoggerManager.Info("ID {0} - Image verification process still pending", anagrafica.IDTLT);
                    //return StatoComando.InProgress;
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Image verification process started");
                    break;
                case DlmsResult.OtherReason:
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Verification process immediately failed");
                    return StatoComando.Ko;

                case DlmsResult.HardwareFault:
                case DlmsResult.ReadWriteDenied:
                case DlmsResult.ObjectUndefined:
                case DlmsResult.ObjectClassInconsistent:
                case DlmsResult.ObjectUnavailable:
                case DlmsResult.TypeUnmatched:
                case DlmsResult.ScopeOfAccessViolated:
                case DlmsResult.DataBlockUnavailable:
                case DlmsResult.LongGetAborted:
                case DlmsResult.NoLongGetInProgress:
                case DlmsResult.LongSetAborted:
                case DlmsResult.NoLongSetInProgress:
                case DlmsResult.NoAnswer:
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Unexpected result for Image activation request: '{1}'", anagrafica.IDTLT, ReceivedData.DlmsResult);
                    return StatoComando.Ko;
                default:
                    throw new ArgumentException("Unknown Dlms Image activation result: " + ReceivedData.DlmsResult);
            }
            //Codice inserito per dare un po' di tempo al processo di verifica prima di abbandonare
            DlmsImageTransferstatus status = ImageGetStatus(3, 3000); //<--- Questi valori potrebbe diventare parametri in funzione del dispositivo
            switch (status)
            {
                case DlmsImageTransferstatus.ImageTransferNotInitiated:
                case DlmsImageTransferstatus.ImageTransferInitiated:
                case DlmsImageTransferstatus.ImageActivationInitiated:
                case DlmsImageTransferstatus.ImageActivationSuccessful:
                case DlmsImageTransferstatus.ImageActivationFailed:
                case DlmsImageTransferstatus.UnknownStatus:
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - Inconsistent status after verification process: {status}");
                    return StatoComando.Ko;
                case DlmsImageTransferstatus.ImageVerificationInitiated:
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Image verification process still pending");
                    return StatoComando.InProgress;
                case DlmsImageTransferstatus.ImageVerificationSuccessful:
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - New Image verified");
                    return StatoComando.Ok;
                case DlmsImageTransferstatus.ImageVerificationFailed:
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Verification process failed");
                    return StatoComando.Ko;
                default:
                    throw new ArgumentException("Unknown Image Transefer Status" + status.ToString());
            }
        }

        protected virtual StatoComando ImageActivate()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Start remote activation of the transfer");
            DataParametersBuilder methodParamList = new DataParametersBuilder();
            methodParamList.Clear();
            methodParamList.AddInteger(0);
            DlmsReceivedData ReceivedData = MethodInvoke(ImageTransferID, DlmsMethodId.Method4, methodParamList.Lista);
            switch (ReceivedData.DlmsResult)
            {
                case DlmsResult.Success:
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - New Image immediately activated");
                    return StatoComando.Ok;
                case DlmsResult.TemporaryFailure:
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Image activation process started");
                    return StatoComando.Ok;
                case DlmsResult.OtherReason:
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Activation process immediately failed");
                    return StatoComando.Ko;
                case DlmsResult.HardwareFault:
                case DlmsResult.ReadWriteDenied:
                case DlmsResult.ObjectUndefined:
                case DlmsResult.ObjectClassInconsistent:
                case DlmsResult.ObjectUnavailable:
                case DlmsResult.TypeUnmatched:
                case DlmsResult.ScopeOfAccessViolated:
                case DlmsResult.DataBlockUnavailable:
                case DlmsResult.LongGetAborted:
                case DlmsResult.NoLongGetInProgress:
                case DlmsResult.LongSetAborted:
                case DlmsResult.NoLongSetInProgress:
                case DlmsResult.NoAnswer:
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Unexpected result for Image activation request: '{ReceivedData.DlmsResult}'");
                    return StatoComando.Ko;
                default:
                    throw new ArgumentException("Unknown Dlms Image activation result: " + ReceivedData.DlmsResult);
            }
        }

        protected virtual void ResetDownload()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Disabling transfer process");
            SendValue(ImageTransferID, DlmsAttributeId.Attr5, false);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Enabling transfer process");
            SendValue(ImageTransferID, DlmsAttributeId.Attr5, true);
        }

        protected bool? ImageTransferInitiate(string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate)
        {
            List<DlmsDataParameter> methodParamList = BuildInitiateParameter(firmwareSignature, firmwareFileLength, ActivationDate);
            DlmsReceivedData ReceivedData = MethodInvoke(ImageTransferID, DlmsMethodId.Method1, methodParamList);
            switch (ReceivedData.DlmsResult)
            {
                case DlmsResult.Success:
                    return ImageTransferInitiated();
                case DlmsResult.TemporaryFailure:
                case DlmsResult.NoAnswer:
                    return null;
                default:
                    return false;
            }
        }

        protected virtual List<DlmsDataParameter> BuildInitiateParameter(string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate)
        {
            DataParametersBuilder ParameterBuilder = new DataParametersBuilder();
            ParameterBuilder.OpenStructure();
            ParameterBuilder.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(firmwareSignature));
            ParameterBuilder.AddDoubleLongUnsigned(firmwareFileLength);
            ParameterBuilder.CloseStructure();
            return ParameterBuilder.Lista;
        }

        protected virtual DlmsReceivedData ImageBlockTransfer(uint uiCurrentBlockID, byte[] blockdata)
        {
            DataParametersBuilder MethodParamList = new DataParametersBuilder();
            MethodParamList.OpenStructure();
            MethodParamList.AddDoubleLongUnsigned(uiCurrentBlockID);
            MethodParamList.AddOctetString(blockdata);
            MethodParamList.CloseStructure();
            return MethodInvoke(ImageTransferID, DlmsMethodId.Method2, MethodParamList.Lista);
        }

        protected DlmsImageTransferstatus GetImagetransferStatus()
        {
            if (!AskValue(ImageTransferID, DlmsAttributeId.Attr6, out object Result))
                return DlmsImageTransferstatus.UnknownStatus;
            byte bResult = (byte)Result;
            return (DlmsImageTransferstatus)bResult;
        }

        protected enum DlmsImageTransferstatus
        {
            ImageTransferNotInitiated,
            ImageTransferInitiated,
            ImageVerificationInitiated,
            ImageVerificationSuccessful,
            ImageVerificationFailed,
            ImageActivationInitiated,
            ImageActivationSuccessful,
            ImageActivationFailed,
            UnknownStatus
        }

        public virtual bool EnableImageTransferProcedure()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Enabling image transfer");
            if (SendValue(DlmsObjectId.Imagetransfer, DlmsAttributeId.Attr5, true) != DlmsResult.Success)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Enabling of image transfer failed");
                return false;
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Image transfer enabled");
            return true;
        }

        protected virtual uint GetImageBlockSize()
        {
            return AskImageBlockSize();
        }
        protected uint AskImageBlockSize()
        {
            object oResult;
            if (!AskValue(ImageTransferID, DlmsAttributeId.Attr2, out oResult))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - ImageTransfer not received Attr2");
                return 0;
            }
            return (UInt32)oResult;
        }

        public virtual bool CheckDownloadStatus(DlmsDownloadMode mode, out byte[] blocksTranferredStatus, out uint firstNonTransferredBlock)
        {
            switch (mode)
            {
                case DlmsDownloadMode.WithBlockStatusCheck:
                    blocksTranferredStatus = GetImageBlocksStatus();
                    firstNonTransferredBlock = GetFirstNonTransferredBlockNumber(blocksTranferredStatus);
                    break;
                case DlmsDownloadMode.WithFirstNotTrasnferredBlock:
                    blocksTranferredStatus = null;
                    firstNonTransferredBlock = GetFirstNonTransferredBlockNumber();
                    break;
                default:
                    blocksTranferredStatus = null;
                    firstNonTransferredBlock = 0;
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - could not retrieve download progress");
                    break;
            }
            return true;
        }

        protected byte[] GetImageBlocksStatus()
        {
            object oResult;
            if (!AskValue(ImageTransferID, DlmsAttributeId.Attr3, out oResult))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - image_transferred_blocks_status attribute null or not received");
                return null;
            }
            return (byte[])oResult;
        }

        protected virtual uint GetFirstNonTransferredBlockNumber()
        {
            return AskFirstNonTransferredBlockNumber();
        }
        protected uint AskFirstNonTransferredBlockNumber()
        {
            object oResult;
            if (!AskValue(ImageTransferID, DlmsAttributeId.Attr4, out oResult))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - image_first_not_transferred_block_status null or not received");
                return 0;
            }
            return (UInt32)oResult;
        }

        /// <summary>
        /// Trova il numero del bit meno significtivo che vale 0
        /// </summary>
        /// <param name="blocksTranferredStatus">Bitstring</param>
        /// <returns>Numero d'ordine del bit a 0</returns>
        private uint GetFirstNonTransferredBlockNumber(byte[] blocksTranferredStatus)
        {
            for (uint i = 0; i < blocksTranferredStatus.Length; i++)
            {
                if (blocksTranferredStatus[i] != 0xFF)
                {
                    uint n = 0;
                    int mask = 1;
                    while ((blocksTranferredStatus[i] & mask) == 1)
                    {
                        n++;
                        mask = mask << 1;
                    }
                    return i * 8 + n;
                }
            }
            return 0;
        }

        #endregion

        #region Get requests: Objects & Values ==================================================================================

        public bool LoadValue(IStrategyResult sr, DlmsObjectId objectId, DlmsAttributeId attributeId)
        {
            object oResult;
            if (!AskValue(objectId, attributeId, out oResult))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Failed to read {objectId}/{attributeId}. (CommunicationResult:{executeResult})");
                return false;
            }
            return dlmsBaseDataManagerTnv.StoreObject(sr, objectId, attributeId, oResult);
        }

        public bool LoadValueWithDataAccessErrorHandle(IStrategyResult sr, DlmsObjectId objectId, DlmsAttributeId attributeId)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Skipping requesting {objectId}/{attributeId} for previous communication error {executeResult}");
                return false;
            }

            DlmsFullObject dlmsFO = GetDlmsFullObjectForActualDevice(objectId);

            DlmsReceivedData dlmsReceivedData = dlmsProtocolTnv.RetrieveDlmsReceivedData(dlmsFO, attributeId, anagrafica.IDTLT, ref executeResult);

            if (dlmsReceivedData == null)
                return false;

            //Se abbiamo ricevuto un DataAccessError ScopeOfAccessViolated è un possibile caso di frame counter sbagliato
            if (dlmsReceivedData.DlmsResult == DlmsResult.ScopeOfAccessViolated)
            {
                executeResult = MeterCommunicationResult.NOK_SecurityError; //Questo genererà una richiesta esplicita di frame counter
                return false;
            }

            if (dlmsReceivedData.DlmsResult != DlmsResult.Success)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Error on retriving {dlmsFO.oId} attribute {attributeId}");
                return false;
            }

            return dlmsBaseDataManagerTnv.StoreObject(sr, objectId, attributeId, dlmsReceivedData.dlmsValueAndType.value);
        }



        /// <summary>
        /// Overload per richiesta di un singolo Obis/Attr
        /// </summary>
        /// <param name="objectId">Obis</param>
        /// <param name="attributeId">Attributo</param>
        /// <param name="value">Valore in uscita</param>
        /// <returns>False se il valore ricavato è nullo</returns>
        public bool AskValue(DlmsObjectId objectId, DlmsAttributeId attributeId, out object value)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Skipping requesting {objectId}/{attributeId} for previous communication error {executeResult}");
                value = null;
                return false;
            }

            DlmsFullObject dlmsFO = GetDlmsFullObjectForActualDevice(objectId);
            value = dlmsProtocolTnv.RetrieveObjectValue(dlmsFO, attributeId, anagrafica.IDTLT, ref executeResult);

            return value != null;
        }

        /// <summary>
        /// Overload per richiesta con accesso selettivo con RANGE
        /// </summary>
        /// <param name="objectId">Obis</param>
        /// <param name="selectorObisId">Obis del selettore</param>
        /// <param name="selectorAttribId">Attributo del selettore</param>
        /// <param name="selectionStart">Inizio intervallo</param>
        /// <param name="selectionEnd">Fine intervallo</param>
        /// <param name="value">Oggetto recuperato dalla risposta</param>
        /// <returns>False se c'è un errore di comunicazione o il risultato non è Success</returns>
        public bool AskValue(DlmsObjectId objectId, DlmsObjectId selectorObisId, DlmsAttributeId selectorAttribId, object selectionStart, object selectionEnd, out object value)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Skipping requesting {objectId} with range on {selectorObisId}/{selectorAttribId} for previous communication error {executeResult}");
                value = null;
                return false;
            }

            DlmsReceivedData dlmsReceivedData = AskRangedSelectiveAccess(objectId, selectorObisId, selectorAttribId, selectionStart, selectionEnd);
            if (dlmsReceivedData == null || !dlmsReceivedData.Success)
            {
                value = null;
                return false;
            }
            value = dlmsReceivedData.dlmsValueAndType.value;
            return value != null;
        }

        /// <summary>
        /// Richiesta con accesso seletttivo basato su indice
        /// </summary>
        /// <param name="profileObisId">Obis</param>
        /// <param name="SelectionStart">Inizio intrevallo</param>
        /// <param name="SelectionEnd">Fine intervallo</param>
        /// <returns>Il DlmsReceivedData decodificato</returns>
        protected DlmsReceivedData AskIndexedSelectiveAccess(DlmsObjectId profileObisId, uint SelectionStart, uint SelectionEnd)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Skipping requesting {profileObisId} with index between {SelectionStart}/{SelectionEnd} for previous communication error {executeResult}");
                return null;
            }

            DlmsFullObject dlmsProfileFo = GetDlmsFullObjectForActualDevice(profileObisId);
            DlmsDataParameter start = GetDlmsDataParameter(SelectionStart);
            DlmsDataParameter end = GetDlmsDataParameter(SelectionEnd);
            byte[] packetRequest = dlmsProtocolTnv.GetBytesForIndexedSelectiveAccessGetRequest(dlmsProfileFo, DlmsAttributeId.Attr2, start, end);

            DlmsReceivedData DlmsData;
            (DlmsData, executeResult) = dlmsProtocolTnv.RequestTnvResponse(packetRequest, anagrafica.IDTLT);

            return DlmsData;
        }

        /// <summary>
        /// Richiesta di accesso selettivo ad un profile generic mediante obis generico di selezione
        /// </summary>
        /// <param name="profileObisId">Il profile generic da interrogare</param>
        /// <param name="selectorObisId">Obis code del campo su cui operare la selezione</param>
        /// <param name="selectorAttribId">Attributo dell'obis da usare per la selezione</param>
        /// <param name="SelectionStart">Delimitatore di inizio della selezione</param>
        /// <param name="selectionEnd">Delimitatore di fine della selezione</param>
        /// <returns>Il DlmsData decodificato</returns>
        protected DlmsReceivedData AskRangedSelectiveAccess(DlmsObjectId profileObisId, DlmsObjectId selectorObisId, DlmsAttributeId selectorAttribId, object SelectionStart, object selectionEnd)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Skipping requesting {profileObisId} with range range on {selectorObisId}/{selectorAttribId} for previous communication error {executeResult}");
                return null;
            }

            DlmsFullObject dlmsProfileFo = GetDlmsFullObjectForActualDevice(profileObisId);
            DlmsFullObject dlmsSelectorFo = GetDlmsFullObjectForActualDevice(selectorObisId);
            DlmsDataParameter start = GetDlmsDataParameter(SelectionStart);
            DlmsDataParameter end = GetDlmsDataParameter(selectionEnd);
            byte[] packetRequest = dlmsProtocolTnv.GetBytesForRangeSelectiveAccessGetRequest(dlmsProfileFo, DlmsAttributeId.Attr2, dlmsSelectorFo, selectorAttribId, start, end);

            DlmsReceivedData DlmsData;
            (DlmsData, executeResult) = dlmsProtocolTnv.RequestTnvResponse(packetRequest, anagrafica.IDTLT);

            return DlmsData;
        }

        protected DlmsDataParameter GetDlmsDataParameter(object data)
        {
            if (data == null)
                return null;


            if (data is byte unValue)
            {
                return new DlmsDataParameter(DlmsDataType.Unsigned, unValue.ToString("X"));
            }

            if (data is ushort usValue)
            {
                return new DlmsDataParameter(DlmsDataType.LongUnsigned, usValue.ToString("X"));
            }

            if (data is uint uiValue)
            {
                return new DlmsDataParameter(DlmsDataType.DoubleLongUnsigned, uiValue.ToString("X"));
            }

            return null;
        }

        /// <summary>
        /// Richiesta di accesso selettivo ad un profile generic tra due date
        /// </summary>
        /// <param name="obisId">Il profile generic da interrogare</param>
        /// <param name="SelectionStart">La data di inizio della selezione</param>
        /// <param name="SelectionEnd">La data di fine della selezione</param>
        /// <returns>Il DlmsData decodificato</returns>
        protected DlmsReceivedData AskTimedSelectiveAccess(DlmsObjectId obisId, DateTime SelectionStart, DateTime SelectionEnd)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Skipping requesting {obisId} with time range for previous communication error {executeResult}");
                return null;
            }

            DlmsFullObject dlmsSelectorFo = GetDlmsFullObjectForActualDevice(obisId);
            byte[] packetRequest = dlmsProtocolTnv.GetBytesForTimedSelectiveAccess(dlmsSelectorFo, DlmsAttributeId.Attr2, SelectionStart, SelectionEnd);

            DlmsReceivedData dlmsReceivedData;
            (dlmsReceivedData, executeResult) = dlmsProtocolTnv.RequestTnvResponse(packetRequest, anagrafica.IDTLT);

            return dlmsReceivedData;
        }

        //Metodo usato solamente nelle strategie NMS
        public int AskArrayForImmediateProcess(DlmsObjectId objectId, DlmsAttributeId attributeId, IStrategyResult sr)
        {
            DlmsFullObject dlmsFO = GetDlmsFullObjectForActualDevice(objectId);
            byte[] Request = ((DlmsProtocolTnv)baseProtocol).GetBytesForGetRequest(dlmsFO, attributeId);

            LoggerManager.Debug($"{anagrafica.IDTLT} - Asking {objectId}/{attributeId}");
            DlmsReceivedData DlmsData;
            (DlmsData, executeResult) = ((DlmsProtocolTnv)baseProtocol).RequestTnvResponse(Request, anagrafica.IDTLT);

            if (DlmsData == null || !DlmsData.Success)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Read of {objectId}/{attributeId} interrupted by error (CommunicResult={executeResult})");
                return -1;
            }
            if (DlmsData.ArrayElements == 0)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Read of {objectId}/{attributeId} reports zero elements");
                return 0;
            }
            return (dlmsBaseDataManagerTnv as NmsDlmsUniTsDataManagerTnv).ProcessPushes(DlmsData, sr) ? DlmsData.ArrayElements : -10;   //-10 per mettere un numero negativo
        }

        #endregion

        #region Richieste multiple (Get With List ove presente)  ================================================================

        protected bool IsGetWithListSupported = false;

        public int MultipleRequestStore(object[] Info, IStrategyResult sr, List<DlmsObjectDescriptor> listRequests)
        {
            if (sr == null)
                return listRequests.Count;  //Se non c'è una SR di raccolta il metodo finisce qui con successo (usato per la costruzione dei preprotetti)
            if (Info == null)
                return -1;  //Problema generico
            if (Info.Length != listRequests.Count)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - List Response contains {Info.Length} objects. The request was for {listRequests.Count}. Store process is skipped for these objects"); //Non ho le risposte a tutte le richieste)
                return 0;  //Ritorno 0 invece che lanciare un'eccezione che molto probabilmente farebbe terminare la strategia. Preferisco una gestione più 'soft'
            }
            int nElement = 0;
            for (int i = 0; i < listRequests.Count; i++)
            {
                if (Info[i] == null)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Answer to {listRequests[i].ObisCode.oId}/{listRequests[i].AttribId} is null");
                    continue;
                }
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Storing {listRequests[i].ObisCode.oId}/{listRequests[i].AttribId} as {Info[i].GetType()}");
                if (dlmsBaseDataManagerTnv.StoreObject(sr, listRequests[i].ObisCode.oId, listRequests[i].AttribId, Info[i]))
                    nElement++;
            }
            return nElement;
        }

        public object[] MultipleRequestAsk(List<DlmsObjectDescriptor> listRequests)
        {
            if (IsGetWithListSupported)
                return dlmsProtocolTnv.RetrieveObjectListValues(listRequests, anagrafica.IDTLT, ref executeResult);
            else
            {
                List<object> results = new List<object>(listRequests.Count);
                foreach (DlmsObjectDescriptor dlmsAttDesc in listRequests)
                {
                    object result = dlmsProtocolTnv.RetrieveObjectValue(dlmsAttDesc.ObisCode, dlmsAttDesc.AttribId, anagrafica.IDTLT, ref executeResult);
                    //Aggiungo il valore anche se è nullo
                    results.Add(result);

                    //Se l'ultimo scambio di pacchetti ha causato un errore, allora è inutile andare avanti
                    if (executeResult != MeterCommunicationResult.OK_OK)
                        break;
                }
                return results.ToArray();
            }
        }

        public int MultipleRequestLoad(IEnumerable<(DlmsObjectId id, DlmsAttributeId attr)> requests, IStrategyResult sr)
        {
            IEnumerable<DlmsObjectDescriptor> ListRequests = requests.Select(t => new DlmsObjectDescriptor(GetDlmsFullObjectForActualDevice(t.id), t.attr));
            object[] Info = MultipleRequestAsk(ListRequests.ToList());
            return MultipleRequestStore(Info, sr, ListRequests.ToList());
        }

        #endregion

        #region  Set Requests  ===================================================================================================

        public DlmsResult SendValue(DlmsObjectId objectId, DlmsAttributeId attributeId, Int64 value)
        {
            DlmsFullObject fo = GetDlmsFullObjectForActualDevice(objectId);
            DlmsDataType dataType = fo.oProperty.GetAttributeDataType(attributeId);
            DataParametersBuilder dataParameter = new DataParametersBuilder();
            switch (dataType)
            {
                case DlmsDataType.Integer:
                    if (value >> 8 != 0 && value >> 8 != -1)
                        throw new FormatException("Type-value mismatch: type requested is Integer (Int8) for a value of " + value.ToString());
                    dataParameter.AddInteger((sbyte)value);
                    break;
                case DlmsDataType.Long:
                    if (value >> 16 != 0 && value >> 16 != -1)
                        throw new FormatException("Type-value mismatch: type requested is Long (Int16) for a value of " + value.ToString());
                    dataParameter.AddLong((Int16)value);
                    break;
                case DlmsDataType.DoubleLong:
                    throw new NotImplementedException("Type not implemented yet (Int32)");
                //if (value >> 32 != 0 && value >> 32 != -1)
                //    throw new Exception("Type-value mismatch: type requested is DoubleLong (Int32) for a value of " + value.ToString());
                //dataParameter.AddDoubleLong((Int32)value);            <<------ Non ancora implementata
                //break;
                case DlmsDataType.Long64:
                    throw new NotImplementedException("Type not implemented yet (Int64)");
                //dataParameter.AddLong64(value);                       <<------ Non ancora implementata
                //break;
                case DlmsDataType.Unsigned:
                    if (value >> 8 != 0 && value >> 8 != -1)
                        throw new FormatException("Type-value mismatch: type requested is Unsigned (UInt8) for a value of " + value.ToString());
                    dataParameter.AddUnsigned((byte)value);
                    break;
                case DlmsDataType.LongUnsigned:
                    //throw new Exception("Type not implemented yet (UInt16)");
                    if (value >> 16 != 0 && value >> 16 != -1)
                        throw new FormatException("Type-value mismatch: type requested is LongUnsigned (UInt16) for a value of " + value.ToString());
                    dataParameter.AddLongUnsigned((UInt16)value);    //     << ------Non ancora implementata
                    break;
                case DlmsDataType.DoubleLongUnsigned:
                    if (value >> 32 != 0 && value >> 32 != -1)
                        throw new FormatException("Type-value mismatch: type requested is DoubleLongUnsigned (UInt32) for a value of " + value.ToString());
                    dataParameter.AddDoubleLongUnsigned((UInt32)value);
                    break;
                case DlmsDataType.Long64Unsigned:
                    throw new NotImplementedException("Type not implemented yet (Int64)");
                //dataParameter.AddLong64Unsigned(value);               <<------ Non ancora implementata
                //break;
                default:
                    throw new FormatException("Type mismatch: type requested is " + dataType.ToString());
            }
            return SendSetRequest(objectId, attributeId, dataParameter.Lista);
        }

        protected DlmsResult SendValue(DlmsObjectId objectId, DlmsAttributeId attributeId, bool value)
        {
            DlmsFullObject fo = GetDlmsFullObjectForActualDevice(objectId);
            DlmsDataType dataType = fo.oProperty.GetAttributeDataType(attributeId);
            if (dataType != DlmsDataType.Bool)
                throw new FormatException("Type mismatch");

            DataParametersBuilder dataParameter = new DataParametersBuilder();
            dataParameter.AddBool(value);

            return SendSetRequest(objectId, attributeId, dataParameter.Lista);
        }
        protected DlmsResult SendValue(DlmsObjectId objectId, DlmsAttributeId attributeId, string value)
        {
            DlmsFullObject fo = GetDlmsFullObjectForActualDevice(objectId);
            DlmsDataType dataType = fo.oProperty.GetAttributeDataType(attributeId);
            if (dataType != DlmsDataType.OctetString && dataType != DlmsDataType.VisibleString)
                throw new FormatException("Type mismatch");

            DataParametersBuilder dataParameter = new DataParametersBuilder();
            dataParameter.AddOctetString(value);

            return SendSetRequest(objectId, attributeId, dataParameter.Lista);
        }
        protected DlmsResult SendValue(DlmsObjectId objectId, DlmsAttributeId attributeId, DateTime value)
        {
            DlmsFullObject fo = GetDlmsFullObjectForActualDevice(objectId);
            DlmsDataType dataType = fo.oProperty.GetAttributeDataType(attributeId);
            if (dataType == DlmsDataType.DateTime)
            {
                DataParametersBuilder dataParameter = new DataParametersBuilder();
                dataParameter.AddDateTime(value);
                return SendSetRequest(objectId, attributeId, dataParameter.Lista);
            }
            if (dataType == DlmsDataType.OctetString)
            {
                DataParametersBuilder dataParameter = new DataParametersBuilder();
                dataParameter.AddOctetString(DlmsDataManagerTnv.DateTimeToCosemString(value));

                return SendSetRequest(objectId, attributeId, dataParameter.Lista);
            }
            throw new FormatException("Type mismatch");
        }
        public DlmsResult SendValue(DlmsObjectId objectId, DlmsAttributeId attributeId, ClockValue value)
        {
            DlmsFullObject fo = GetDlmsFullObjectForActualDevice(objectId);
            DlmsDataType dataType = fo.oProperty.GetAttributeDataType(attributeId);
            if (dataType == DlmsDataType.DateTime)
            {
                DataParametersBuilder dataParameter = new DataParametersBuilder();
                dataParameter.AddDateTime(value);
                return SendSetRequest(objectId, attributeId, dataParameter.Lista);
            }
            if (dataType == DlmsDataType.OctetString)
            {
                DataParametersBuilder dataParameter = new DataParametersBuilder();
                dataParameter.AddOctetString(DlmsDataManagerTnv.DateTimeToCosemString(value));

                return SendSetRequest(objectId, attributeId, dataParameter.Lista);
            }
            throw new FormatException("Type mismatch");
        }

        protected DlmsResult SendValue(DlmsObjectId objectId, DlmsAttributeId attributeId, byte[] value)
        {
            DlmsFullObject fo = GetDlmsFullObjectForActualDevice(objectId);
            DlmsDataType dataType = fo.oProperty.GetAttributeDataType(attributeId);
            if (dataType != DlmsDataType.OctetString)
                throw new FormatException("Type mismatch");

            List<DlmsDataParameter> SetParameters = new List<DlmsDataParameter>();
            SetParameters.Add(new DlmsDataParameter(dataType, StringByteHelper.ByteArrayToString(value)));

            return SendSetRequest(objectId, attributeId, SetParameters);
        }

        /// <summary>
        /// Metodo per l'invio libero di informazioni in formato testo
        /// </summary>
        /// <param name="sIDTLT">ID mostrato a log</param>
        /// <param name="objectId">Oggetto da scrivere</param>
        /// <param name="attributeId">attributo dell'oggetto da scrivere</param>
        /// <param name="value">Success in caso di set effettuato con successo</param>
        /// <returns></returns>
        protected DlmsResult SendSetRequest(DlmsObjectId objectId, DlmsAttributeId attributeId, string value)
        {
            DlmsFullObject fo = GetDlmsFullObjectForActualDevice(objectId);
            DlmsDataType dataType = fo.oProperty.GetAttributeDataType(attributeId);
            List<DlmsDataParameter> SetParameters = new List<DlmsDataParameter>();
            SetParameters.Add(new DlmsDataParameter(dataType, value));
            return SendSetRequest(objectId, attributeId, SetParameters);
        }

        public DlmsResult SendSetRequest(DlmsObjectId objectId, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Sending {objectId}/{attributeId}");
            DlmsFullObject dlmsFO = GetDlmsFullObjectForActualDevice(objectId);
            byte[] packetRequest = dlmsProtocolTnv.GetBytesForSetRequest(dlmsFO, attributeId, setParameters);

            (DlmsReceivedData Result, MeterCommunicationResult Mcr) = dlmsProtocolTnv.RequestTnvResponse(packetRequest, anagrafica.IDTLT);

            executeResult = Mcr;

            DlmsResult DlmsRes = DlmsResult.NoAnswer;
            if (Result != null)
                DlmsRes = Result.DlmsResult;

            StringBuilder Values = new StringBuilder();
            foreach (DlmsDataParameter item in setParameters)
                Values.Append(item);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Setting {Values} to {objectId}/{attributeId}: {DlmsRes}");
            return DlmsRes;
        }

        public DlmsResult SendGetRequest(IStrategyResult sr, DlmsObjectId objectId, DlmsAttributeId attributeId)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Sending {objectId}:{attributeId}");
            bool res = LoadValue(sr, objectId, attributeId);
            string result = res ? "Success" : "NoAnswer";
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Getting {objectId}/{attributeId}: {result}");
            return (DlmsResult)Enum.Parse(typeof(DlmsResult), result);
        }

        public virtual DlmsResult SendEventsGetRequest(IStrategyResult sr, DlmsObjectId objectId, DlmsAttributeId attributeId, DlmsObjectId ObjectSelectorId, UInt16 BeginFrom, UInt16 EndTo)
        {
            LoggerManager.Error($"ID {anagrafica.IDTLT} - No request done for {objectId}/{attributeId}");
            return DlmsResult.DataBlockUnavailable;  //Codice giusto?
        }

        #endregion

        #region Method invocation ===============================================================================================

        public DlmsReceivedData MethodInvoke(DlmsObjectId objectId, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Invoking method {objectId}/{methodId}");

            // Get request bytes and send the request
            DlmsFullObject dlmsFO = GetDlmsFullObjectForActualDevice(objectId);
            byte[] packetRequest = dlmsProtocolTnv.GetBytesForActionRequest(dlmsFO, methodId, methodParameters);
            (DlmsReceivedData result, MeterCommunicationResult mcr) = dlmsProtocolTnv.RequestTnvResponse(packetRequest, anagrafica.IDTLT);

            result ??= new DlmsReceivedData();   // Ensure result is never null
            executeResult = mcr;

            // Format parameters for logging
            string parametersLog = methodParameters == null
                ? "NULL PARAMETERS"
                : string.Join(",", methodParameters.Select(item => item.value));

            // Log result based on communication status
            string baseLogMessage = $"ID {anagrafica.IDTLT} - Invoked Method {objectId}/{methodId} with parameters: {parametersLog}";
            if (mcr != MeterCommunicationResult.OK_OK)
                LoggerManager.Info($"{baseLogMessage} and result {mcr}");
            else
                LoggerManager.Info($"{baseLogMessage} and result {result.DlmsResult}");

            return result;
        }

        #endregion

        #region Dbase requests ==================================================================================================

        protected bool AskDbases(IStrategyResult sr)
        {
            bool bAcquired;
            bAcquired = DBStandardAcquisition(sr);
            bAcquired |= DBCustomAcquisition();
            return bAcquired;
        }

        private bool DBStandardAcquisition(IStrategyResult sr)
        {
            bool bAcquired = false;

            foreach (DataHelper.Period period in Enum.GetValues(typeof(DataHelper.Period)))
            {
                sr.Bookmark = (period == DataHelper.Period.Day || period == DataHelper.Period.Billing) ? BookMarks.Readings : BookMarks.Traces;
                DlmsProfileElement[] elenco = dlmsBaseDataManagerTnv.ActualDBases.GetPeriodicProfiles(period);
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - {elenco.Length} DlmsObject(s) to read for {period} period");
                foreach (DlmsProfileElement profileElement in elenco)
                    //Quando il trasferimento a blocchi è consentito dai conformance bit e non è una riconnessione (segno di problemi nelle comunicazioni)
                    //procedo con la lettura  dei dati a blocchi, anziché a giorni, per migliorare le prestazioni
                    //Questo però vale solo per i dati subgiornalieri. I giornalieri li chiedo ugualmente tutti assieme
                    bAcquired |= (dlmsProtocolTnv.ContextInfo.ConformanceBit_BlockTransferWithGet || period == DataHelper.Period.Day || period == DataHelper.Period.Billing)
                        ? SendDbaseBlockRequests(profileElement)
                        : SendDbaseDailyRequests(profileElement);
            }
            return bAcquired;
        }

        protected virtual bool DBCustomAcquisition()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Base strategy has no special request to make");
            return false;
        }

        #region Metodi per richieste giornaliere ------------------------------------------------------------------------------------

        /// <summary>
        /// Richiesta dei dati del profilo. Dal più vecchio disponibile ad oggi giorno per giorno saltando i valori già letti.
        /// </summary>
        /// <param name="profileElement">Profile generic da interrogare</param>
        /// <returns>True se non ci sono stati errori</returns>
        protected bool SendDbaseDailyRequests(DlmsProfileElement profileElement)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Object ID {profileElement.Obis} (D)");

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

            int CurrentNumberOfDays = 0,        //Numero di richieste dati esaudite: da limitare per non allungare la comunicazione e la successiva scrittura dati sul DB
                OverallNumberOfRequests = 0;    //numero di richieste totali: da limitare per non allungare la comunicazione

            IEnumerable dbIterator = GetDBIterator(profileElement.Periodo);

            List<OutType> ListGrandezzeLoggate = FindGrandezzeLoggate(profileElement);

            foreach (DateTime dt in dbIterator)
            {
                bool AllAlreadyAcquired = true;
                foreach (OutType OutType in ListGrandezzeLoggate)
                {
                    if (OutType == OutType.None)
                        continue;
                    //Workaround bruttissimo per evitare che nei themis plus si perdano i totalizzatori dei giorni in cui il misuratore non comunica
                    //bool isPresent = TraceMeasures.Instance.IsMeasurePresent(anagrafica.IDTLT, outType, dt);
                    bool IsPresent = IsMeasurePresent(OutType, dt);

                    AllAlreadyAcquired &= IsPresent;
                }
                if (AllAlreadyAcquired) // up to date, no request
                {
                    //Salto alla prossima richiesta
                    continue;
                }
                OverallNumberOfRequests++; // used in case meter always answers "0000"

                //Se non recupero un giorno correttamente esco. Probabilmente c'è stato un errore temporaneo o di rete.
                //Meglio proseguire nella prossima chiamata
                if (!RetrieveDBaseData(profileElement, new DaysInterval(dt, 1)))
                    return false;

                //Altrimenti ho recuperato un giorno
                CurrentNumberOfDays++;

                //Per limitare il traffico giornaliero interrompo le letture dopo un certo numero
                //Se le richieste non hanno avuto esito positivo (caso di 0-null) le peso la metà delle altre
                if ((CurrentNumberOfDays + OverallNumberOfRequests) / 2 >= MAX_NUMBER_OF_TRACEDAYS_PER_SESSION)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Interrupt requests to save time after {CurrentNumberOfDays} days received and {OverallNumberOfRequests} days requested");
                    break;
                }
            }
            return true;
        }

        protected virtual List<OutType> FindGrandezzeLoggate(DlmsProfileElement profileElement)
        {
            return profileElement.CapturedEntity.Select(ot => ot.GrandezzaTM).ToList();
        }

        //Workaround bruttissimo per evitare che nei themis plus si perdano i totalizzatori dei giorni in cui il misuratore non comunica
        protected virtual bool IsMeasurePresent(OutType otGrandezza, DateTime date)
        {
            //return TraceMeasures.Instance.IsMeasurePresent(anagrafica.KPDR, otGrandezza, date);
            return anagrafica.Parameters.IsMeasurePresent(otGrandezza, date);
        }

        protected virtual int GetMaxDays(DateTime Today)
        {
            return MAX_DAYS_STORED;
        }

        /// <summary>
        /// Iteratore per la DailyRequest. Provvede a scegliere i giorni da richiedere (GIORNI CONVENZIONALI, per l'orario di occupa un altro metodo)
        /// </summary>
        /// <param name="dtEndTime">Ultimo giorno (da escdere)</param>
        /// <returns>Iteratore da usare nel foreach</returns>
        private IEnumerable DBSubDayIterator(DateTime dtEndTime)    //Orarie o quartoriarie
        {
            DateTime when;
            when = dtEndTime.AddDays(-GetMaxDays(dtEndTime)).Date;
            //Se questa data è precedente alla data di installazione limito le richieste
            if (when < anagrafica.DTI.Date)
            {
                when = anagrafica.DTI.Date; //IPOTESI: la DTI è la data convenzionale
            }

            while ((when < dtEndTime) || (when == dtEndTime && LOAD_TODAY_UNCOMPLETE_TRACES))
            {
                yield return when;
                when = when.AddDays(1);
            }
        }

        /// <summary>
        /// Iteratore per la DailyRequest. Provvede a scegliere i giorni da richiedere (GIORNI CONVENZIONALI, per l'orario di occupa un altro metodo)
        /// </summary>
        /// <param name="dtEndTime">Ultimo giorno (da includere)</param>
        /// <returns>Iteratore da usare nel foreach</returns>
        private IEnumerable DBDayIterator(DateTime dtEndTime)
        {
            DateTime when;
            when = dtEndTime.AddDays(-MAX_DAYS_STORED).Date;
            //Se questa data è precedente alla data di installazione limito le richieste
            if (when < anagrafica.DTI.Date) //IPOTESI: la DTI è la data convenzionale
            {
                when = anagrafica.DTI.Date.AddDays(1); //Il primo giorno da chiedere è la prima OFG *successiva* al DTI
            }

            while (when <= dtEndTime)       //Le grandezze giornaliere vanno chieste fino al giorno finale *compreso*
            {
                yield return when;
                when = when.AddDays(1);
            }
        }

        /// <summary>
        /// Iteratore per la DailyRequest. Provvede a scegliere i giorni da richiedere (GIORNI CONVENZIONALI, per l'orario di occupa un altro metodo)
        /// </summary>
        /// <param name="dtEndTime">Ultimo giorno (da includere)</param>
        /// <returns>Iteratore da usare nel foreach</returns>
        private IEnumerable DBBillingIterator(DateTime dtEndTime)
        {
            DateTime when;
            when = new DateTime(dtEndTime.Year, dtEndTime.Month, 1);
            when = when.AddMonths(-(MAX_MONTHS_STORED - 1));
            if (when < anagrafica.DTI)
            {
                when = new DateTime(anagrafica.DTI.Year, anagrafica.DTI.Month, 1);
                if (anagrafica.DTI.Day > 1)    //IPOTESI: la DTI è la data convenzionale
                    when = when.AddMonths(1);
            }

            while (when <= dtEndTime)
            {
                yield return when;
                when = when.AddMonths(1);
            }
        }

        /// <summary>
        /// Fornisce il giusto iteratore per la DailyRequest in funzione del periodo, fino alla data attuale
        /// </summary>
        /// <param name="period">Periodo del db</param>
        /// <returns>Iteratore da usare nel foreach</returns>
        protected IEnumerable GetDBIterator(DataHelper.Period period)
        {
            DateTime endDay = dlmsBaseDataManagerTnv.BaseTime.ConvertLocalToRemoteTime(DateTime.Now);
            //Determinazione ultimo giorno in base all'ora della richiesta
            endDay = dlmsBaseDataManagerTnv.BaseTime.ConvertRemoteToConventionalTime(endDay).Date;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - EndDay for Iterator is {endDay} ");
            switch (period)
            {
                case DataHelper.Period.Billing:                //Scorre le date di mese in mese
                    return DBBillingIterator(endDay);
                case DataHelper.Period.Day:                    //Scorre le date di giorno in giorno fermandosi ad oggi
                    return DBDayIterator(endDay);
                case DataHelper.Period.Hour:                   //Scorre le date di giorno in giorno fermandosi a ieri
                case DataHelper.Period.QuarterHour:
                    return DBSubDayIterator(endDay);
                default:
                    throw new InvalidOperationException("Impossible to get here");
            }
        }

        #endregion

        #region Metodi per richieste a blocchi --------------------------------------------------------------------------------------

        /// <summary>
        /// Richiesta dei dati del profilo. Saltando i valori già letti vengono chiesti gli interi intervalli mancanti (sfrutta la trasmissione a blocchi).
        /// </summary>
        /// <param name="sr">Contenitore per inserire i risultati</param>
        /// <param name="objectId">OBIS code dell'oggetto da interrogare</param>
        /// <returns>True se non ci sono stati errori</returns>
        protected bool SendDbaseBlockRequests(DlmsProfileElement profileElement)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Object ID {profileElement.Obis} (B)");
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

            List<DaysInterval> diMissingDaysList = blockRequestHelper.getDaysIntervalListForRequest(profileElement);
            foreach (DaysInterval daysInterval in diMissingDaysList)
            {
                if (!RetrieveDBaseData(profileElement, daysInterval)) //Simone: in caso di fallimento meglio uscire e far ripartire la comunicazione?
                    return false;
            }
            return (diMissingDaysList.Count > 0); //TODO Simone: verificare se non sia meglio ritornare il valore True
        }

        #endregion

        #region Metodi comuni ai due tipi di richieste ------------------------------------------------------------------------------

        /// <summary>
        /// Recupero records per il post-processing da ProfileGeneric con accesso selettivo
        /// </summary>
        /// <param name="profileElement">Profile generic da interrogare</param>
        /// <param name="daysInterval">Intervallo di giorni convenzionali richiesti</param>
        /// <returns>True se ho recuperato l'intervallo specificato, false altrimenti.</returns>
        protected bool RetrieveDBaseData(DlmsProfileElement profileElement, DaysInterval daysInterval)
        {
            DateTime dtStartTime, dtEndTime;

            dlmsBaseDataManagerTnv.GetDeviceTimeInterval(profileElement.Periodo, daysInterval, out dtStartTime, out dtEndTime);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking {profileElement.Obis} for records between {dtStartTime} and {dtEndTime}");

            bool DataAcquired = ReadSelection(profileElement.Obis, dtStartTime, dtEndTime);

            if (DataAcquired)
            {
                UpdateTraceMeasures(profileElement, dtStartTime, dtEndTime); //Per una TraceMeasures contenente i giorni standard
            }
            return DataAcquired;
        }

        /// <summary>
        /// Esegue una richiesta con accesso selettivo. Aggiunge i dati ricavati agli elementi per il postprocess.
        /// </summary>
        /// <param name="obis">Obis del profile</param>
        /// <param name="dtStartTime">Inizio intervallo di tempo</param>
        /// <param name="dtEndTime">Fine intervallo di tempo</param>
        /// <returns>True se idati vengono considerati letti (se li abbiamo ottenuti dal dispositivo oppure se il dispositivo ci risponde con un errore permanente alla richiesta: non ha i dati e non li avrà mai),
        /// False altrimenti.</returns>
        protected bool ReadSelection(DlmsObjectId obis, DateTime dtStartTime, DateTime dtEndTime)
        {
            DlmsReceivedData DlmsData = AskWithSelection(obis, dtStartTime, dtEndTime);

            if (DlmsData == null)
                return false;

            //Se ho dei dati che sono in forma di un aggregato (array,structure,compactarray) li aggiungo agli elementi da processare e ritorno true
            if (DlmsData.Success && DlmsData.ArrayElements >= 0)
            {
                //Occorre memorizzare anche l'array vuoto perché indica la non diponibilità del dato, se non venisse salvato si ipotizzerebbe che non sia stato richiesto e verrebbe richiesto nuovamente la prossima volta
                //I parametri temporali di limitazione della richiesta vengono memorizzati per poter essere utilizzati in seguito
                dlmsBaseDataManagerTnv.ElementsForPostProcess.Add(PrepareUnitForPostProcess(obis, dtStartTime, dtEndTime, DlmsData));
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - {DlmsData.ArrayElements} elements array arrived");
                return true;
            }
            //Se l'errore non è temporaneo, suppongo che i dati siano irrecuperabili, ritorno comunque true, senza aggiungere al postprocess
            if (!IsTemporaryFault(DlmsData.DlmsResult))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Effettua una richiesta selettiva basata sul tempo
        /// </summary>
        /// <param name="obis">Obis</param>
        /// <param name="dtStartTime">Timestamp inizio intervallo</param>
        /// <param name="dtEndTime">Timestamp fine intervallo</param>
        /// <returns>Il DlmsReceivedData decodificato</returns>
        protected virtual DlmsReceivedData AskWithSelection(DlmsObjectId obis, DateTime dtStartTime, DateTime dtEndTime)
        {
            return AskTimedSelectiveAccess(obis, dtStartTime, dtEndTime);
        }

        /// <summary>
        /// Preparazione pacchetto di informazioni per il post-processing
        /// </summary>
        /// <param name="obisId">Oggetto richiesto da inserire nel pacchetto di post-process</param>
        /// <param name="SelectionBegin">Data di inizio selezione</param>
        /// <param name="SelectionEnd">Data di fine selezione</param>
        /// <param name="dlmsReceivedData">Dati ricevuti dal meter da inserire nel pacchetto di post process</param>
        /// <returns></returns>
        protected virtual DlmsPostProcessUnitTnv PrepareUnitForPostProcess(DlmsObjectId obisId, DateTime SelectionBegin, DateTime SelectionEnd, DlmsReceivedData dlmsReceivedData)
        {
            DlmsRequestData rd = new DlmsRequestData(obisId);
            rd.AddParameter(DlmsDataType.VisibleString, SelectionBegin.ToString());
            rd.AddParameter(DlmsDataType.VisibleString, SelectionEnd.ToString());
            return new DlmsPostProcessUnitTnv(rd, dlmsReceivedData);
        }

        /// <summary>
        /// Aggiornamento della TraceMeasures in base ai dati appena ricevuti
        /// </summary>
        /// <param name="profileElement">Profile generic interrogato</param>
        /// <param name="dtStart">Inizio della selezione in orario del meter</param>
        /// <param name="dtEnd">Fine della selezione in orario del meter</param>
        protected virtual void UpdateTraceMeasures(DlmsProfileElement profileElement, DateTime dtStart, DateTime dtEnd)
        {
            foreach (CapturedEntityDescriptor outType in profileElement.CapturedEntity)
            {
                if (outType.GrandezzaTM != OutType.None)
                {
                    if (profileElement.Periodo == DataHelper.Period.Billing)
                    {
                        //Se il giorno di fine è il 1° del mese successivo, ci fermiamo nella UpdateTM al 31
                        //è necessario perchè negli elettrici il range per i DFA è del tipo 240501 00:00:00-240531 23:59:59.
                        //Invece nel gas l'intervallo è 240501 06:00:00-240601 5:59:59.
                        dtEnd = dtEnd.AddDays(-1);
                        dtEnd = CalendarHelper.LastDayOfMonth(dtEnd);
                        for (DateTime Ciclo = CalendarHelper.FirstDayOfMonth(dtStart); Ciclo <= dtEnd; Ciclo += TimeSpan.FromDays(1))
                            anagrafica.Parameters.MeasureAcquired(outType.GrandezzaTM, Ciclo);
                    }
                    else
                    {
                        for (DateTime dt = dtStart.Date; dt < dtEnd.AddSeconds(1).Date; dt += TimeSpan.FromDays(1))
                            anagrafica.Parameters.MeasureAcquired(outType.GrandezzaTM, dt);
                    }
                }
            }
        }

        #endregion

        #endregion

        #region EventLog requests ===============================================================================================

        /// <summary>
        /// Updates the event mapper based on the provided strategy result, checking the firmware version.
        /// </summary>
        /// <remarks>This method is intended to be overridden in derived classes to provide custom
        /// behavior for updating the event mapper. By default, this method performs no action.</remarks>
        /// <param name="sr">The strategy result used to conditionally update the event mapper. This parameter cannot be null.</param>
        protected virtual void UpdateEventMapperConditioned(IStrategyResult sr)
        {
            //do nothing by default
        }

        /// <summary>
        /// Interrogazione di tutte le possibili sorgenti di eventi elencate nell'apposita lista
        /// </summary>
        /// <param name="sr">Contenitore per i risultati</param>
        /// <returns>Numero di nuovi eventi letti</returns>
        public int AskEventLogs(IStrategyResult sr)
        {
            UpdateEventMapperConditioned(sr);

            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Method not executed for previous error {executeResult}");
                return 0;
            }
            sr.Bookmark = BookMarks.Events;
            int iResult = 0;
            foreach (DlmsDataManagerTnv.DlmsLogSourceInfo logSource in dlmsBaseDataManagerTnv.ActualLogSources)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking event logs from source {logSource.EventType}");
                uint last_known = codeves.GetLastKnown(logSource.EventType);
                int x = AskSingleEventLog(sr, logSource.LogObjId, ref last_known);
                if (x > 0)
                    iResult += x;
                codeves.SetLastKnown(logSource.EventType, last_known);  //questo set potrebbe essere reso superfluo dal controllo generale in fase di PP
            }
            return iResult;
        }

        protected int AskSingleEventLog(IStrategyResult sr, DlmsObjectId logProfileId, ref uint LastLoadedCodeve)
        {
            DateTime tmp = EpochLibrary.Millenniumm.ToDateTime(LastLoadedCodeve);
            int result = AskSingleEventLogByTime(logProfileId, ref tmp);
            LastLoadedCodeve = EpochLibrary.Millenniumm.FromDateTime(tmp);
            return result;
        }

        protected int AskSingleEventLogByTime(DlmsObjectId logProfileId, ref DateTime LastLoadedCodeve)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Method not executed for previous error {executeResult}");
                return -3;
            }
            DateTime dtSelectiveaccessStart;
            dtSelectiveaccessStart = (anagrafica.DTI.Date > LastLoadedCodeve) ? anagrafica.DTI.Date : LastLoadedCodeve.AddSeconds(1);

            string message = $"ID {anagrafica.IDTLT} - Installation date: {anagrafica.DTI.Date:dd/MM/yyyy}; date of last event locally retrieved: {LastLoadedCodeve:dd/MM/yyyy HH:mm:ss}; starting date: {dtSelectiveaccessStart:dd/MM/yyyy HH:mm:ss}";
            LoggerManager.Debug(message);

            DateTime localTimeOfRequest = dlmsBaseDataManagerTnv.BaseTime.ConvertLocalToDeviceTime(DateTime.Now);
            dtSelectiveaccessStart = dlmsBaseDataManagerTnv.BaseTime.ConvertRemoteToDeviceTime(dtSelectiveaccessStart);

            DlmsReceivedData RecvData = AskEventsByTime(logProfileId, dtSelectiveaccessStart, localTimeOfRequest);
            if (RecvData == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - No answer to event request");
                return 0;
            }
            else if (!RecvData.Success)
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Data access error report: {RecvData.DlmsResult}");
            else if (RecvData.ArrayElements < 0)
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Received answer for Event request is NOT an array!");
            else if (RecvData.ArrayElements == 0)
                LoggerManager.Info($"ID {anagrafica.IDTLT} - No new events occurred");
            else
            {
                //La seguente assegnazione potrebbe causare perdite di dati nel caso che gli orologi (del SAC e del dispositivo) siano fuori sincronia
                //Potrei infatti avere fatto una richiesta con un orario ancora non avvenuto nel dispositivo e dare per scontato di avere ricevuto
                //tutti log fino ad ora metre un evento che accade adesso nel dispositivo verrebbe ad avere un orario passato e quindi non lo richiederei più
                //Questo valore viene poi riassegnato in base ai valori presenti nel DB al rinnovo della PDCCache
                LastLoadedCodeve = localTimeOfRequest;    //Praticamete è stato aggiornato ad adesso
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Received an array of {RecvData.ArrayElements} event(s)");
                dlmsBaseDataManagerTnv.EventsForPostProcess.Add(PrepareUnitForPostProcess(logProfileId, dtSelectiveaccessStart, localTimeOfRequest, RecvData));
            }
            return RecvData.ArrayElements;
        }

        protected virtual DlmsReceivedData AskEventsByTime(DlmsObjectId logProfileId, DateTime dtSelectiveAccessStart, DateTime dtSelectiveAccessEnd)
        {
            return AskTimedSelectiveAccess(logProfileId, dtSelectiveAccessStart, dtSelectiveAccessEnd);
        }

        #endregion

        #region Command processing ==============================================================================================

        protected bool SendCommands(IStrategyResult sr, DLMSCommandsFromMDMTnv CommandEncoder)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                sr.Bookmark = BookMarks.Commands;
                if (availableCommands.IsEmpty)
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - No commands to send");
                    return false;
                }

                bool retVal;
                retVal = GroupAndSendCommands(sr, CommandEncoder, availableCommands.News, CommandQueue.Inbox);
                retVal |= GroupAndSendCommands(sr, CommandEncoder, availableCommands.Runnings, CommandQueue.Running);
                availableCommands.SetResult(sr.CommandResults);
                return retVal;
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - No commands to send for previous errors");
                return false;
            }
        }

        //se ci sono comandi da eseguire il valore ritornato sarà sempre true per comunicarne l'esito, a prescindere da quale esso sia
        //se invece non ci cono comandi da eseguire il valore ritornato sarà sempre false
        protected bool GroupAndSendCommands(IStrategyResult sr, DLMSCommandsFromMDMTnv CommandEncoder, List<StrategyCommand> commands, CommandQueue queue)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {sr.IDTLT} - Command phase for {queue} queue skipped for {executeResult}");
                return false;
            }

            int cnt = commands.Count;
            LoggerManager.Debug($"ID {sr.IDTLT} - The {queue} queue contains {cnt} commands");
            if (cnt == 0)
                return false;
            try
            {
                cmdQueue = queue;
                List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commands);
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Detected {commandsGroups.Count} commands group(s) to execute");
                foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
                {
                    if (IsCommunicationBroken)
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} - Stop sending commands for TimeOut: {commandsGroups.Count - (sr.CommandResults?.Count ?? 0)} commands delayed");
                        break;
                    }
                    string ErrorMsg;
                    MeterCommandResult commandResult = new MeterCommandResult();
                    commandResult.DataExe = dlmsBaseDataManagerTnv.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
                    commandResult.Ticket = commandsGroup.Ticket;
                    commandResult.Esito = SendSingleTicketCommands(sr, CommandEncoder, commandsGroup, out ErrorMsg);
                    commandResult.FailureRson = ErrorMsg;
                    if (commandResult.Esito == StatoComando.Timeout)
                    {
                        LoggerManager.Error($"ID {anagrafica.IDTLT} - Command {commandResult.Ticket} in Timeout");
                        executeResult = MeterCommunicationResult.NOK_HostNotResponding;
                        break;
                    }
                    else
                    {
                        if (commandResult.Esito != StatoComando.Pending)
                            sr.CommandResults.Add(commandResult);
                        else
                            LoggerManager.Info($"ID {anagrafica.IDTLT} - Command {commandResult.Ticket} delayed");
                    }
                }
                return true;
            }
            finally
            {
                cmdQueue = null;
            }
        }

        protected virtual StatoComando SendSingleTicketCommands(IStrategyResult sr, DLMSCommandsFromMDMTnv CommandEncoder, TicketStrategyCommandsCouple commandsGroup, out string ErrorMsg)
        {
            if (commandsGroup.Commands.Count == 0)
            {
                ErrorMsg = "No commands to execute";
                return StatoComando.Ko;
            }
            ErrorMsg = string.Empty;
            StatoComando tmpEsito = StatoComando.Ko;
            StatoComando tmpEsitoParziale = StatoComando.Ok;
            foreach (StrategyCommand sc in commandsGroup.Commands)
            {
                PerformingCommand = commandsGroup.Ticket;
                //Ogni comando potrebbe essere implementato tramite più istruzioni
                List<DlmsRequestData> lRequests = CommandEncoder.Encode(sc);
                if (lRequests == null)
                {
                    LoggerManager.Info($"ID {sr.IDTLT} - Ticket {commandsGroup.Ticket}: {CommandEncoder.ErrorMessage}");
                    if (CommandEncoder.ErrorMessage == null)
                        LoggerManager.Warn($"ID {sr.IDTLT} - WARNING: error description not available");
                    else if (CommandEncoder.ErrorMessage.Length == 0)
                        LoggerManager.Warn($"ID {sr.IDTLT} - WARNING: error description empty");
                    else
                        ErrorMsg = CommandEncoder.ErrorMessage.Split('\n')[0];
                    return StatoComando.Ko;
                }
                tmpEsito = StatoComando.Pending;    //Valore ritornato in caso di lRequests.Count == 0 (non verrà aggiornato il DB)
                for (int i = 0; i < lRequests.Count; i++)
                {
                    try
                    {
                        if (IsCommunicationBroken && !lRequests[i].GoOn)
                        {
                            LoggerManager.Info($"Id {sr.IDTLT} - Remaining {lRequests.Count - i} requests skipped for communication break");
                            break;
                        }
                        tmpEsito = lRequests[i] is DlmsGetRequestData DlmsData ? DlmsData.PerformRequest(sr, this) : lRequests[i].PerformRequest(sr.IDTLT, this);
                        if (tmpEsito == StatoComando.Ok)
                        {
                            if (ForceAskStatusValve)
                            {
                                if (sc.Key == "DISCONNECT_CONTROL" && SACUtils.UnpackDateTime(sc.Value.Split(';')[2]).Value < DateTime.Now)
                                    sr.ComunicInfo.informations = sr.ComunicInfo.parameters = ComInfo.PeriodicDataRead.Booked;
                            }

                            LoggerManager.Info($"ID {sr.IDTLT} - Ticket {commandsGroup.Ticket}: performed {lRequests[i]} with result: OK");
                            //Se previsto, dopo l'esecuzione con successo di un comando, si attende il tempo di assestamento
                            if (lRequests[i].WaitTimePost != TimeSpan.Zero)
                            {
                                LoggerManager.Debug($"ID {sr.IDTLT} - Ticket {commandsGroup.Ticket}: waiting relax time of {lRequests[i].WaitTimePost}");
                                System.Threading.Thread.Sleep(lRequests[i].WaitTimePost);
                            }
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {sr.IDTLT} - Ticket {commandsGroup.Ticket}: performed {lRequests[i]} with result: {tmpEsito}");
                        }
                    }
                    catch (Exception e)
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT} - {e.Message}- {e.StackTrace}");
                    }
                    finally
                    {
                        //Simone: non sapendo se è stato eseguito un dwnld effettuo una copia del progress, non dovrebbe cmq fare male. Vale anche per il broadcast
                        if (ImageTransferProgress?.IsRunning == true)
                        {
                            sr.MeterInfo.DownloadStatus = ImageTransferProgress.ToString();
                            anagrafica.DLWFST = sr.MeterInfo.DownloadStatus; //Per aggiornare la DTM in cache, utile per appoggiare informazioni extra per il riempimento dei pacchetti mancanti
                            LoggerManager.Debug($"ID {sr.IDTLT} Download status: {sr.MeterInfo.DownloadStatus}");
                        }
                    }
                    //Basta un fallimento sulla singola esecuzione per far fallire un comando e quindi un ticket, ma non sempre
                    if (tmpEsito == StatoComando.Ko || tmpEsito == StatoComando.Timeout)
                    {
                        //In alcuni casi, anche se un comando fallisce, bisogna comunque eseguire i successivi (ad esempio se occorre riportare il device in Stato Configurato)
                        if (lRequests[i].GoOn)
                        {
                            //Comunque il comando deve avere come esito KO perchè almeno uno è fallito
                            tmpEsitoParziale = tmpEsito;
                        }
                        else
                        {
                            string fail_response = (lRequests[i].Result != DlmsResult.Success) ? lRequests[i].Result.ToString() : tmpEsito.ToString();
                            ErrorMsg = $"Result for '{lRequests[i]}' is: {fail_response}";
                            break;
                        }
                    }
                }
                PostExecutionActions(sc, ref tmpEsito, ref ErrorMsg);
            }
            PerformingCommand = null;
            return (tmpEsitoParziale != StatoComando.Ok) ? tmpEsitoParziale : tmpEsito;
        }

        /// <summary>
        /// Esegue delle azioni dopo aver eseguito un comando, utile per una rilettura del parametro appena scritto
        /// </summary>
        /// <param name="Request"></param>
        public virtual void PostExecutionActions(StrategyCommand Sc, ref StatoComando tmpEsito, ref string ErrorMsg)
        {
            ;
        }

        protected virtual void PreSetFirmwareUpdateParameters()
        {
            //Impostazioni di sicurezza
            MaxNumberOfMessagesPerDownloadSession = 5000;
            MaxConnectionLengthInSeconds = 7200;
            //La dimensione del pacchetto è ricavata dal metodo GetImageBlockSize() che è implementato in base alla strategia
        }

        public StatoComando ImageTransfer(string sIDTLT, List<DlmsDataParameter> lParamList)
        {
            PreSetFirmwareUpdateParameters();

            DateTime ActivationDate = DlmsDataManagerTnv.CosemOctetStringToDateTime(lParamList[2].value);
            StatoComando result = DownloadFirmware(sIDTLT, lParamList[0].value, lParamList[1].value, ActivationDate, lParamList[3].value);

            //Gabriele (29/07/2016): se ho un timeout durante il trasferimento firmware, forzo lo stato a "Pending"
            //(la lettura di "image transfer status" in timeout provocava comando con esito Ko)
            if (executeResult == MeterCommunicationResult.NOK_HostNotResponding || executeResult == MeterCommunicationResult.NOK_HostDisconnected)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - A timeout occurred during firmware download: keep procedure running");
                result = StatoComando.InProgress;
            }

            if (result != StatoComando.InProgress && ImageTransferProgress != null)
                ImageTransferProgress.Clear();
            return result;
        }

        #endregion

        #region DateTime ========================================================================================================


        protected virtual void AdjustClock(IStrategyResult sr)
        {

            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Method not executed for previous error {executeResult}");
                return;
            }
            sr.Bookmark = BookMarks.Clock;
            try
            {
                ClockValue cvDeviceTime = ReadDateTimeFromDevice();
                if (cvDeviceTime == null)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - DateTime object invalid or not received, unable to adjust clock");
                    sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
                    return;
                }
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Received clock {cvDeviceTime}");

                CheckTMZ(cvDeviceTime);
                sr.InternalInfo.clockValue = new ClockValue(cvDeviceTime);

                //Calcolo differenza tra i due orari
                TimeSpan tsDifference = GetClockOffset(cvDeviceTime);
                sr.MeterInfo.ClockDisplacement = tsDifference.TotalSeconds;
                //In base alla differenza eseguo per l'azione adeguata secodo lo standard CTR
                if (tsDifference.Duration() < TimeLimitToSkipSetClock.Lower)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Time difference ({tsDifference.Duration().TotalMinutes:0.0} minutes) too low, do nothing");
                }
                else if (tsDifference.Duration() > TimeLimitToSkipSetClock.Upper)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Time difference ({tsDifference.Duration().TotalMinutes:0.0} minutes) too high, unable to be remotely set");
                    sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
                }
                else
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Time difference ({tsDifference.Duration().TotalMinutes:0.0} minutes) in range to be set");
                    if (!Syncronize(TimeSpan.Zero))
                    {
                        sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Could not adjust Clock value: {ex.Message}", ex);
                sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
            }
        }

        /// <summary>
        /// Lettura dell'orario dal dispositivo
        /// </summary>
        /// <returns>Parametri dell'ora</returns>
        protected virtual ClockValue ReadDateTimeFromDevice()
        {
            object result;
            AskValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, out result);
            return DlmsDataManagerTnv.CosemOctetStringToClockValue((byte[])result);
        }

        #region Clock handler - Classi virtuali per consentire l'override da parte delle strategie dei dispositivi non conformi

        /// <summary>
        /// calcolo dello sfasamento dell'orologio del dispositivo
        /// </summary>
        /// <param name="cvDeviceTime">Orario del dispositivo</param>
        /// <returns></returns>
        protected virtual TimeSpan GetClockOffset(ClockValue cvDeviceTime)
        {
            return DateTimeOffset.UtcNow - dlmsBaseDataManagerTnv.BaseTime.ConvertDeviceToUTC(cvDeviceTime.When);
        }

        protected bool SetTMZ(ClockValue cvDeviceTime) //Il parametro è tutto il ClockValue anziché il solo GMT per dar modo ad eventuali override di processare adeguatamente
        {
            Int16 time_zone = GetTimeZone(cvDeviceTime);
            try
            {
                return SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr3, time_zone) == DlmsResult.Success;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Could not adjust Time Zone: {ex.Message}", ex);
            }
            return false;
        }

        public virtual Int16 GetTimeZone(ClockValue cv)
        {
            return GetTimeZoneAsTmz(cv);
        }

        /// <summary>
        /// Calcolo dell'attributo 3 del Clock secondo il DLMS
        /// </summary>
        /// <param name="cv">Estremi per il recupero del TMZ</param>
        /// <returns>Minuti di scostamento da UTC</returns>
        protected static Int16 GetTimeZoneAsTmz(ClockValue cv) //Dipende solo dal fuso geografico, corrisponde allo scostamente dell'ora locale STANDARD da UTC
        {
            return (Int16)(cv.Gmt * 60);
        }

        /// <summary>
        /// Calcolo dell'attributo 3 del Clock secondo UNI/TS
        /// </summary>
        /// <param name="cv">Estremi per il recupero del TMZ</param>
        /// <returns>Minuti di scostamento da UTC</returns>
        protected static Int16 GetTimeZoneAsDeviation(ClockValue cv) //Dipende anche dal DST, corrisponde allo scostamente dell'ora locale CORRENTE da UTC
        {
            return (Int16)(cv.Gmt * 60 + (cv.IsLegal ? 60 : 0));
        }


        protected virtual bool CheckTMZ(ClockValue cvDeviceTime)
        {
            if (cvDeviceTime.Gmt == DlmsDataManagerTnv.NOT_SPECIFIED_GMT_DEVIATION)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Device clock deviation undefined: assuming the anagrafica value");
                cvDeviceTime.Gmt = dlmsBaseDataManagerTnv.BaseTime.TMZ;
            }
            else
            {
                if (cvDeviceTime.Gmt != dlmsBaseDataManagerTnv.BaseTime.TMZ)
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Incorrect device timezone found: {cvDeviceTime.Gmt}. Setting the anagrafica value: {dlmsBaseDataManagerTnv.BaseTime.TMZ}");
                    cvDeviceTime.Gmt = dlmsBaseDataManagerTnv.BaseTime.TMZ;
                    return SetTMZ(cvDeviceTime);
                }
            }
            return true;
        }

        public virtual ClockValue GetTimeForSync(TimeSpan offset)
        {
            ClockValue ResultTime = new ClockValue();
            ResultTime.When = dlmsBaseDataManagerTnv.BaseTime.ConvertLocalToDeviceTime(DateTime.Now + offset);
            ResultTime.Gmt = dlmsBaseDataManagerTnv.BaseTime.TMZ; //Costrizione! TMZ del fuso uguale al TMZ impostato sul Device
            ResultTime.IsLegal = dlmsBaseDataManagerTnv.BaseTime.IsDeviceDst(ResultTime.When);
            return ResultTime;
        }

        #endregion

        protected virtual bool Syncronize(TimeSpan offset)
        {
            ClockValue TimeToSet = GetTimeForSync(offset);
            return (SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, TimeToSet) == DlmsResult.Success);
        }

        protected bool CheckAutomaticDST(IStrategyResult sr)
        {
            LoadValue(sr, DlmsObjectId.Date_Time, DlmsAttributeId.Attr8);
            if (!sr.CurrentDeviceConfiguration.AutomaticDSTHandling.HasValue)
                return false;
            if (sr.CurrentDeviceConfiguration.AutomaticDSTHandling == (anagrafica.DST != DSTValue.Disabled))
                return true;
            return SetAutomaticDST(sr);
        }

        protected bool SetAutomaticDST(IStrategyResult sr)
        {
            switch (dlmsBaseDataManagerTnv.BaseTime.RemoteZoneCode)
            {
                case TimeZoneHelper.Zone.China_Standard_Time:
                    LoggerManager.Debug($"ID {sr.IDTLT} - Disabling automatic DST handling (Type 'D')");
                    return (SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr8, false) == DlmsResult.Success);
                case TimeZoneHelper.Zone.West_Europe_Standard_Time:
                    LoggerManager.Debug($"ID {sr.IDTLT} - Setting automatic DST handling to comply with EC standard (Type 'E')");
                    //Begin
                    if (SendSetRequest(DlmsObjectId.Date_Time, DlmsAttributeId.Attr5, "FFFF03FE0702000000800000") != DlmsResult.Success)
                        return false;
                    //End
                    if (SendSetRequest(DlmsObjectId.Date_Time, DlmsAttributeId.Attr6, "FFFF0AFE0703000000800000") != DlmsResult.Success)
                        return false;
                    //Deviation
                    //if (SendValue(sr.IDTLT, DlmsObjectId.Date_Time, DlmsAttributeId.Attr7, (sbyte)60) == DlmsResult.NoAnswer)  //Itron CIG ritorna Read/Write Denied, voglio proseguire lo stesso ...
                    if (SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr7, 60) == DlmsResult.NoAnswer)  //Itron CIG ritorna Read/Write Denied, voglio proseguire lo stesso ...
                        return false;
                    //Enable
                    if (SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr8, true) != DlmsResult.Success)
                        return false;
                    return true;
                default:
                    LoggerManager.Warn($"ID {sr.IDTLT} - DST handling for zone '{dlmsBaseDataManagerTnv.BaseTime.RemoteZoneCode}' is unknown");
                    break;
            }
            return false;
        }

        #endregion

        #region Periodiche  =====================================================================================================

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>
                {
                    (DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2),
                    (DlmsObjectId.Diagnostic_shortformat, DlmsAttributeId.Attr2)
                };
                MultipleRequestLoad(Requests, sr);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - base virtual method not executed for '{executeResult}' error");
            }
        }

        #endregion

        #region Utility per i comandi

        public DlmsValueAndType[] AskForDestinationList()
        {
            MeterCommunicationResult dummyRes = MeterCommunicationResult.OK_OK;

            DlmsFullObject dlmsFO = GetDlmsFullObjectForActualDevice(DlmsObjectId.AutoConnect);

            return dlmsProtocolTnv.RetrieveObjectValue(dlmsFO, DlmsAttributeId.Attr6, IDTLT, ref dummyRes) as DlmsValueAndType[];
        }

        #endregion

        #region Preprotected Packets

        /// <summary>
        /// Metodo equivalente alla AskRangedSelectiveAccess, ma usato per la creazione dei preprotetti perchè non aspetta la risposta.
        /// Richiesta di accesso selettivo ad un profile generic mediante obis generico di selezione
        /// </summary>
        /// <param name="profileObisId">Il profile generic da interrogare</param>
        /// <param name="selectorObisId">Obis code del campo su cui operare la selezione</param>
        /// <param name="selectorAttribId">Attributo dell'obis da usare per la selezione</param>
        /// <param name="SelectionStart">Delimitatore di inizio della selezione</param>
        /// <param name="SelectionEnd">Delimitatore di fine della selezione</param>
        /// <param name="dlmsReceivedData">La risposta ottenuta</param>
        /// <returns>-2: Errore nella comunicazione; -1: Risposta non Array; altrimenti il numero di elementi dell'Array</returns>
        public MeterCommunicationResult PreprotectedForRangedSelectiveAccess(DlmsObjectId profileObisId, DlmsObjectId selectorObisId, DlmsAttributeId selectorAttribId, object SelectionStart, object SelectionEnd)
        {

            DlmsFullObject dlmsProfileFo = GetDlmsFullObjectForActualDevice(profileObisId);
            DlmsFullObject dlmsSelectorFo = GetDlmsFullObjectForActualDevice(selectorObisId);
            DlmsDataParameter start = GetDlmsDataParameter(SelectionStart);
            DlmsDataParameter end = GetDlmsDataParameter(SelectionEnd);
            byte[] packetRequest = dlmsProtocolTnv.GetBytesForRangeSelectiveAccessGetRequest(dlmsProfileFo, DlmsAttributeId.Attr2, dlmsSelectorFo, selectorAttribId, start, end);

            return dlmsProtocolTnv.SendPreprotected(packetRequest);
        }

        /// <summary>
        /// Metodo equivalente alla AskTimedSelectiveAccess, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="obisId"></param>
        /// <param name="SelectionStart"></param>
        /// <param name="SelectionEnd"></param>
        /// <param name="dlmsReceivedData"></param>
        /// <returns></returns>
        protected MeterCommunicationResult PreprotectedAskTimedSelectiveAccess(DlmsObjectId obisId, DateTime SelectionStart, DateTime SelectionEnd)
        {
            DlmsFullObject dlmsSelectorFo = GetDlmsFullObjectForActualDevice(obisId);
            byte[] packetRequest = dlmsProtocolTnv.GetBytesForTimedSelectiveAccess(dlmsSelectorFo, DlmsAttributeId.Attr2, SelectionStart, SelectionEnd);

            return dlmsProtocolTnv.SendPreprotected(packetRequest);
        }

        /// <summary>
        /// Metodo equivalente alla AskValue, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="objectId">DlmsObjectId da richiedere</param>
        /// <param name="attributeId">Attibute id da richiedere</param>
        /// <returns>Esito della comunicazione</returns>
        public MeterCommunicationResult PreprotectedForAskValue(DlmsObjectId objectId, DlmsAttributeId attributeId)
        {
            DlmsFullObject dlmsFO = GetDlmsFullObjectForActualDevice(objectId);
            return dlmsProtocolTnv.PreprotectedForAskValue(dlmsFO, attributeId, anagrafica.IDTLT);
        }

        /// <summary>
        /// Metodo equivalente alla MultipleRequestLoad, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="requests"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        public MeterCommunicationResult PreprotectedForMultipleRequest(IEnumerable<(DlmsObjectId id, DlmsAttributeId attr)> requests)
        {
            IEnumerable<DlmsObjectDescriptor> ListRequests = requests.Select(t => new DlmsObjectDescriptor(GetDlmsFullObjectForActualDevice(t.id), t.attr));
            return PreprotectedForMultipleRequestAsk(ListRequests.ToList());
        }


        /// <summary>
        /// Metodo equivalente alla MultipleRequestAsk, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="listRequests"></param>
        /// <returns></returns>
        public MeterCommunicationResult PreprotectedForMultipleRequestAsk(List<DlmsObjectDescriptor> listRequests)
        {
            MeterCommunicationResult result = MeterCommunicationResult.OK_OK;
            if (IsGetWithListSupported)
                return dlmsProtocolTnv.PreprotectedForRetrieveObjectListValues(listRequests, anagrafica.IDTLT);
            else
            {
                List<object> results = new List<object>(listRequests.Count);
                foreach (DlmsObjectDescriptor dlmsAttDesc in listRequests)
                {
                    result = dlmsProtocolTnv.PreprotectedForAskValue(dlmsAttDesc.ObisCode, dlmsAttDesc.AttribId, anagrafica.IDTLT);

                    //Se l'ultimo scambio di pacchetti ha causato un errore, allora è inutile andare avanti
                    if (result != MeterCommunicationResult.OK_OK)
                        break;
                }
                return result;
            }
        }

        /// <summary>
        /// Metodo equivalente alla SendSetRequest, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="objectId"></param>
        /// <param name="attributeId"></param>
        /// <param name="setParameters"></param>
        /// <returns></returns>
        public virtual MeterCommunicationResult PreprotectedForSendSetRequest(DlmsObjectId objectId, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Creating preprotected for Set Request {objectId}/{attributeId}");
            DlmsFullObject dlmsFO = GetDlmsFullObjectForActualDevice(objectId);
            byte[] packetRequest = dlmsProtocolTnv.GetBytesForSetRequest(dlmsFO, attributeId, setParameters);

            return dlmsProtocolTnv.SendPreprotected(packetRequest);
        }

        /// <summary>
        /// Metodo equivalente alla SendSetRequest, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="objectId"></param>
        /// <param name="attributeId"></param>
        /// <param name="setParameters"></param>
        /// <returns></returns>
        public virtual MeterCommunicationResult PreprotectedForSendValue(DlmsObjectId objectId, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Creating preprotected for Set Request {objectId}/{attributeId}");
            DlmsFullObject dlmsFO = GetDlmsFullObjectForActualDevice(objectId);
            byte[] packetRequest = dlmsProtocolTnv.GetBytesForSetRequest(dlmsFO, attributeId, setParameters);

            return dlmsProtocolTnv.SendPreprotected(packetRequest);
        }

        /// <summary>
        /// Metodo equivalente alla MethodInvoke, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="objectId"></param>
        /// <param name="methodId"></param>
        /// <param name="methodParameters"></param>
        /// <returns></returns>
        public virtual MeterCommunicationResult PreprotectedForMethodInvoke(DlmsObjectId objectId, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Creating packet to invoke method {objectId}/{methodId}");
            DlmsFullObject dlmsFO = GetDlmsFullObjectForActualDevice(objectId);
            byte[] packetRequest = dlmsProtocolTnv.GetBytesForActionRequest(dlmsFO, methodId, methodParameters);

            return dlmsProtocolTnv.SendPreprotected(packetRequest);
        }

        /// <summary>
        /// Metodo equivalente alla ImageTransferInitiate, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="firmwareSignature"></param>
        /// <param name="firmwareFileLength"></param>
        /// <param name="ActivationDate"></param>
        /// <returns></returns>
        protected MeterCommunicationResult PreprotectedForImageTransferInitiate(string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate)
        {
            List<DlmsDataParameter> methodParamList = BuildInitiateParameter(firmwareSignature, firmwareFileLength, ActivationDate);
            return PreprotectedForMethodInvoke(ImageTransferID, DlmsMethodId.Method1, methodParamList);
        }

        /// <summary>
        /// Metodo equivalente alla ImageBlockTransfer, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="uiCurrentBlockID">Id del blocco corrente da spedire</param>
        /// <param name="blockdata">Bytes del blocco dati</param>
        /// <returns></returns>
        protected MeterCommunicationResult PreprotectedForImageBlockTransfer(uint uiCurrentBlockID, byte[] blockdata)
        {
            //Nota: a differenza della sua simile, questa non necessita di essere virtual. Gli override, infatti sono fatti tutti e soli per
            //strategie che non sono Punto-Multipunto e dunque che non usano i preprotetti
            DataParametersBuilder MethodParamList = new DataParametersBuilder();
            MethodParamList.OpenStructure();
            MethodParamList.AddDoubleLongUnsigned(uiCurrentBlockID);
            MethodParamList.AddOctetString(blockdata);
            MethodParamList.CloseStructure();
            return PreprotectedForMethodInvoke(ImageTransferID, DlmsMethodId.Method2, MethodParamList.Lista);
        }

        /// <summary>
        /// Metodo equivalente alla SendGetRequest, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="objectId"></param>
        /// <param name="attributeId"></param>
        /// <returns></returns>
        public MeterCommunicationResult PreprotectedForSendGetRequest(DlmsObjectId objectId, DlmsAttributeId attributeId)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Sending {objectId}:{attributeId}");
            return PreprotectedForAskValue(objectId, attributeId);
        }

        #endregion Preprotected Packets


        public override void OffLineExecute(IStrategyResult sr) //Inserita per non dover chiamare le funzioni di Post Process del Datamanger
        {
            base.OffLineExecute(sr);
            codeves.UpdateAnagrafica(sr.Events);
            //Confronto correttezza del PDR letto con quello in anagrafica
            if (!string.IsNullOrEmpty(sr.CurrentDeviceConfiguration.PDR) &&
                sr.CurrentDeviceConfiguration.PDR != anagrafica.USERCODE.ReplaceNonAsciiWith("-") &&
                sr.CommunicationResult == MeterCommunicationResult.OK_OK)
                sr.CommunicationResult = MeterCommunicationResult.OK_WarningUserCode;
        }

        public override void End()
        {
            try
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - End of strategy");
                if (PUBLIC_ASSOCIATION_ACTIVE_DURING_PRESTABILISHED)
                {
                    if (AssociationReleaseRequest.HasValue)
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} - Release association (with reason '{AssociationReleaseRequest}')");
                        dlmsProtocolTnv.RequestRelease(AssociationReleaseRequest);
                    }
                    else
                        dlmsProtocolTnv.RequestReleaseNoAnswer();
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception during association release: {ex.Message}", ex);
            }
            dlmsProtocolTnv.EndSession(true);
        }

        public override void Terminate()
        {
            LoggerManager.Debug("End connection");
            return;     // per default non fa nulla (usare in caso di cicli, attese, etc.)
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class DLMSCommandsFromMDMTnv : CommandsFromMDM<DlmsRequestData>
    {
        private static readonly Lazy<DisconnectionProfiles> DisconnectionProfiles = new Lazy<DisconnectionProfiles>(() => SacApplication.Current.CreateDisconnectionProfiles());

        public DlmsBaseStrategyTnv currentStrategy;

        public DLMSCommandsFromMDMTnv(DlmsBaseStrategyTnv strategy)
        {
            currentStrategy = strategy;
            EnsureDisconnectionProfiles();
        }

        private void EnsureDisconnectionProfiles()
        {
            _ = DisconnectionProfiles.Value;
        }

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
            int iParameterRequired = -1;
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.CO2C:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                            //return Command_StandardSet("7;0;0;12;66;255", sValues[0]);
                            return CommandStandardSet(DlmsObjectId.CO2, sValues[0]);
                        break;
                    case MdmCommand.GASDENSITY:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            //return Command_StandardSet("7;0;0;12;45;255", sValues[0]);
                            return CommandStandardSet(DlmsObjectId.Densityofgas_baseconditions, sValues[0]);
                        }
                        break;
                    case MdmCommand.H2C:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            //return Command_StandardSet("7;0;0;12;61;255", sValues[0]);
                            return CommandStandardSet(DlmsObjectId.H2, sValues[0]);
                        }
                        break;
                    case MdmCommand.N2C:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            //return Command_StandardSet("7;0;0;12;60;255", sValues[0]);
                            return CommandStandardSet(DlmsObjectId.N2, sValues[0]);
                        }
                        break;
                    case MdmCommand.PCS:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            //return Command_StandardSet("7;0;0;12;54;255", sValues[0]);
                            return CommandStandardSet(DlmsObjectId.PCS, sValues[0]);
                        }
                        break;
                    case MdmCommand.CH4C:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            //return Command_StandardSet("7;0;0;12;67;255", sValues[0]);
                            return CommandStandardSet(DlmsObjectId.CH4, sValues[0]);
                        }
                        break;
                    case MdmCommand.RELDENSITY:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            //return Command_StandardSet("7;0;0;12;46;255", sValues[0]);
                            return CommandStandardSet(DlmsObjectId.Relativedensity, sValues[0]);
                        }
                        break;
                    case MdmCommand.COC:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            //return Command_StandardSet("7;0;0;12;65;255", sValues[0]);
                            return CommandStandardSet(DlmsObjectId.CO, sValues[0]);
                        }
                        break;
                    case MdmCommand.AIRDENSITY:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            //return Command_StandardSet("7;0;49;2;0;255", sValues[0]);
                            return CommandStandardSet(DlmsObjectId.AirVolumicmass, sValues[0]);
                        }
                        break;
                    case MdmCommand.INPUTPULSEWEIGHT:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            //return Command_StandardSet("7;0;0;7;2;255", sValues[0]);
                            return CommandStandardSet(DlmsObjectId.InputPulseWeight, sValues[0]);
                        }
                        break;
                    case MdmCommand.DLMS_DSTHANDLING:
                        iParameterRequired = 12;
                        if (sValues.Length == 12)
                        {
                            int iEnable = int.Parse(sValues[0]);
                            byte byDeviation = byte.Parse(sValues[1]);
                            byte byStartMonth = byte.Parse(sValues[2]);
                            byte byStartDay = byte.Parse(sValues[3]);
                            byte byStartDofW = byte.Parse(sValues[4]);
                            byte byStartH = byte.Parse(sValues[5]);
                            byte byStartM = byte.Parse(sValues[6]);
                            byte byEndMonth = byte.Parse(sValues[7]);
                            byte byEndDay = byte.Parse(sValues[8]);
                            byte byEndDofW = byte.Parse(sValues[9]);
                            byte byEndH = byte.Parse(sValues[10]);
                            byte byEndM = byte.Parse(sValues[11]);

                            if (Math.Abs(byDeviation) > 120)
                                throw new ArgumentException("Not a valid date");
                            return Command_DlmsDSTHandling(iEnable != 0, byDeviation,
                                                      byStartMonth, byStartDay, byStartDofW, byStartH, byStartM,
                                                      byEndMonth, byEndDay, byEndDofW, byEndH, byEndM);
                        }
                        break;
                    case MdmCommand.Firmware:
                    case MdmCommand.Download:
                    case MdmCommand.FRMW:
                        iParameterRequired = 5;
                        if (sValues.Length == 5)
                        {
                            DateTime ActivationDate;
                            if (!DateTime.TryParseExact(sValues[4], "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeLocal, out ActivationDate))
                                ActivationDate = new DateTime(2001, 1, 1);
                            return Command_Download(sValues[0], sValues[1], null, sValues[3], ActivationDate);
                        }
                        break;
                    //case MdmCommand.GPRSAPN:
                    //    break;
                    case MdmCommand.DownloadReset:
                        iParameterRequired = 0;
                        if (sValues.Length == 1 && string.IsNullOrEmpty(sValues[0]))
                        {
                            return Command_DownloadReset();
                        }
                        break;
                    case MdmCommand.AUTOCONNECT:
                        CallingWindow[] cwArray = CommonCommandsDecoder.ExtractCallingWindowArray(value);
                        return CommandAutoConnect(cwArray);
                    //break;
                    case MdmCommand.GPRSAPN:    //string APN; string USN; string PWD
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            return CommandApn(sValues[0], sValues[1], sValues[2]);
                        }
                        break;
                    case MdmCommand.DISCONNECT_CONTROL:
                        iParameterRequired = 7;
                        if (sValues.Length == 6 || sValues.Length == 7)
                        {
                            /*
                            Parametro 1: AZIONE (string)
                             *           CC  Comando Chiusura
                             *           AR  Abilita riapertura
                             *           CAP Chiusura e abilitazione apertura con password
                             *           ARP Abilitazione riapertura con pasword
                             *           AN  Annulla precedente comando in corso
                             *           NC  Nessun comando (?)
                            Parametro 2: MOTIVO (string)
                             *           GF  gestione fornitura
                             *           ND  non definito
                             *           MO  morosita'
                             *           CU  cambio utenza
                             *           SI  sicurezza
                            Parametro 3: DATA DI ESECUZIONE (DateTime in formato yyyyMMddHHmm")
                            Parametro 4: DATA DI FINE (non significativa per il CC) (DateTime in formato yyyyMMddHHmm")
                            Parametro 5: SNAPSHOT REQUEST (bool)
                            Parametro 6: PASSWORD (string)
                            Parametro 7: [OPZIONALE] Lista di giorni in cui il comando non deve essere attuato (comma separated list of date)
                             */
                            PreProtected_DisconnectControl mcr = new PreProtected_DisconnectControl();
                            //mcr.IDTLT = 
                            mcr.Operation = sValues[0].ToUpper();
                            //mcr.Reason = sValues[1];
                            mcr.ActivationDate = DateTime.ParseExact(sValues[2], "yyyyMMddHHmm", null);
                            if (currentStrategy.available_valve_scheduler == false && mcr.ActivationDate > DateTime.Today)
                            {
                                return new List<DlmsRequestData>(0);
                            }
                            //In caso di comando di chiusura occorre verificare il *PROFILO DI DISCONNESSIONE*
                            if (mcr.Operation[0] == 'C' && currentStrategy.CommunicationType == InboundCommunicationMode.PuntoPunto)
                            {
                                DisconnectionProfile dp;
                                DisconnectionProfiles.Value.TryGet(currentStrategy.DiconnectionProfileId, out dp);
                                //Se fallisce il recupero o non è disponibile il profilo occorre rimandare
                                if (dp == null)
                                {
                                    return new List<DlmsRequestData>(0);
                                }
                                mcr.ActivationDate = dp.GetFirstAvailable(mcr.ActivationDate);
                            }

                            if (string.IsNullOrEmpty(sValues[3]) || sValues[3].StartsWith("00"))
                            {
                                mcr.OpenValidityTime = 0xFFFF;
                            }
                            else if (sValues[3].Length < 12)
                                mcr.OpenValidityTime = Convert.ToUInt16(sValues[3]);
                            else
                            {
                                DateTime ValidityEnd = SACUtils.UnpackDateTime(sValues[3]) ?? DateTime.MaxValue;
                                mcr.OpenValidityTime = (UInt16)((ValidityEnd > mcr.ActivationDate) ? (ValidityEnd - mcr.ActivationDate).TotalHours : 0xFFFF);
                            }
                            mcr.ClosingWithSnapshot = bool.Parse(sValues[4]);
                            mcr.Password = sValues[5];
                            if (sValues.Length == 7)
                            {
                                string[] ss = sValues[6].Split(',');
                                DateTime oggi = DateTime.Today;
                                if (ss.Any(t => SACUtils.UnpackDate(t) == oggi))
                                    return new List<DlmsRequestData>(0);
                            }
                            return CommandDisconnectControl(mcr);
                        }
                        break;
                    case MdmCommand.RESET_EVE_MET:
                        //Nessun controllo sul corretto numero di parametri?
                        return CommandResetEventMetrological();
                    case MdmCommand.SET_CLOCK:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            return CommandSetClock();
                        }
                        break;
                    case MdmCommand.PGV:
                    case MdmCommand.PGV_SAGEMCOM:
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            UInt16 dayWithoutComm = UInt16.MinValue;
                            UInt32 tempering = UInt32.MinValue;
                            if (!string.IsNullOrEmpty(sValues[1]))
                                dayWithoutComm = UInt16.Parse(sValues[1]);
                            if (!string.IsNullOrEmpty(sValues[2]))
                                tempering = UInt32.Parse(sValues[2]);
                            return CommandSetPGV(sValues[0], dayWithoutComm, tempering); // non passiamo piu solo il primo valore dell'array ma l'intero param
                        }
                        break;
                    case MdmCommand.PGV_USA:
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            UInt16 dayWithoutComm = UInt16.MinValue;
                            UInt32 tempering = UInt32.MinValue;
                            if (!string.IsNullOrEmpty(sValues[1]))
                                dayWithoutComm = UInt16.Parse(sValues[1]);
                            if (!string.IsNullOrEmpty(sValues[2]))
                                tempering = UInt32.Parse(sValues[2]);
                            return CommandSetPgvUs(sValues[0], dayWithoutComm, tempering); // non passiamo piu solo il primo valore dell'array ma l'intero param
                        }
                        break;
                    case MdmCommand.ALARMMASK:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            return CommandSetAlarmMask(sValues[0]); // non passiamo piu solo il primo valore dell'array ma l'intero param
                        }
                        break;
                    case MdmCommand.SET_PIN:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            return Command_SetPin(UInt16.Parse(sValues[0]));
                        }
                        break;

                    case MdmCommand.ResetDiagnostic:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            return CommandResetDiagnostic();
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
            ErrorMessage = $"Wrong number of parameters for '{CommandCode}' command: provided {sValues.Length} instead of {iParameterRequired}";
            return null;
        }

        protected virtual List<DlmsRequestData> CommandSetClock()
        {
            // Nota: la Timezone, se gestita dal meter, è già stata rimessa
            ClockValue TimeToSet = currentStrategy.GetTimeForSync(TimeSpan.Zero);
            string commandString = DlmsDataManagerTnv.DateTimeToCosemString(TimeToSet);
            return new List<DlmsRequestData>
            {
                new DlmsSetRequestData(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, commandString)
            };
        }

        protected virtual List<DlmsRequestData> CommandSetPGV(string bits, UInt16 DaysWithoutComm, UInt32 TamperingAttempts)
        {
            LoggerManager.Error("Set PGV not allowed for this type of device");
            return new List<DlmsRequestData>();
        }

        protected virtual List<DlmsRequestData> CommandSetPgvUs(string bits, UInt16 DaysWithoutComm, UInt32 TamperingAttempts)
        {
            LoggerManager.Error("Set PGV_USA not allowed for this type of device");
            return new List<DlmsRequestData>();
        }

        protected virtual List<DlmsRequestData> CommandSetAlarmMask(string bits)
        {
            LoggerManager.Error("Set ALARMMASK not allowed for this type of device");
            return new List<DlmsRequestData>();
        }

        protected virtual List<DlmsRequestData> CommandSetNBIOTBANDS(string CatM, string Nb)
        {
            LoggerManager.Error("Set NBIOTBANDS not allowed for this type of device");
            return new List<DlmsRequestData>();
        }

        protected virtual List<DlmsRequestData> CommandSetNBIOTSETUP(string Plmn, string Earfcn, string T_3412, string T_3324, string energy_strategy)
        {
            LoggerManager.Error("Set NBIOT_SETUP not allowed for this type of device");
            return new List<DlmsRequestData>();
        }
        
        protected virtual List<DlmsRequestData> CommandSetCATMNBPRIORITY(string Priority)
        {
            LoggerManager.Error("Set CATMNBPRIORITY not allowed for this type of device");
            return new List<DlmsRequestData>();
        }

        protected virtual List<DlmsRequestData> CommandSetPROVERPULSE(string Pulse)
        {
            LoggerManager.Error("Set PROVERPULSE not allowed for this type of device");
            return new List<DlmsRequestData>();
        }


        public virtual List<DlmsRequestData> AddRequestForTimezone(ClockValue TimeToSet)
        {
            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.AddLong((short)(TimeToSet.Gmt * 60));
            return new List<DlmsRequestData>
            {
                new DlmsSetRequestData(DlmsObjectId.Date_Time, DlmsAttributeId.Attr3, parametersList.Lista)
            };
        }

        protected List<DlmsRequestData> CommandStandardSet(DlmsObjectId oId, string sParameter)
        {
            return new List<DlmsRequestData>
            {
                new DlmsSetRequestData(oId, DlmsAttributeId.Attr2, sParameter)
            };
        }

        protected virtual List<DlmsRequestData> Command_DlmsDSTHandling(bool bEnable, byte byDeviation, byte byStartMonth, byte byStartDay, byte byStartDofW, byte byStartH, byte byStartM, byte byEndMonth, byte byEndDay, byte byEndDofW, byte byEndH, byte byEndM)
        {   //ATTENZIONE: questo stesso metodo è invocato anche dalla derivata in Dlms_Itron_Strategy *******************************
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            string commandString;
            //Start
            if (byStartMonth == 0 && byStartDay == 0)                       //Start CEE DST
            {
                commandString = "FFFF03FE0702000000800000";
            }
            else
            {
                commandString = DlmsDataManagerTnv.DateTimeToCosemString(0, byStartMonth, byStartDay, byStartDofW, byStartH, byStartM, 0);
            }
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Date_Time, DlmsAttributeId.Attr5, commandString));
            //End
            if (byEndMonth == 0 && byEndDay == 0)                           //End CEE DST
            {
                commandString = "FFFF0AFE0703000000800000";
            }
            else
            {
                commandString = DlmsDataManagerTnv.DateTimeToCosemString(0, byEndMonth, byEndDay, byEndDofW, byEndH, byEndM, 0);
            }
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Date_Time, DlmsAttributeId.Attr6, commandString));
            //Deviation
            commandString = byDeviation.ToString();   //Ricorda: in minuti, non in ore
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Date_Time, DlmsAttributeId.Attr7, commandString));
            //Enable
            commandString = "0" + (bEnable ? "1" : "0");
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Date_Time, DlmsAttributeId.Attr8, commandString));
            return lRequests;
        }

        protected virtual List<DlmsRequestData> Command_Download(string sFileName, string RealSize, string unused2, string sSignature, DateTime ActivationDate)
        {
            //DlmsFirmwareDownloadData request = new DlmsFirmwareDownloadData(sFileName, sSignature);
            LoggerManager.Debug($"ID {currentStrategy.IDTLT} - Firmware download set up for '{sFileName}' (Signature: {sSignature}, Actvation date: {ActivationDate})");
            return new List<DlmsRequestData>
            {
                new DlmsFirmwareDownloadData(sFileName, RealSize, sSignature, ActivationDate)
            };
        }

        protected virtual List<DlmsRequestData> Command_DownloadReset()
        {
            return new List<DlmsRequestData>
            {
                new DlmsSetRequestData(this.currentStrategy.ImageTransferID, DlmsAttributeId.Attr5, "00"),
                new DlmsSetRequestData(this.currentStrategy.ImageTransferID, DlmsAttributeId.Attr5, "01")
            };
        }

        protected virtual List<DlmsRequestData> CommandAutoConnect(CallingWindow[] cwArray)
        {
            DataParametersBuilder listaParametri = composeAutoConnectParametersList(cwArray);
            return new List<DlmsRequestData>
            {
                new DlmsSetRequestData(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr5, listaParametri.Lista)
            };
        }

        protected virtual List<DlmsRequestData> CommandApn(string apn, string apnUsername, string apnPassword)
        {
            LoggerManager.Error($"Unhandled GPRSAPN command with APN={apn}, USER={apnUsername}, PASSW={apnPassword}");
            return new List<DlmsRequestData>();
        }


        protected List<DlmsRequestData> CommandApn2(UNITSType type, string apn, string apnU, string apnP)
        {
            DlmsObjectId SIM_SETUP;
            DlmsObjectId PPP_SETUP;
            if (type == UNITSType.TCP_GPRS || type == UNITSType.TCP_NBIOT)
            {
                SIM_SETUP = DlmsObjectId.GPRS_Setup;
                PPP_SETUP = DlmsObjectId.PPP_Setup;
            }
            else
            {
                SIM_SETUP = DlmsObjectId.NBIOT_SIM_Setup;
                PPP_SETUP = DlmsObjectId.NBIOT_PPP_Setup;
            }

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            if (!string.IsNullOrEmpty(apn))
            {
                DataParametersBuilder dataParameter = new DataParametersBuilder();
                dataParameter.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(apn));
                lRequests.Add(new DlmsSetRequestData(SIM_SETUP, DlmsAttributeId.Attr2, dataParameter.Lista));
            }

            CreatePppSetup(lRequests, PPP_SETUP, apnU, apnP);

            return lRequests;
        }

        protected virtual void CreatePppSetup(List<DlmsRequestData> lRequests, DlmsObjectId PPP_SETUP, string apnU, string apnP)
        {
            if (apnU != null && apnP != null)
            {
                // Attenzione, passeremo sempre di qui, se i campi UserName e Pass sono nulli nel comando, qui abbiamo comunque una stringa vuota, non null
                DataParametersBuilder dataParameter = new DataParametersBuilder();
                // Se i campi User e Pass sono entrambi !=0 aggiorno, altrimenti rimuovo il meccanismo di autenticazione
                if ((apnU.Length != 0) && (apnP.Length != 0))
                {
                    dataParameter.OpenStructure();
                    dataParameter.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(apnU));
                    dataParameter.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(apnP));
                    dataParameter.CloseStructure();
                }
                else
                {
                    NullifyAuthenticationCredentials(dataParameter);
                }
                lRequests.Add(new DlmsSetRequestData(PPP_SETUP, DlmsAttributeId.Attr5, dataParameter.Lista));
            }
        }

        //Per default rimuovo tutto il meccanismo di autenticazione
        protected virtual void NullifyAuthenticationCredentials(DataParametersBuilder data)
        {
            data.AddNull();
        }

        protected override List<DlmsRequestData> Command_DSTHandling(bool bEnable, byte byStartMonth, byte byStartDay, byte byEndMonth, byte byEndDay)
        {   //ATTENZIONE questo stesso metodo è invocato anche dalla derivata in Dlms_Itron_Strategy *******************************
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            string commandString;
            //Start
            if (byStartMonth == 0 && byStartDay == 0)                       //Start CEE DST
                commandString = "FFFF03FE0702000000800000";
            else
                commandString = DlmsDataManagerTnv.DateTimeToCosemString(0, byStartMonth, byStartDay, 0, 2, 0, 0);
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Date_Time, DlmsAttributeId.Attr5, commandString));
            //End
            if (byEndMonth == 0 && byEndDay == 0)                           //End CEE DST
                commandString = "FFFF0AFE0703000000800000";
            else
                commandString = DlmsDataManagerTnv.DateTimeToCosemString(0, byEndMonth, byEndDay, 0, 3, 0, 0);
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Date_Time, DlmsAttributeId.Attr6, commandString));
            //Deviation
            commandString = "60";   //60 minuti
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Date_Time, DlmsAttributeId.Attr7, commandString));
            //Enable
            commandString = "0" + (bEnable ? "1" : "0");
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Date_Time, DlmsAttributeId.Attr8, commandString));
            return lRequests;
        }

        protected List<DlmsRequestData> Command_SetPin(UInt16 pin)
        {
            DataParametersBuilder parameter = new DataParametersBuilder();
            parameter.AddLongUnsigned(pin);
            return new List<DlmsRequestData>()
            {
                new DlmsSetRequestData(DlmsObjectId.ValveEnablePassword, DlmsAttributeId.Attr2, parameter.Lista)
            };
        }

        public virtual List<DlmsRequestData> CommandDisconnectControl(PreProtected_DisconnectControl mcr)
        {
            if (mcr.ActivationDate > DateTime.Now)
            {
                LoggerManager.Warn($"ID {mcr.IDTLT} - Command '{mcr.Operation.ToUpper()}': actuation date can not be in future");
                return null;
            }
            DlmsMethodId methodId;
            string command = mcr.Operation.ToUpper();
            if (command == "CC")       //Comando Chiusura
            {
                methodId = DlmsMethodId.Method1;
            }
            else if (command == "AR")  //Abilita riapertura
            {
                methodId = DlmsMethodId.Method2;
            }
            else if (command == "CAP") //Chiusura e abilitazione apertura con password
            {
                ErrorMessage = $"Command '{command}' not implemented";
                return null;
            }
            else if (command == "ARP") //Abilitazione riapertura con pasword
            {
                ErrorMessage = $"Command '{command}' not implemented";
                return null;
            }
            else if (command == "AN")  //Annulla precedente comando in corso
            {
                ErrorMessage = $"Command '{command}' not implemented";
                return null;
            }
            else if (command == "NC")  //Nessun comando (?)
            {
                ErrorMessage = $"Command '{command}' not implemented";
                return null;
            }
            else
            {
                ErrorMessage = $"Command '{command}' unknown";
                return null;
            }
            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.AddInteger(0);
            return new List<DlmsRequestData>
            {
                new DlmsActionRequestData(DlmsObjectId.DisconnectControlObject, methodId, parametersList.Lista)
            };
        }

        protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            if (tipo == "GPRS")
            {
                string newDestination = StringByteHelper.EncodeAsciiStringAsOctetString(indirizzo + ":" + porta);
                DlmsValueAndType[] objectList = currentStrategy.AskForDestinationList();
                if (objectList == null)
                    return null;

                byte[] FirstDestination = StringByteHelper.StringToByteArray(newDestination);
                DataParametersBuilder DataParameter = new DataParametersBuilder();
                DataParameter.OpenArray();
                DataParameter.Add(FirstDestination); //Aggiungo la nuova destinazione come prima, poi ricopio tutte le altre così come erano
                for (int i = 1; i < objectList.Length; i++)
                {
                    string OldValue = StringByteHelper.EncodeAsciiStringAsOctetString((string)objectList[i].value);
                    DataParameter.Add(StringByteHelper.StringToByteArray(OldValue));
                }
                DataParameter.CloseArray();
                return new List<DlmsRequestData>
                {
                    new DlmsSetRequestData(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr6, DataParameter.Lista)
                };
            }
            return null;
        }

        protected override List<DlmsRequestData> Command_PDR(string sPDRcode)
        {
            if (sPDRcode.Length != 14)
            {
                ErrorMessage = $"Bad Format for PDR id, length must be 14: '{sPDRcode}' is {sPDRcode.Length}";
                return null;
            }
            DataParametersBuilder dpb = new DataParametersBuilder();
            BuildParameterForPdrSet(dpb, sPDRcode);
            return new List<DlmsRequestData>
            {
                new DlmsSetRequestData(DlmsObjectId.Pdr, DlmsAttributeId.Attr2, dpb.Lista)
            };
        }

        protected virtual void BuildParameterForPdrSet(DataParametersBuilder dpb, string sPDRcode)
        {
            dpb.AddOctetString(Encoding.ASCII.GetBytes(sPDRcode));  //ATTENZIONE alcuni dispositivi vogliono un VisibleString
        }

        protected virtual void FillCallingWindowParamList(DataParametersBuilder listaParametri, CallingWindow cw)
        {
            StringBuilder sb1, sb2;

            if (cw != null)
            {
                TimeSpan windowStart;
                TimeSpan windowEnd;

                windowStart = cw.start_day == 0xFF ? new TimeSpan(cw.start_hour, cw.start_minute, cw.start_second) : new TimeSpan(cw.start_day, cw.start_hour, cw.start_minute, cw.start_second);

                if (cw.type == 'R' || cw.type == 'r')
                {   //In caso di richiesta random l'ora di apertura della finestra varia casualmente tra le ore di begin e di end indicate. 
                    TimeSpan windowEndStart;
                    windowEndStart = (cw.start_day == 0xFF) ? new TimeSpan(cw.end_hour, cw.end_minute, cw.end_second) : new TimeSpan(cw.start_day, cw.end_hour, cw.end_minute, cw.end_second);

                    if (windowEndStart < windowStart)          //se l'ora di fine è inferiore all'ora di inizio vuol  dire che è il giorno dopo
                        windowEndStart += TimeSpan.FromDays(1);

                    int offset = RandomGenerator.Next((int)(windowEndStart - windowStart).TotalSeconds);
                    windowStart += TimeSpan.FromSeconds(offset);
                }
                //In ogni caso la chiusura della finestra avviene 'intervalInSeconds' dopo l'apertura
                windowEnd = windowStart + TimeSpan.FromSeconds(cw.intervalInSeconds);

                if (currentStrategy.AutoconnectWindowTimeUTC)
                {
                    TimeSpan timezone_offset = currentStrategy.dlmsBaseDataManagerTnv.BaseTime.GetRemoteToDeviceOffset();
                    windowStart = windowStart + timezone_offset;
                    if (windowStart < TimeSpan.Zero)    //Può succedere solo se è cw.start_day == 0xFF
                    {
                        windowStart += TimeSpan.FromDays(1);
                    }
                    windowEnd = windowEnd + timezone_offset;
                    if (windowEnd < TimeSpan.Zero)    //Può succedere solo se è cw.start_day == 0xFF
                    {
                        windowEnd += TimeSpan.FromDays(1);
                    }
                }

                byte windowStartMonthCorrection,
                     windowStartYearCorrection,
                     windowEndMonthCorrection,
                     windowEndYearCorrection;
                windowCorrection(ref windowStart, cw.start_year, cw.start_month, out windowStartMonthCorrection, out windowStartYearCorrection);
                windowCorrection(ref windowEnd, cw.start_year, cw.start_month, out windowEndMonthCorrection, out windowEndYearCorrection);

                sb1 = new StringBuilder(24);
                sb1.Append(cw.start_year == 0xFFFF ? "FFFF" : (cw.start_year + windowStartYearCorrection).ToString("X4"));  // year
                sb1.Append(cw.start_month == 0xFF ? "FF" : (windowStartYearCorrection == 1 ? "01" : (cw.start_month + windowStartMonthCorrection).ToString("X2")));  // month
                sb1.Append(cw.start_day == 0xFF ? "FF" :
                           windowStart.Days == 0 ? "FE" : windowStart.Days.ToString("X2"));        // day
                sb1.Append(cw.start_weekDay.ToString("X2"));  // day of week
                sb1.Append(windowStart.Hours.ToString("X2"));        // hour
                sb1.Append(windowStart.Minutes.ToString("X2"));      // minute
                sb1.Append(windowStart.Seconds.ToString("X2"));      // second
                sb1.Append("008000FF");                              // hundredth of second fix at 00, undefined the deviation (change with DST) and the clock status

                //Calcolo del giorno della settimana di fine finestra
                byte giornoSettimanaEnd = cw.start_weekDay;
                if (giornoSettimanaEnd != 0xFF)
                {
                    //Se start_weekDay non è indeterminato è molto probabile che lo siano windowEnd.Days e windowStart.Days
                    //ma prevedo comunque il caso.
                    //Suppongo che l'intervallo duri pochi minuti e causi un cambio di giorno solo quando è vicino alla mezzanotte.
                    //Suppongo quindi che l'intervallo non superi le 24 ore.
                    if (windowEnd.Days > windowStart.Days)
                    {
                        if (giornoSettimanaEnd == 7)
                            giornoSettimanaEnd = 1;
                        else
                            giornoSettimanaEnd++;
                    }
                }

                sb2 = new StringBuilder(24);
                sb2.Append(cw.start_year == 0xFFFF ? "FFFF" : (cw.start_year + windowEndYearCorrection).ToString("X4"));  // year
                sb2.Append(cw.start_month == 0xFF ? "FF" : (windowEndYearCorrection == 1 ? "01" : (cw.start_month + windowEndMonthCorrection).ToString("X2")));  // month
                sb2.Append(cw.start_day == 0xFF ? "FF" :
                           windowEnd.Days == 0 ? "FE" : windowEnd.Days.ToString("X2"));        // day
                sb2.Append(giornoSettimanaEnd.ToString("X2"));     // day of week
                sb2.Append(windowEnd.Hours.ToString("X2"));        // hour
                sb2.Append(windowEnd.Minutes.ToString("X2"));      // minute
                sb2.Append(windowEnd.Seconds.ToString("X2"));      // second
                sb2.Append("008000FF");           // hundredth of second fix at 00, undefined the deviation (change with DST) and the clock status
            }
            else
            {
                const string UNDEFINED_WINDOW = "FFFFFFFFFFFFFFFFFF8000FF";
                sb1 = new StringBuilder(UNDEFINED_WINDOW);
                sb2 = new StringBuilder(UNDEFINED_WINDOW);
            }

            listaParametri.OpenStructure();
            listaParametri.AddOctetString(sb1.ToString());
            listaParametri.AddOctetString(sb2.ToString());
            listaParametri.CloseStructure();
        }

        protected void windowCorrection(ref TimeSpan ts, int currYear, byte currentMonth, out byte months, out byte years)
        {
            int currentYear = currYear == 0xFFFF ? DateTime.Now.Year : currYear;
            years = months = 0;
            int maxMonthDays;
            if (currentMonth == 0xFF)
            {
                //Il mese non è specificato: di quanti giorni lo devo considerare?
                //Se mettessi il limite ai 31 giorni e tentassi di impostare una finesta per il 30 aprile alle 23:58 con una durata di 
                //5 minuti il termine della finestra cadrebbe il 31 aprile alle 00:03 ed il comando fallirebbe.
                //Viceversa se mettessi il limite ai 30 giorni e tentassi di impostare una finestra per il 30 maggio alle 23:58 con 
                //una durata di 5 minuti il termine della finestra cadrebbe il 1 giugno alle 00:03. Il comando non fallirebbe ma avrei 
                //una finestra di chiamata di oltre 24 ore.
                //Per quanto riguarda il mese di febbraio il comando fallirebbe in ambedue i casi.
                //Scelgo di far fallire i comandi dati alla fine dei mesi di 30 giorni per evitare il rischio di avere finestre di 
                //chiamata di oltre 24 ore.
                maxMonthDays = 31;
                if (ts >= TimeSpan.FromDays(maxMonthDays + 1))
                {
                    ts = ts - TimeSpan.FromDays(maxMonthDays);
                    months = 1;
                }
            }
            else
            {
                maxMonthDays = DateTime.DaysInMonth(currentYear, currentMonth);
                if (ts >= TimeSpan.FromDays(maxMonthDays + 1))
                {
                    ts = ts - TimeSpan.FromDays(maxMonthDays);
                    if (currentMonth < 12)
                    {
                        months = 1;
                    }
                    else
                    {
                        years = 1;
                    }
                }
            }
        }
        protected virtual DataParametersBuilder composeAutoConnectParametersList(CallingWindow[] cwArray)
        {
            DataParametersBuilder listaParametri = new DataParametersBuilder();
            listaParametri.OpenArray();
            foreach (CallingWindow cw in cwArray)
            {
                FillCallingWindowParamList(listaParametri, cw);
            }
            listaParametri.CloseArray();
            return listaParametri;
        }

        protected virtual List<DlmsRequestData> CommandResetEventMetrological()
        {
            LoggerManager.Error("Unhandled RESET_EVE_MET command");
            return new List<DlmsRequestData>();
        }

        protected virtual List<DlmsRequestData> CommandResetDiagnostic()
        {
            LoggerManager.Error("Unhandled Reset_Diagnostic command");
            return new List<DlmsRequestData>();
        }
    }

    #region Clock Handlers

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                              C L O C K    H A N D L E R S                                          ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public abstract class ClockHandlerDlmsTnv : ClockHandler
    {
        public ClockHandlerDlmsTnv(DlmsBaseStrategyTnv ActiveStrategy) : base(ActiveStrategy) { }
        protected DlmsBaseStrategyTnv DlmsActiveStrategy { get { return ActiveStrategy as DlmsBaseStrategyTnv; } }
    }

    //--------------------------------------------------------------------------------------------
    //                 UNIX
    //--------------------------------------------------------------------------------------------
    public class ClockHandlerUnixTnv : ClockHandlerDlmsTnv
    {
        public ClockHandlerUnixTnv(DlmsBaseStrategyTnv ActiveStrategy) : base(ActiveStrategy) { }

        public override bool ReadClockSyncroInfo(out TimeSpan TimeDifference, out TimeSpan NetLag, out ClockValue cv)
        {
            cv = null;
            DateTime UtcTimeOfSend = DateTime.UtcNow;
            object obj;
            if (!DlmsActiveStrategy.AskValue(DlmsObjectId.UNIXtime, DlmsAttributeId.Attr2, out obj))
            {
                //Settare l'esito a qualcosa di brutto? §§
                TimeDifference = NetLag = TimeSpan.Zero;
                return false;
            }
            DateTime UtcTimeOfReceive = DateTime.UtcNow;
            UInt32 unixTime = (UInt32)obj;
            DateTime ReportedTimestamp = EpochLibrary.Unix.ToDateTime(unixTime);
            NetLag = TimeSpan.FromTicks(Math.Min((UtcTimeOfReceive - UtcTimeOfSend).Ticks / 2, MAX_TICKS_FOR_LAG)); //Limito al massimo a 5 secondi la latenza introdotta dalla rete (non vorrei cattiva influenza dai retry)
            TimeDifference = ReportedTimestamp - UtcTimeOfReceive;
            return true;
        }

        protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
        {
            //TimeSpan tsDifference non è usato nel caso del set diretto con l'ora del SAC
            double unix = EpochLibrary.Unix.FromDateTime(DateTime.UtcNow + NetLag);
            LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} - Set time to {unix}");
            return (DlmsActiveStrategy.SendValue(DlmsObjectId.UNIXtime, DlmsAttributeId.Attr2, (UInt32)unix) == DlmsResult.Success);
        }
    }

    //--------------------------------------------------------------------------------------------
    /// <summary>
    /// Gestore orologio DLMS basato sul Clock (0.0.1.0.0.255)
    /// </summary>
    public class ClockHandlerDateTimeTnv : ClockHandlerDlmsTnv
    {
        public bool Attr3Bug;       //Da settare nel caso il meter interpreti Attr 3 di Clock come 'Deviation' anziché 'Tmz'

        public ClockHandlerDateTimeTnv(DlmsBaseStrategyTnv ActiveStrategy, bool EnableTmzAdjust = false, bool Attr3IsBugged = false) : base(ActiveStrategy)
        {
            EnableTimeZoneHandling = EnableTmzAdjust;
            Attr3Bug = Attr3IsBugged;
        }

        public override bool ReadClockSyncroInfo(out TimeSpan TimeDifference, out TimeSpan NetLag, out ClockValue cv)
        {
            DateTime UtcTimeOfSend = DateTime.UtcNow;
            object obj;
            if (!DlmsActiveStrategy.AskValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, out obj))
            {
                //Settare l'esito a qualcosa di brutto? §§
                TimeDifference = NetLag = TimeSpan.Zero;
                cv = null;
                return false;
            }
            DateTime UtcTimeOfReceive = DateTime.UtcNow;
            //Se il campo deviation è popolato posso risalire all'ora UTC
            cv = ExtractClockValueFromAnswer((byte[])obj);

            LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} - Reported DateTime is {StringByteHelper.ByteArrayToString((byte[])obj)}, decoded as {cv}");
            DateTime UtcReportedTimestamp;
            if (cv.Gmt == DlmsDataManagerTnv.NOT_SPECIFIED_GMT_DEVIATION)
            {
                UtcReportedTimestamp = DlmsActiveStrategy.dlmsBaseDataManagerTnv.BaseTime.ConvertRemoteToUTC(cv.When);       //Ipotizzo che sia l'ora remota del dispositivo
                cv.Gmt = DlmsActiveStrategy.dlmsBaseDataManagerTnv.BaseTime.TMZ;   //Serve per evitare di fare il set della TMZ in seguito
            }
            else
            {
                UtcReportedTimestamp = cv.When - TimeSpan.FromHours(cv.Gmt + ((cv.IsLegal) ? 1 : 0));              //Spero non si vada a lavorare su zone con fuso orario con frazioni d'ora                                     
            }
            NetLag = TimeSpan.FromTicks(Math.Min((UtcTimeOfReceive - UtcTimeOfSend).Ticks / 2, MAX_TICKS_FOR_LAG)); //Limito la latenza introdotta dalla rete (non vorrei cattiva influenza dai retry)
            //TimeDifference = UtcReportedTimestamp - (UtcTimeOfReceive - NetLag);
            TimeDifference = UtcReportedTimestamp - UtcTimeOfReceive;
            return true;
        }

        protected virtual ClockValue ExtractClockValueFromAnswer(byte[] pck)
        {
            return DlmsDataManagerTnv.CosemOctetStringToClockValue(pck);
        }

        protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
        {
            //TimeSpan tsDifference non è usato nel caso del set diretto dell'ora
            ClockValue cv = PresetClockValue(NetLag, TimeSpan.Zero);
            return (DlmsActiveStrategy.SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, cv) == DlmsResult.Success);
        }
        /// <summary>
        /// Prepara l'ora da settare sul dispositivo tenendo conto del ritardo introdotto dalla rete e dell'eventuale offset che si desidera mantenere
        /// </summary>
        /// <param name="NetLag">Latenza stimata</param>
        /// <param name="Offset">Delta da mantenere</param>
        /// <returns>Orario da settare nella TimeZone del dispositivo</returns>
        protected virtual ClockValue PresetClockValue(TimeSpan NetLag, TimeSpan Offset)
        {
            //TODO (Simone) Ma il set dell'orologio non dovrebbe essere in DeviceTime? (ConvertUTCToDeviceTime e Device.IsDaylightSavingTime)
            ClockValue cv = new ClockValue();
            cv.When = DlmsActiveStrategy.dlmsBaseDataManagerTnv.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow + NetLag + Offset);
            cv.Gmt = DlmsActiveStrategy.dlmsBaseDataManagerTnv.BaseTime.TMZ;
            cv.IsLegal = DlmsActiveStrategy.dlmsBaseDataManagerTnv.BaseTime.Remote.IsDaylightSavingTime(cv.When);
            return cv;
        }

        //Gestione del TimeZone (Attr3 del Clock) normalmente non fatta nel caso dello UnixTime
        protected override bool CheckTmzOk(ClockValue cv, AdjustPolicy adjust_policy)
        {
            if (EnableTimeZoneHandling && cv != null && cv.Gmt != DlmsDataManagerTnv.NOT_SPECIFIED_GMT_DEVIATION && cv.Gmt != DlmsActiveStrategy.dlmsBaseDataManagerTnv.BaseTime.TMZ)
            {
                LoggerManager.Warn($"ID {ActiveStrategy.IDTLT} - deviation reported (TMZ {cv.Gmt}) is different from expected (TMZ {DlmsActiveStrategy.dlmsBaseDataManagerTnv.BaseTime.TMZ})");
                cv.Gmt = DlmsActiveStrategy.dlmsBaseDataManagerTnv.BaseTime.TMZ;
                return adjust_policy == AdjustPolicy.Never;
            }
            return true;
        }

        //cv.Gmt deve contenere il valore da settare
        protected override bool SetTmz(ClockValue cv) //Il parametro è tutto il ClockValue anziché il solo GMT per dar modo ad eventuali override di processare adeguatamente
        {
            Int16 time_zone = GetTimeZone(cv);
            try
            {
                return DlmsActiveStrategy.SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr3, time_zone) == DlmsResult.Success;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {ActiveStrategy.IDTLT} - Could not adjust Time Zone: {ex.Message}", ex);
            }
            return false;
        }

        public virtual Int16 GetTimeZone(ClockValue cv)
        {
            Int16 result = (Int16)(cv.Gmt * 60);
            if (Attr3Bug && cv.IsLegal)
                result += 60;
            return result;
        }
    }

    //--------------------------------------------------------------------------------------------
    /// <summary>
    /// DateTime DLMS with explicit Day of Week in OctetString Format (Trasformabile come opzione del ClockHandlerDateTime?)
    /// </summary>
    public class ClockHandlerDateTimeExTnv : ClockHandlerDateTimeTnv
    {
        public ClockHandlerDateTimeExTnv(DlmsBaseStrategyTnv ActiveStrategy) : base(ActiveStrategy) { }
        protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
        {
            //TimeSpan tsDifference non è usato nel caso del set diretto dell'ora
            ClockValue cv = PresetClockValue(NetLag, TimeSpan.Zero);

            DataParametersBuilder dataParameter = new DataParametersBuilder();
            string tmp = DlmsDataManagerTnv.DateTimeToCosemString(cv);
            tmp = tmp.Remove(8, 2).Insert(8, cv.DayOfWeek.ToString("X2"));
            dataParameter.AddOctetString(tmp);
            return (DlmsActiveStrategy.SendSetRequest(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, dataParameter.Lista) == DlmsResult.Success);
        }
    }

    //--------------------------------------------------------------------------------------------
    /// <summary>
    ///Il campo Deviation del DateTime è usato come TMZ (Trasformabile come opzione del ClockHandlerDateTime?)
    /// </summary>
    public class ClockHandlerWithWrongOffsetTnv : ClockHandlerDateTimeTnv        //<==== 2.0.0
    {
        public ClockHandlerWithWrongOffsetTnv(DlmsBaseStrategyTnv ActiveStrategy) : base(ActiveStrategy) { }

        protected override ClockValue ExtractClockValueFromAnswer(byte[] pck)
        {
            ClockValue cv = base.ExtractClockValueFromAnswer(pck);
            //Il campo offset è in realtà il GMT
            if (cv.Gmt != DlmsDataManagerTnv.NOT_SPECIFIED_GMT_DEVIATION && cv.IsLegal)
                cv.Gmt++;   //era stato diminuito nel base, adesso va rimesso com'era
            return cv;
        }

        protected override ClockValue PresetClockValue(TimeSpan NetLag, TimeSpan Offset)
        {
            //TODO (Simone) Ma il set dell'orologio non dovrebbe essere in DeviceTime? (ConvertUTCToDeviceTime e Device.IsDaylightSavingTime)
            ClockValue cv = base.PresetClockValue(NetLag, Offset);
            if (cv.IsLegal)
                cv.Gmt--;
            return cv;
        }
    }

    //--------------------------------------------------------------------------------------------
    /// <summary>
    ///Il campo Deviation del DateTime è usato come TMZ in sola lattura e non in fase di set
    /// </summary>
    public class ClockHandlerWatertechTnv : ClockHandlerDateTimeTnv
    {
        public ClockHandlerWatertechTnv(DlmsBaseStrategyTnv ActiveStrategy) : base(ActiveStrategy) { }

        protected override ClockValue ExtractClockValueFromAnswer(byte[] pck)
        {
            ClockValue cv = base.ExtractClockValueFromAnswer(pck);
            //Il campo offset è in realtà il GMT
            if (cv.Gmt != Dlms_DataManager.NOT_SPECIFIED_GMT_DEVIATION && cv.IsLegal)
                cv.Gmt++;   //era stato diminuito nel base, adesso va rimesso com'era
            return cv;
        }

        protected override ClockValue PresetClockValue(TimeSpan NetLag, TimeSpan Offset)
        {
            ClockValue cv = new ClockValue();
            cv.When = DlmsActiveStrategy.dlmsBaseDataManagerTnv.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow + NetLag + Offset);
            cv.Gmt = DlmsActiveStrategy.dlmsBaseDataManagerTnv.BaseTime.RemoteTMZ;
            cv.IsLegal = DlmsActiveStrategy.dlmsBaseDataManagerTnv.BaseTime.Remote.IsDaylightSavingTime(cv.When);
            if (cv.IsLegal)
                cv.Gmt--;
            return cv;
        }
    }


    //--------------------------------------------------------------------------------------------
    /// <summary>
    /// Versione custom per Meter ISKRA che hanno la deviazione da UTC con il segno invertito
    /// </summary>
    public class ClockHandlerISKRAOffsetTnv : ClockHandlerDateTimeTnv
    {
        public ClockHandlerISKRAOffsetTnv(DlmsBaseStrategyTnv ActiveStrategy) : base(ActiveStrategy)
        {
            EnableTimeZoneHandling = true;
        }

        protected override ClockValue ExtractClockValueFromAnswer(byte[] pck)
        {
            ClockValue cv = base.ExtractClockValueFromAnswer(pck);
            // La deviazione del MT880 ha il segno invertito rispetto allo standard
            // Zona1 senza DST =  -60    con DSt = -120
            // Nella conversione fatta l'abbiamo considerata positiva (60 e 120) quindi i valori attuali di cvDeviceTime sono:
            //              Senza DST       Con DST
            //  TMZ = 1 |       -1              -3
            //  TMZ = 0 |        0              -2

            //Siccome Gmt è solo la deviazione deve diventare 1 in caso di TMZ=1 quindi:
            ClockValue result = new ClockValue(cv);
            if (cv.Gmt != DlmsDataManagerTnv.NOT_SPECIFIED_GMT_DEVIATION)
            {
                result.Gmt = (sbyte)-cv.Gmt;
                if (result.IsLegal)
                    result.Gmt -= 2;
            }
            return result;
        }

        protected override ClockValue PresetClockValue(TimeSpan NetLag, TimeSpan Offset)
        {
            //Qui si sta supponendo che la timezone del dispositivo sia la stessa in anagrafica (perchè si è fatto il set in precedenza). Potrebbe non essere vero
            ClockValue result = base.PresetClockValue(NetLag, Offset);
            //Trasformiamo la  deviazione nello stesso formato in cui ce l'ha data (negativa)
            result.Gmt = (sbyte)-result.Gmt;
            //Gmt è solo la deviazione
            if (result.IsLegal)     //In caso di ora legale la routine DLMS standard aggiungerà un'ora alla deviazione del TMZ anziché sottrarla
                result.Gmt -= 2;    //quindi ora, per compensare, preparo un TMZ più basso
            return result;
        }

        public override Int16 GetTimeZone(ClockValue cv)
        {
            //Nota: Siccome abbiamo visto che in regime di ora legale la deviazione è -120 mentre la daylight_savings_deviation
            // (attributo 7 del clock) è +60 dobbiamo impostare la timezone a -60 nel caso di zona 1 altrimenti con l'ora legale avremmo una 
            // deviazione di zero. 
            // Si suppone che l'attributo 3 (timezone) anche in scrittura sia interpretato come la deviazione da UTC comprendendo l'ora legale (quindi d'estate bisogna scrivere -120 per la timezone)
            //return (Int16)(cv.Gmt * -60 + (cv.IsLegal ? -60 : 0));
            //return (Int16)(-GetTimeZoneAsDeviation(cv));

            // Invece nell'attr. 3 bisogna fornire solo la deviazione
            return (Int16)(-base.GetTimeZone(cv));
        }
    }

    //--------------------------------------------------------------------------------------------
    /// <summary>
    /// Versione custom per Meter ISKRA che hanno la deviazione da UTC con il segno invertito con shift del clock in caso di grossa deviazione
    /// </summary>
    public class ClockHandlerISKRAOffsetLimitedTnv : ClockHandlerISKRAOffsetTnv
    {
        TimeSpan max_shift;
        public ClockHandlerISKRAOffsetLimitedTnv(DlmsBaseStrategyTnv ActiveStrategy, TimeSpan MaxShift) : base(ActiveStrategy)
        {
            max_shift = MaxShift;
        }
        protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
        {
            TimeSpan offset_to_keep;
            //Se la differenza è minore del valore massimo posso effettuare il set normale altrimenti occorre limitare il set
            if (tsDifference.Duration() < max_shift)
                offset_to_keep = TimeSpan.Zero;
            else if (tsDifference > TimeSpan.Zero)
                offset_to_keep = tsDifference - max_shift;
            else
                offset_to_keep = tsDifference + max_shift;
            ClockValue cv = PresetClockValue(NetLag, offset_to_keep);
            return (DlmsActiveStrategy.SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, cv) == DlmsResult.Success);
        }
    }

    //--------------------------------------------------------------------------------------------
    /// <summary>
    /// DateTime DLMS with limit in Set (Trasformabile come opzione del ClockHandlerDateTime?)
    /// </summary>
    public class ClockHandlerDateTimeLimitedTnv : ClockHandlerDateTimeTnv
    {
        TimeSpan max_shift;
        public ClockHandlerDateTimeLimitedTnv(DlmsBaseStrategyTnv ActiveStrategy, TimeSpan MaxShift) : base(ActiveStrategy)
        {
            max_shift = MaxShift;
        }
        protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
        {
            TimeSpan offset_to_keep;
            //Se la differenza è minore del valore massimo posso effettuare il set normale altrimenti occorre limitare il set
            if (tsDifference.Duration() < max_shift)
                offset_to_keep = TimeSpan.Zero;
            else if (tsDifference > TimeSpan.Zero)
                offset_to_keep = tsDifference - max_shift;
            else
                offset_to_keep = tsDifference + max_shift;
            ClockValue cv = PresetClockValue(NetLag, offset_to_keep);
            return (DlmsActiveStrategy.SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, cv) == DlmsResult.Success);
        }
    }


    //--------------------------------------------------------------------------------------------
    //                 UNIX with SHIFT
    //--------------------------------------------------------------------------------------------
    public class ClockHandlerUnixShiftTnv : ClockHandlerUnixTnv
    {
        public ClockHandlerUnixShiftTnv(DlmsBaseStrategyTnv ActiveStrategy) : base(ActiveStrategy) { }

        protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
        {
            //TimeSpan NetLag non viene usato nel caso di set con l'utilizzo dello shift

            //Lo shift che deve fare il clock del meter è di segno contrario a tsDifference 
            //perchè tsDifference = (ora del meter - ora corretta). Quindi se il meter è avanti va shiftato indietro
            Int16 Shift = (Int16)(-tsDifference.TotalSeconds);
            if (Math.Abs(Shift) > 900)
                Shift = (Int16)(900 * Math.Sign(Shift));
            DlmsReceivedData RecevedData = DlmsActiveStrategy.MethodInvoke(DlmsObjectId.Date_Time, DlmsMethodId.Method6, DataParametersBuilder.SingleElementList(Shift));
            return RecevedData.DlmsResult == DlmsResult.Success;
        }
    }

    #endregion

    #region block request helper
    public class DlmsBlockRequestHelperTnv
    {
        public UInt16 maxDaysNumberPerRequestOfDay = ushort.MaxValue;
        public UInt16 maxDaysNumberPerRequestOfQuarter = 3;
        public UInt16 maxDaysNumberPerRequestOfHour = 10;

        public int maxDaysStored = TraceMeasures.MaxDaysStored;
        public int maxMonthStored = TraceMeasures.MaxMonthsStored;

        protected bool loadUncomplete;
        protected StrategyRegistryEnhanced anagrafica;
        protected DlmsDataManagerTnv dataManager;

        public DlmsBlockRequestHelperTnv(StrategyRegistryEnhanced anagrafica, DlmsDataManagerTnv dataManager, bool loadUncomplete)
        {
            this.anagrafica = anagrafica;
            this.dataManager = dataManager;
            this.loadUncomplete = loadUncomplete;
        }

        public List<DaysInterval> getDaysIntervalListForRequest(DlmsProfileElement profileElement)
        {
            List<DaysInterval> retVal = new List<DaysInterval>();

            OutType otOneForAll = OneForAll(profileElement);  //Giusta eccezione in caso di OutType mancante

            (DateTime dtBeginCollection, DateTime dtEndCollection) = ComputeBlockRequestDates(profileElement.Periodo);

            DaysIntervalsCollection diMissingDays = GetMissingDays(otOneForAll, dtBeginCollection, dtEndCollection, profileElement.Periodo);

            diMissingDays = ForceReadDTI(diMissingDays, dtEndCollection);

            //In base al periodo di campionamento spezzo gli intervalli di giorni troppo lunghi per evitare che il dispositivo vada in timeout senza recuperare nulla
            //perchè la risposta a blocchi è stata interrotta
            List<DaysInterval> diMissingDaysList = SplitLongIntervals(profileElement.Periodo, diMissingDays);

            //List<DaysInterval> retVal = new List<DaysInterval>();
            foreach (DaysInterval daysInterval in diMissingDaysList)
            {
                //Caso del mensile, voglio evitare di chiedere un intervallo per una parte di un mese di cui ho già ricevuto (dovrebbe servire nel caso le tracemeasures non fossero accurate)
                if (profileElement.Periodo == DataHelper.Period.Billing &&
                    daysInterval.Start.Month == daysInterval.End.Month &&
                    daysInterval.Start.Day != 1)
                    continue;   //Non effettuo richieste per giorni dello stesso mese che non iniziano dal 1°

                retVal.Add(daysInterval);
            }
            return retVal;
        }


        protected virtual OutType OneForAll(DlmsProfileElement profileElement)
        {
            return profileElement.CapturedEntity.First(t => t.GrandezzaTM != OutType.None).GrandezzaTM;
        }


        /// <summary>
        /// Viene forzata la lettura della curva del giorno DTI anche se già presente (caso di sostituzione misuratori elettrici)
        /// </summary>
        /// <param name="diMissingDays"></param>
        /// <param name="dtBeginCollection"></param>
        /// <returns></returns>
        protected virtual DaysIntervalsCollection ForceReadDTI(DaysIntervalsCollection diMissingDays, DateTime dtBeginCollection)
        {
            return diMissingDays;
        }

        protected virtual DaysIntervalsCollection GetMissingDays(OutType otOneForAll, DateTime dtBeginCollection, DateTime dtEndCollection, DataHelper.Period period)
        {
            //return TraceMeasures.Instance.GetMissings(anagrafica.KPDR, otOneForAll, dtBeginCollection, dtEndCollection);
            return anagrafica.Parameters.GetMissings(otOneForAll, dtBeginCollection, dtEndCollection);
        }

        protected virtual (DateTime dtBeginCollection, DateTime dtEndCollection) ComputeBlockRequestDates(DataHelper.Period period)
        {
            DateTime todayConventional= dataManager.BaseTime.ConventionalNow.Date;

            //Begin Time
            DateTime dtBeginCollection = todayConventional.AddDays(-maxDaysStored);              //Questo è legato alle TraceMeasures che vanno indietro nel DB per 72 giorni
            if (dtBeginCollection < anagrafica.DTI.Date)
            {
                dtBeginCollection = anagrafica.DTI.Date;                //In questo caso il primo giorno da chiedere è quello della DTI. TRASCURO L'ORA DI ATTIVAZIONE!
            }
            //End Time
            DateTime dtEndCollection = todayConventional;
            if (period < DataHelper.Period.Day && !loadUncomplete)
            {
                dtEndCollection -= TimeSpan.FromDays(1);                //Oggi non è completo e non devo chiedere i dati di un giorno non ancora completato
            }
            return (dtBeginCollection, dtEndCollection);
        }

        /// <summary>
        /// Suddivisione degli intervalli di giorni in intervalli più piccoli: peggiora l'efficienza ma permette di recuperare dati in caso di meter con timeout di comunicazione troppo stretti
        /// </summary>
        /// <param name="profilePeriod">Periodo di campionamenteo del profile generic</param>
        /// <param name="diMissingDays">Collezione di intervalli mancanti</param>
        /// <returns>Lista di intervalli da richiedere ordinati dal più lungo al più breve e poi dal più vecchio al più recente</returns>
        private List<DaysInterval> SplitLongIntervals(DataHelper.Period profilePeriod, DaysIntervalsCollection diMissingDays)
        {
            ushort usDays = profilePeriod switch
            {
                DataHelper.Period.QuarterHour => maxDaysNumberPerRequestOfQuarter,//<------------------- Questi valori potrebbero diventare caratteristici del singolo dispositivo DLMS, ovvero cambiare in funzione del TimeOut
                DataHelper.Period.Hour => maxDaysNumberPerRequestOfHour,
                _ => maxDaysNumberPerRequestOfDay,
            };
            return diMissingDays.Split(usDays).OrderByDescending(di => di.Duration).ThenBy(di => di.Start).ToList(); //Prima chiedere i più ingombranti (e poi i più vecchi) per non correre il rischio di perdere una trasmissione quasi completa
        }

        public DlmsTimeSelectorTnv GetSelector(DlmsProfileElement profileElement, DaysInterval daysInterval)
        {
            dataManager.GetDeviceTimeInterval(profileElement.Periodo, daysInterval, out DateTime dtStartTime, out DateTime dtEndTime);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Adding selector for obis {profileElement.Obis} for records between {dtStartTime} and {dtEndTime}");
            return new DlmsTimeSelectorTnv(profileElement, dtStartTime, dtEndTime);
        }
    }

    public class DlmsTimeSelectorTnv
    {
        public readonly DlmsProfileElement profileElement;
        public readonly DateTime startTime;
        public readonly DateTime endTime;

        public DlmsTimeSelectorTnv(DlmsProfileElement profileElement, DateTime startTime, DateTime endTime)
        {
            this.profileElement = profileElement;
            this.startTime = startTime;
            this.endTime = endTime;
        }
    }

    #endregion block request helper
}
