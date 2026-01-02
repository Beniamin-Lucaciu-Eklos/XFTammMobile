using PersistentStore;
using PersistentStore.FileStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Protocols
{
    public class DlmsSocketLNProtocol : DlmsProtocol                //GW Terranova
    {
        public DlmsSocketLNProtocol(IBaseDevice device)
            : base(device, new TCP_Connector(), new DlmsLogicalNameReference()) { }
    }
    public class DlmsSocketLN_LegacyProtocol : DlmsLegacyProtocol   //Itron, Metersit, Terranova
    {
        public DlmsSocketLN_LegacyProtocol(IBaseDevice device)
            : base(device, new TCP_Connector(), new DlmsLogicalNameReference()) { }
    }
    public class DlmsHdlcLNProtocol : DlmsProtocol                  //Itron via sonda (da verificare!!)
    {
        public DlmsHdlcLNProtocol(IBaseDevice device) : base(device, new HDLC_Connector(), new DlmsLogicalNameReference()) { }
    }
    public class DlmsSocketSNProtocol : DlmsProtocol                //Non usato
    {
        public DlmsSocketSNProtocol(IBaseDevice device)
            : base(device, new TCP_Connector(), new DlmsShortNameReference())
        {
        }
    }

    public class DlmsHdlcSNProtocol : DlmsProtocol                  //Landis
    {
        public DlmsHdlcSNProtocol(IBaseDevice device)
            : base(device, new HDLC_Connector(), new DlmsShortNameReference())
        {
        }
    }

    /// <summary>
    /// Usato per i meter che vengono normalmente identificati tramite il SystemTitle (tipicamnete i multi-punto) ma che possono essere identificati anche tramite
    /// lettura diretta dell'LDN. (Meter Janz NB-IoT di cui riceviamo le push negli UDP ma che possono essere contattati direttamente in outbound)
    /// </summary>
    public class DlmsSocketProtocolMP : DlmsSocketLNProtocol
    {
        public DlmsSocketProtocolMP(IBaseDevice device)
            : base(device)
        {
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            MeterCommunicationResult result = base.Identification(out identifData);
            if (result == MeterCommunicationResult.OK_OK)
            {
                char[] chars = identifData.idtlt.ToCharArray();
                chars[3] = '*';

                identifData.idtlt = new string(chars);

                //JCER150399004973 -> JCE*031573490099
                //identifData.idtlt = identifData.idtlt.Substring(0, 4) +
                //                    identifData.idtlt.Substring(6, 2) + identifData.idtlt.Substring(4, 2) +
                //                    identifData.idtlt.Substring(14, 2) + identifData.idtlt.Substring(12, 2) + identifData.idtlt.Substring(10, 2) + identifData.idtlt.Substring(8, 2);
                _device.sHeaderLog = identifData.idtlt;
            }
            return result;
        }
    }

    public class DLMS_context_info
    {
        public int NegotiatedMaxPduSize;
        public bool ConformanceBit_BlockTransferWithGet;
    }

    public class DlmsProtocolForTest : DlmsProtocol
    {
        public DlmsProtocolForTest(IBaseDevice device) : base(device, new TCP_ConnectorForTest(), new DlmsLogicalNameReference()) { }
        public Costruttore COST { get; private set; }

        public void SetCost(string costs)
        {
            if (Enum.TryParse(costs.ToString(), out Costruttore cost))
                COST = cost;
        }

        public MeterCommunicationResult ReceiveFT(out XmlDocument docResponse)
        {
            byte[] Received;
            MeterCommunicationResult CR = (wrapper as TCP_WrapperForTest).ReceiveFT(out Received);
            if (Received != null)
            {
                string xmlResponse = PduToXml(Received, sm);
                xmlResponse = LogHelper.StripXmlText(xmlResponse);

                docResponse = new XmlDocument();
                docResponse.PreserveWhitespace = false;
                docResponse.LoadXml(xmlResponse);
                return CR;
            }
            else
            {
                docResponse = null;
                return MeterCommunicationResult.KO_HostNotResponding;
            }

        }

        public void SendFT(string xmlToSend)
        {
            byte[] pduToSend = XmlToPdu(xmlToSend, sm);

            IntentionallyMalformPacket(xmlToSend, ref pduToSend);

            (wrapper as TCP_WrapperForTest).SendFT(pduToSend);
        }

        private void IntentionallyMalformPacket(string xmlToSend, ref byte[] pduToSend)
        {
            if (MetersitMalform(xmlToSend))
            {
                //Si toglie l'ultimo byte del pacchetto e si malforma il pacchetto
                byte[] NewPdu = new byte[pduToSend.Length - 1];
                Array.Copy(pduToSend, 0, NewPdu, 0, pduToSend.Length - 1);
                pduToSend = NewPdu;
                return;
            }
        }

        /// <summary>
        /// Stabilisce se il pacchetto deve essere malformato secondo le regole dei Metersit
        /// </summary>
        /// <param name="xmlToSend"></param>
        /// <returns></returns>
        private bool MetersitMalform(string xmlToSend)
        {
            //Viene malformato se è una ActionResponse. Nei metersit non è conforme al DLMS perchè manca il byte finale
            bool CostCondition = (COST == Costruttore.METERSIT_GSM_LLS ||
                COST == Costruttore.METERSIT_GSM_LLS ||
                COST == Costruttore.METERSIT_NBIOT);

            bool TypeResponseCondition = xmlToSend.Contains("ActionResponse");

            return CostCondition && TypeResponseCondition;
        }

        public byte[] GetPduToSend(string xmlToSend)
        {
            return XmlToPdu(xmlToSend, sm);
        }

        public void SetupSecurityMaterial(string idtlt, string Key)
        {
            ProfileEntry Prof = new ProfileEntry { KEY_MANAGEMENT = Key };
            byte[] pro = GetSysT(idtlt);
            SetupSecurityMaterial(Prof, CipheringType.GloGeneralUNITS, 1, pro, DlmsProtocol.UNITS_MANAGEMENT_SYSTEM_TITLE);
        }

        /// <summary>
        /// Sovrascrive i timeout di default per la receive del TCP heder e del body con quelli letti da file di configurazione
        /// </summary>
        /// <param name="ReceiveTimeout">Valore espresso in secondi</param>
        /// <returns></returns>
        public bool SetActualTimeouts(int ReceiveTimeout)
        {
            return (wrapper as TCP_WrapperForTest).SetActualTimeouts(ReceiveTimeout);
        }

        public void SetSentInvokeId(byte NewInvokeId)
        {
            SentInvokeId = NewInvokeId;
        }

    }

    public class DlmsProtocol : DlmsBaseProtocol
    {
        public DLMS_context_info ContextInfo { get; protected set; }
        //public int NegotiatedMaxPduSize { get; protected set; }
        //public bool ConformanceBit_BlockTransferWithGet { get; protected set; }

        //Spostato in DlmsBaseProtocol Per utilizzo anche con protocollo
        //che usano il TerranovaWrapper per la codifica dei pacchetti
        //protected SecurityMaterial sm = null;

        //Spostato in DlmsBaseProtocol Per utilizzo anche con protocollo
        //che usano il TerranovaWrapper per la codifica dei pacchetti
        //protected byte SentInvokeId;
        public bool InvokeIdCheck;  //Flag di abilitazione per la verifica di corrispondenza tra InvokeId usato nelle richiesta e InvokeId ricevuto nella risposta

        //Spostato in DlmsBaseProtocol Per utilizzo anche con protocollo
        //che usano il TerranovaWrapper per la codifica dei pacchetti
        //public readonly static byte[] UNITS_MANAGEMENT_SYSTEM_TITLE = Encoding.ASCII.GetBytes("SACSACSA");

        public readonly static byte[] UNITS_BROADCAST_SYSTEM_TITLE = Encoding.ASCII.GetBytes("BROMELMO");
        public readonly static byte[] CUSTOM_UNITS_BROADCAST_SYSTEM_TITLE = Encoding.ASCII.GetBytes("SOCMELMO");
        //public readonly static byte[] UNITS_BROADCAST_SYSTEM_TITLE = Encoding.ASCII.GetBytes("SOCMELMO");
        //Sarebbe opportuno tenere PROPOSED_MAX_PDU_SIZE a 0 per lasciare la scelta sulla dimensione al dispositivo (vedi Green Book 9.1.2.3.1 Table 12)
        //Purtroppo alcuni dispositivi che ancora interpretano il valore alla vecchia maniera non accettano il valore 0 (Metersit)
        public const ushort DEFAULT_PROPOSED_MAX_PDU_SIZE = 0xffff; //1024; (1024 non piace al Landis, 0 non piace neppure al Metersit)

        //Il NameReference è tipico dell'XML lop porto qui dal DlmsBaseProtocol perchè dal DlmsBaseProtocol ho 
        //tolto ogni utilizzo della codifica XML
        protected DlmsNameReference NameReference;

        //Il flag seguente cambia il metodo di verifica di ricezione dell'ultimo blocco in una trsmissione a blocchi.
        //Normalmente l'arrivo dell'ultimo blocco è segnalato all'interno della stessa PDU ma Itron non lo fa e si andrebbe
        //incontro ad un TimeOut in attesa. Con il flag settato il controllo viene effettuato sulla dimensione dei blocchi
        //nella speranza (praticamente sempre fondata) che siano tutte uguali tranne che per l'ultimo blocco. Il flag nasconde
        //anche il TimeOut nello sfortunato caso che i blocchi siano tutti della stessa dimensione permettendo così (forse) di
        //recuperare ugualmente la comunicazione.
        public bool ItronLastBlockBug;

        /// <summary>
        /// Indica se il meter segue la norma UNITS PP (con CF47, 48, 49 e 51)
        /// </summary>
        public bool IsUNITSPP { get; set; }
        //protected string HeaderLog;

        protected ushort ProposedMaxPduSize;

        public bool UpdateFCFromExceptionResponse { get; set; } = false;

        //---------------------------------------------------------------------------------------------------------------------
        public static UInt32 BuildServerSAP(UInt16 LogicalDeviceAddress, UInt16 PhysicalDeviceAddress)
        {
            return (UInt32)LogicalDeviceAddress << 16 | PhysicalDeviceAddress;
        }
        //---------------------------------------------------------------------------------------------------------------------

        //Spostato in DlmsBaseProtocol Per utilizzo anche con protocollo
        //che usano il TerranovaWrapper per la codifica dei pacchetti
        //protected DlmsNameReference NameReference;

        protected bool PublicAssociationRequiredForIdentification;
        //Frame counter a fine comunicazione

        //Spostato in DlmsBaseProtocol Per utilizzo anche con protocollo
        //che usano il TerranovaWrapper per la codifica dei pacchetti
        //public uint? online_frame_counter { get; protected set; }

        //Spostato in DlmsBaseProtocol Per utilizzo anche con protocollo
        //che usano il TerranovaWrapper per la codifica dei pacchetti
        //public uint? offline_frame_counter { get; protected set; }

        public DlmsProtocol(IBaseDevice device, WrapperConnector wc, DlmsNameReference nr)
            : base(device, wc)
        {
            InvokeIdCheck = false;
            ContextInfo = new DLMS_context_info() { NegotiatedMaxPduSize = 100, ConformanceBit_BlockTransferWithGet = false };   //Set temporaneo per consentire l'invio dei messaggi di associazione. Poi andrà aggiornato con il valore negoziato
            //NegotiatedMaxPduSize = 100;     //Set temporaneo della MaxPduSize per consentire l'invio dei messaggi di associazione. Una volta stabilita l'associazione verrà utilizzato il valore negoziato
            protoc = Protocolli.DLMS;
            cmod = (wc.TipoDelWrapper == WrapperType.TCP) ? StrategyMode.GPRS_Inbound : StrategyMode.GSM_Outbound; //TODO (Simone) Forse non sarà sempre vera ma per ora va bene Che differenza c'è con il CommunicationMode che finisce nella strategyResult (passato nella Execute)?
            //bAnonymousAssociationActive = bPrivateAssociationActive = false;
            ItronLastBlockBug = false; //Viene messo a True per utilizzare gli Itron buggati
            ProposedMaxPduSize = DEFAULT_PROPOSED_MAX_PDU_SIZE; //Andrebbe messa a 0 per lasciare la scelta al dispositivo ma alcuni dispositivi (Metersit) non lo gradiscono
            NameReference = nr;
            PublicAssociationRequiredForIdentification = true;
            if (device != null) //devo effettuare questo test perché può capitare che il protocollo venga creato in assenza di reale device per verificarne il possibile utilizzo
            {
                _device.sHeaderLog = _device.RemoteAddress;
            }
        }

        public uint? FrameCounterLocal => sm?.localFrameCounter;

        public override void CloseCommunication()
        {
            //se il SecurityMaterial non è stato annullato (cioè non sono tornato in pubblica per il rilascio)
            //occorre memorizzare il valore nell'apposito contenitore d'altra parte non posso aspettare a rilasciare
            //il SecurityMaterial nei casi in cui devo comunicare in chiaro
            if (sm != null)
            {
                online_frame_counter = sm.localFrameCounter;
                sm = null;
            }
            base.CloseCommunication();
        }

        //public uint? FameCounterRemote
        //{
        //    get
        //    {
        //        if (sm == null)
        //            return null;
        //        return sm.remoteFrameCounter;
        //    }
        //}

        /// <summary>
        /// Inizialmente usato per cambiare la stringa di selezione XML dell'ITRON (non a norma nel COrus-CIG) in seguito riusato per consentire cambi nella gestione del livello di sicurezza
        /// </summary>
        /// <param name="nameReferenceRequested"></param>
        /// <returns></returns>
        public bool ChangeReference(DlmsNameReference nameReferenceRequested)
        {
            Type tOriginale = NameReference.GetType(),
                 tRichiesto = nameReferenceRequested.GetType();

            string sOriginale = LogHelper.GetStringAfterLastChar(tOriginale.ToString(), '.'),
                   sRichiesto = LogHelper.GetStringAfterLastChar(tRichiesto.ToString(), '.');

            if (tRichiesto.IsSubclassOf(tOriginale))
            {
                NameReference = nameReferenceRequested;
                LoggerManager.Debug("ID {0} - Subclassing current Name Reference '{1}' to '{2}'", _device.sHeaderLog, sOriginale, sRichiesto);
                return true;
            }
            LoggerManager.Warn("ID {0} - Cannot subclass current Name Reference '{1}' to '{2}'", _device.sHeaderLog, sOriginale, sRichiesto);
            return false;
        }

        public void ChangeTimeSelectorBuilder(TimeRangeSelectorType st)
        {
            if (!NameReference.ChangeTimeSelectorBuilder(st))
                LoggerManager.Error("ID {0} - Unknown Time Selector Builder '{1}' for '{2}'", _device.sHeaderLog, st, LogHelper.GetStringAfterLastChar(NameReference.ToString(), '.'));
        }

        public void ChangeIndexSelectorBuilder(IndexSelectorType st)
        {
            if (NameReference.ChangeIndexSelectorBuilder(st))
                LoggerManager.Debug("ID {0} - Index Selector Builder changed to '{1}' for '{2}'", _device.sHeaderLog, st, LogHelper.GetStringAfterLastChar(NameReference.ToString(), '.'));
            else
                LoggerManager.Error("ID {0} - Unknown Index Selector Builder '{1}' for '{2}'", _device.sHeaderLog, st, LogHelper.GetStringAfterLastChar(NameReference.ToString(), '.'));
        }

        #region Build XML requests ============================================================================================

        public string BuildXmlNormalRequest(DlmsFullObject objID, DlmsAttributeId attrId)
        {
            SentInvokeId++;
            return NameReference.BuildXmlGetRequest(SentInvokeId, objID, attrId);
        }
        public string BuildXmlNormalRequestWithSelectorEntry(DlmsFullObject objID, DlmsAttributeId attrId, UInt32 beginIndex, UInt32 endIndex)
        {
            SentInvokeId++;
            return NameReference.BuildXmlGetRequestEntry(SentInvokeId, objID, attrId, beginIndex, endIndex);
        }
        public string BuildXmlNormalRequestWithSelectorRangeTime(DlmsFullObject objID, DlmsAttributeId attrId, DateTime beginDateTime, DateTime endDateTime)
        {
            SentInvokeId++;
            return NameReference.BuildXmlGetRequestRange(SentInvokeId, objID, attrId, beginDateTime, endDateTime);
        }
        public string BuildXmlNormalRequestWithSelectorRange(DlmsFullObject objID, DlmsAttributeId attrId, string xmlSelector)
        {
            SentInvokeId++;
            return NameReference.BuildXmlGetRequestRange(SentInvokeId, objID, attrId, xmlSelector);
        }
        public string BuildXmlSelectorForRangedRequest(DlmsFullObject fullId, DlmsAttributeId attrId, object beginFtom, object endTo)
        {
            return DlmsNameReference.BuildRangeSelector(fullId, attrId, beginFtom, endTo);
        }
        public string BuildXmlNormalActionRequest(DlmsFullObject objectId, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            SentInvokeId++;
            return NameReference.BuildXmlActionRequest(SentInvokeId, objectId, methodId, methodParameters);
        }
        public string BuildXmlNormalSetRequest(DlmsFullObject objectId, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            SentInvokeId++;
            return NameReference.BuildXmlSetRequest(SentInvokeId, objectId, attributeId, setParameters);
        }
        public string BuildXmlRequestForMultiAttributes(DlmsObjectAttributeCouple[] couples)
        {
            SentInvokeId++;
            return NameReference.BuildXmlGetRequestForMultiAttributes(SentInvokeId, couples);
        }

        //public string BuildXmlRequestWithList(List<DlmsAttributeDescriptor> Requests)
        //{
        //    return NameReference.BuildXmlGetRequestWithList(Requests);
        //}

        public class SingleRequest
        {
            public DlmsObjectId Id;
            public DlmsAttributeId AttrId; //Per ora prevedo solo Get senza selezione, a complicare la vita ci penseremo poi
        }

        #endregion

        #region Identificazione ===============================================================================================

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);
            MeterCommunicationResult commRes = IdentificationRequest(identifData);
            _device.sHeaderLog = identifData.idtlt;  //Meglio mettere identifData.idtlt (pdr) o identifData.idtlt (IDTLT)
            if (commRes == MeterCommunicationResult.OK_OK)                    //Per i device idenfificati
            {
                //Tentativo di bypassare la ricerca della table nel caso di test chiamata (con parametri) per un Landisgyr 
                //L'anagrafica è sempre presente per i GME ma la condizione kpdr=null identifica che non è stata caricata dalla cache
                if (anagrafica != null && anagrafica.KPDR == null)
                    return commRes;
                if (NameReference is DlmsShortNameReference)             //Se usano lo Short Name protocol
                {
                    commRes = UpdateTableForSNReference(identifData);    //Viene caricata la CAT
                }
            }
            return commRes;
        }

        //- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

        protected virtual MeterCommunicationResult IdentificationRequest(IdentifyData identifData)
        {
            if ((OutboundMode == OutboundPolicyMode.NoOutbound))
                identifData.idtlt = _device.RemoteAddress; //Indirizzo IP del chiamante, utilizzato per determinare l'indirizzo degli eventuali 'disturbatori'
            else
            {
                // Se è un Outbound metto comunque l'IDTLT perchè l'ho chiamato io.
                identifData.idtlt = IDTLT;
            }
            MeterCommunicationResult commRes = MeterCommunicationResult.OK_OK;
            if (PublicAssociationRequiredForIdentification)
            {
                commRes = AssociationWithSecurityLevelNone();
                if (commRes != MeterCommunicationResult.OK_OK)
                {
                    LoggerManager.Warn("ID at {0} - Anonymous association failed: {1}", _device.RemoteAddress, commRes);
                    return commRes;
                }
            }
            else
                LoggerManager.Info("ID at {0} - Anonymous association skipped", _device.RemoteAddress);
            ReTry = 0;  // Inserito per evitare che un retry avvenuto durante l'AssociationWithSecurityLevelNone impedisca di andare avanti
                        // Serve per il problema dei Meteritalia che rispondono oltre i 20 secondi di timeout
            if (RequestPdr(_device.RemoteAddress, identifData) != MeterCommunicationResult.OK_OK)
            {
                //Simone: qui si arriva solo in caso di problemi di connessione perchè altrimenti ritorna OK con PDR = Unknown
                LoggerManager.Warn("ID at {0} - Anonymous connection: failed to retrieve ID", _device.RemoteAddress);
                return MeterCommunicationResult.KO_UnknownDevice;
            }
            return commRes;
        }

        #endregion

        #region CAT ===========================================================================================================

        private MeterCommunicationResult UpdateTableForSNReference(IdentifyData identifData)
        {
            //Recupero indirizzi base
            //Per evitare lunghi periodi di connessione per il recupero della tabella una copia è stata salvata nel file
            //CAT_vfw.xml che è inserito come Risorsa Embedded nell'eseguibile.
            //A seguito della identificazione si potrà estrarre da anagrafica la versione FW utilizzata e quindi la tabella corrispondente
            //TODO Simone: il file contenente la tabella è identificato dalla versione firmware: qualora due costruttori diversi realizzassero due dispositivi diversi ma
            //con lo stesso identificativo firmware saremo nei guai. Occorre penare ad aggiungere qualche altro campo per creare chiavi univoche.

            StrategyRegistryEnhanced anagrafica = null;
            //PDRInfoSource.CopyRegistryByIDTLT(identifData.idtlt, ref anagrafica);
            try
            {
                IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();
                pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica);
            }
            catch (Exception ex)
            {
                LoggerManager.Warn("Exception: " + ex.Message, ex);
            }
            if (anagrafica == null)
            {
                UpdateUnknownMeters(identifData.idtlt, RemoteAddress);
                return MeterCommunicationResult.KO_UnknownDevice;
            }
            MeterCommunicationResult requestResult = MeterCommunicationResult.OK_OK;
            XmlDocument xDoc = new XmlDocument();
            bool CATLoaded = false;

            //Modifica del 8/1/13 by Simone
            Stream CATstream = FileOperations.CAT_InputStream(identifData.idtlt, anagrafica.VF);

            if (CATstream != null)
            {
                try
                {
                    xDoc.Load(CATstream);
                    CATLoaded = true;
                    CATstream.Close();
                }
                catch (XmlException)
                {
                    // eccezione sollevata anche nel caso in cui il file sia vuoto "Root element missing"
                    CATstream.Close();
                    FileOperations.DeleteFileCATByDeviceId(identifData.idtlt);
                }
            }

            // se non è stato letto da file, lo richiedo al dispositivo remoto
            if (!CATLoaded)
            {
                LoggerManager.Debug("ID {0} - Unknown device ... reading CAT from remote", identifData.idtlt);
                xDoc = RetrieveCAT(identifData.idtlt, ref requestResult);   //<--- Metodo estratto per leggibilità
                //TODO Simone ... studiare meglio
                //Il prelievo da dispositivo della CAT si potrebbe essere reso necesario perchè in anagrafica non era presente la versione del FW
                //Una volta caricata la CAT è opportuno procedere con la lettura della versione FW per verificare se salvare o meno la CAT stessa
                //La lettura però è molto legata alla strategia quindi sarebbe meglio rimandarla e fare eseguire il tutto alla strategia
                if (xDoc != null && xDoc.ChildNodes.Count > 0)
                {
                    StoreCAT(identifData.idtlt, anagrafica.VF, xDoc);           //<--- Metodo estratto per leggibilità
                }
            }
            //fine modifica

            if (requestResult == MeterCommunicationResult.OK_OK && xDoc?.SelectSingleNode("//Data/Array/@Qty") != null)
            {
                LoggerManager.Debug("ID {0} - Detected 0x{1} table entries", identifData.idtlt, xDoc.SelectSingleNode("//Data/Array/@Qty").Value);
                ((DlmsShortNameReference)NameReference).UpdateTable(xDoc);
            }
            else
                LoggerManager.Warn("ID {0} - Address table update failed", identifData.idtlt);
            return requestResult;
        }

        public void LoadNewCat(string IDTLT, string sVersioneFirmware)
        {
            Stream CATstream = FileOperations.CAT_InputStream(IDTLT, sVersioneFirmware);
            XmlDocument xDoc = new XmlDocument();
            if (CATstream != null)
            {
                try
                {
                    xDoc.Load(CATstream);
                    CATstream.Close();
                }
                catch (XmlException)
                {
                    // eccezione sollevata anche nel caso in cui il file sia vuoto "Root element missing"
                    CATstream.Close();
                    FileOperations.DeleteFileCATByDeviceId(_device.sHeaderLog);
                }
            }
             ((DlmsShortNameReference)NameReference).UpdateTable(xDoc);
        }

        /// <summary>
        /// Metodo inserito per recuperare informazioni sui meter che hanno chiamato ma sono sconosciuti al sistema
        /// </summary>
        /// <param name="id">LDN</param>
        /// <param name="address">Indirizzo remoto del Device (IP, NumTel, ...)</param>
        private void UpdateUnknownMeters(string id, string address)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(address))
                return;
            if (id.Contains("."))                                       //È un indirizzo IP
                return;

            ISacRedis redis = SacApplication.Current.GetRedis();

            if (redis.IsLdnInCensimentoLdn(id)) //È già noto
                return;
            LoggerManager.Info("New element for the unknown LDN table: LDN {0} from {1}", id, address);

            redis.AddPdrLdnCouple(address, id);
        }

        //sarebbe meglio gestire il salvataggio con la VF letta, non con quella da anagrafica ... non si corre il rischio di sbagliare CAT?
        public bool StoreCAT(string sIdentifiedPDR, string sVF, XmlDocument xDoc)
        {
            Stream CATstream;
            //Intercetto eventuali errori nel salvataggio delle informazioni per consentire cmq la prosecuzione della comunicazione con il dispositivo remoto
            try
            {
                if (string.IsNullOrEmpty(sVF) || sVF.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                    CATstream = FileOperations.CAT_OutputStream(sIdentifiedPDR, sIdentifiedPDR);  //In caso di VF non usabile come filename ripiego sul PDR
                else
                    CATstream = FileOperations.CAT_OutputStream(sIdentifiedPDR, sVF);
                xDoc.Save(CATstream);
                CATstream.Close();
                //TODO (Simone) Inviare una mail di segnalazione che è stato trovato un nuovo dispositivo? Così potremmo poi inserirlo come risorsa embedded
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"ID {sIdentifiedPDR} - Error writing external resource file for FW {sVF}: {ex.Message}");
                return false;
            }
            return true;
        }

        public XmlDocument RetrieveCAT(string sIdentifiedPDR, ref MeterCommunicationResult requestResult)
        {
            XmlDocument xDoc;
            DlmsFullObject dlmsFO = new DlmsFullObject(DlmsObjectId.CurrentAssociation, null); //CurrentAssociation è standard posso parrasa da Id a Full tranquillamente

            string sRequest = NameReference.BuildXmlGetRequest(0, dlmsFO, DlmsAttributeId.Attr2);
            xDoc = RequestXmlResponse(sRequest, sIdentifiedPDR, ref requestResult);
            return xDoc;
        }

        //public XmlDocument RetrieveXmlResponse(DlmsObjectId objId, DlmsAttributeId attrId, string sHeaderLog, ref MeterCommunicationResult requestResult)
        //{
        //    DlmsFullObject dlmsFO = new DlmsFullObject(objId, null);
        //    SentInvokeId++;
        //    string sRequest = NameReference.BuildXmlGetRequest(SentInvokeId, dlmsFO, attrId);
        //    return RequestXmlResponse(sRequest, sHeaderLog, ref requestResult);
        //}


        #endregion

        #region Gestione delle Associazioni ===================================================================================
        //========= N O   S E C U R I T Y ===========
        /// <summary>
        /// Il metodo viene richiesto dai PDR che hanno bisogno di una associazione in chiaro. Per default viene utilizzato il profilo pubblico (16) sul dispositivo logico 1 e fisico 0
        /// </summary>
        /// <returns>Esito della comunicazione e quindi della associazione</returns>
        public virtual MeterCommunicationResult AssociationWithSecurityLevelNone()
        {
            return AssociationWithSecurityLevelNone(CLIENT_SAP_PUBLIC_PROFILE, SERVER_SAP_LOGICALDEVICE, SERVER_SAP_PHYSICALDEVICE);
        }
        /// <summary>
        /// Il metodo viene richiesto dai PDR che hanno bisogno di una associazione in chiaro utilizzando un profilo custom. Per default viene usato il dispositivo logico 1 e fisico 0
        /// </summary>
        /// <param name="clientProfile">Client da utilizzare per l'associazione</param>
        /// <returns>Esito della comunicazione e quindi della associazione</returns>
        public MeterCommunicationResult AssociationWithSecurityLevelNone(ushort clientProfile)
        {
            return AssociationWithSecurityLevelNone(clientProfile, SERVER_SAP_LOGICALDEVICE, SERVER_SAP_PHYSICALDEVICE);
        }
        /// <summary>
        /// Il metodo viene richiesto dai PDR che hanno bisogno di una associazione in chiaro utilizzando un profilo custom su qualsiasi dispositivo logico e fisico
        /// </summary>
        /// <param name="clientProfile">Client da utilizzare per l'associazione</param>
        /// <param name="LogicalDeviceAddress">Indirizzo logico del server</param></param>
        /// <param name="PhysicallDeviceAddress">Indirizzo fisico del server</param></param>
        /// <returns>Esito della comunicazione e quindi della associazione</returns>
        public virtual MeterCommunicationResult AssociationWithSecurityLevelNone(ushort clientProfile, ushort LogicalDeviceAddress, ushort PhysicalDeviceAddress)
        {
            try
            {
                MeterCommunicationResult commRes;
                //CurrentProfile = ProfileAnonymous;
                LoggerManager.Debug($"Device at {_device.sHeaderLog} - Requesting for association with NO security");
                string associationXML = NameReference.BuildXmlAssocationSecurityNo(ProposedMaxPduSize);
                commRes = RequestAssociation(associationXML, clientProfile, BuildServerSAP(LogicalDeviceAddress, PhysicalDeviceAddress));
                //bAnonymousAssociationActive = (commRes == MeterCommunicationResult.OK_OK);
                return commRes;
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info($"Device at {_device.sHeaderLog} - {ex.Message}");
                throw;
            }
        }
        //========= L O W   L E V E L    S E C U R I T Y ===========
        /// <summary>
        /// Il metodo viene richiesto dai PDR che hanno bisogno di una associazione con PASSWORD. Per default viene utilizzato il profilo amministrativo (1) sul dispositivo logico 1 e fisico 0
        /// </summary>
        /// <param name="Anagrafica">Dispositivo da associare (e di cui ricercare la password)</param>
        /// <returns>Esito della comunicazione e quindi della associazione</returns>
        public virtual MeterCommunicationResult AssociationWithSecurityLevelLow(StrategyRegistryEnhanced Anagrafica)
        {
            return AssociationWithSecurityLevelLow(Anagrafica, CLIENT_SAP_MANAGEMENT_PROFILE, SERVER_SAP_LOGICALDEVICE, 0, false);
        }
        /// <summary>
        /// Il metodo viene richiesto dai PDR che hanno bisogno di una associazione con PASSWORD utilizzando uno specifico profilo sul dispositivo logico 1 e fisico 0
        /// </summary>
        /// <param name="Anagrafica">Dispositivo da associare (e di cui ricercare la password)</param>
        /// <param name="clientProfile">Client da utilizzare per l'associazione</param>
        /// <returns>Esito della comunicazione e quindi della associazione</returns>
        public MeterCommunicationResult AssociationWithSecurityLevelLow(StrategyRegistryEnhanced Anagrafica, ushort clientProfile)
        {
            return AssociationWithSecurityLevelLow(Anagrafica, clientProfile, SERVER_SAP_LOGICALDEVICE, 0, false);
        }
        /// <summary>
        /// Il metodo viene richiesto dai PDR che hanno bisogno di una associazione con PASSWORD utilizzando uno specifico profilo sul dispositivo logico 1 e fisico 0
        /// </summary>
        /// <param name="Anagrafica">Dispositivo da associare (e di cui ricercare la password)</param>
        /// <param name="clientProfile">Client da utilizzare per l'associazione</param>
        /// <param name="sm">Chiavi da utilizzare per la cifratura della UserInfo</param>
        /// <returns>Esito della comunicazione e quindi della associazione</returns>
        public MeterCommunicationResult AssociationWithSecurityLevelLow(StrategyRegistryEnhanced Anagrafica, ushort clientProfile, bool encrption_required)
        {
            return AssociationWithSecurityLevelLow(Anagrafica, clientProfile, SERVER_SAP_LOGICALDEVICE, 0, encrption_required);
        }
        /// <summary>
        /// Il metodo viene richiesto dai PDR che hanno bisogno di una associazione con PASSWORD utilizzando uno specifico profilo su uno specifico indirizzo logico (l'inirizzo fisico è sempre 0)
        /// </summary>
        /// <param name="Anagrafica">Dispositivo da associare (e di cui ricercare la password)</param>
        /// <param name="clientProfile">Client da utilizzare per l'associazione</param>
        /// <param name="deviceAddress">Indirizzo logico del server</param>
        /// <returns>Esito della comunicazione e quindi della associazione</returns>
        public MeterCommunicationResult AssociationWithSecurityLevelLow(StrategyRegistryEnhanced Anagrafica, ushort clientProfile, ushort deviceAddress)
        {
            return AssociationWithSecurityLevelLow(Anagrafica, clientProfile, deviceAddress, 0, false);
        }
        /// <summary>
        /// Il metodo viene richiesto dai PDR che hanno bisogno di una associazione con PASSWORD utilizzando uno specifico profilo su uno specifico indirizzo logico  e fisico
        /// </summary>
        /// <param name="Anagrafica">Dispositivo da associare (e di cui ricercare la password)</param>
        /// <param name="clientProfile">Client da utilizzare per l'associazione</param>
        /// <param name="LogicalDeviceAddress">Indirizzo logico del server</param></param>
        /// <param name="PhysicallDeviceAddress">Indirizzo fisico del server</param></param>
        /// <returns>Esito della comunicazione e quindi della associazione</returns>
        public virtual MeterCommunicationResult AssociationWithSecurityLevelLow(StrategyRegistryEnhanced Anagrafica, ushort clientProfile, ushort LogicalDeviceAddress, ushort PhysicallDeviceAddress, bool encryption_required)
        {
            try
            {
                MeterCommunicationResult commRes;
                //string password = GetPassword(pdr);
                string password = Anagrafica.Profile.PSW0;

                //Può essere utile resettare questi valori? Sicuramente se si passasse da una connessione cifrata ad una in chiaro ma non dovrebbe succedere mai
                //NameReference.Ciphering = CipheringType.None;
                //sm = null;
                if (password == null) //Metersit: occorre poter usare una associazione con password usando una password di lunghezza 0!
                    return MeterCommunicationResult.KO_SecurityMissing;
                LoggerManager.Debug($"ID {Anagrafica.IDTLT} - Requesting association with LOW security");
                //if (encryption_required && sm == null)

                string associationXML = NameReference.BuildXmlAssocationSecurityLow(password, ProposedMaxPduSize, sm);
                LoggerManager.Debug($"ID {Anagrafica.IDTLT} - Association Request XML: {LogHelper.StripXmlText(associationXML)}");
                commRes = RequestAssociation(associationXML, clientProfile, BuildServerSAP(LogicalDeviceAddress, PhysicallDeviceAddress));
                //bPrivateAssociationActive = (commRes == MeterCommunicationResult.OK_OK);
                return commRes;
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info($"ID {Anagrafica.IDTLT} - {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {Anagrafica.IDTLT} - Exception {ex.Message}", ex);
                throw;
            }
        }
        //========= H I G H   L E V E L    S E C U R I T Y ===========
        /// <summary>
        /// Il metodo viene richiesto dai PDR che hanno bisogno di una associazione sicura. Per default viene utilizzato il profilo amministrativo (1) sul dispositivo logico 1 e fisico 0
        /// </summary>
        /// <param name="Anagrafica">Dispositivo da associare (e di cui ricercare la password)</param>
        /// <param name="clientProfile">Client da utilizzare per l'associazione</param>
        /// <returns>Esito della comunicazione e quindi della associazione</returns>
        public MeterCommunicationResult AssociationWithSecurityLevelHigh(StrategyRegistryEnhanced Anagrafica, ushort clientProfile)
        {
            return AssociationWithSecurityLevelHigh(Anagrafica, clientProfile, SERVER_SAP_LOGICALDEVICE, 0);
        }
        /// <summary>
        /// Il metodo viene richiesto dai PDR che hanno bisogno di una associazione sicura. Per default viene utilizzato il profilo amministrativo (1) sul dispositivo logico 1 e fisico 0
        /// </summary>
        /// <param name="Anagrafica">Dispositivo da associare (e di cui ricercare la password)</param>
        /// <param name="clientProfile">Client da utilizzare per l'associazione</param>
        /// <param name="LogicalDeviceAddress">Indirizzo logico del server</param></param>
        /// <param name="PhysicallDeviceAddress">Indirizzo fisico del server</param></param>
        /// <returns>Esito della comunicazione e quindi della associazione</returns>
        public MeterCommunicationResult AssociationWithSecurityLevelHigh(StrategyRegistryEnhanced Anagrafica, ushort clientProfile, UInt16 LogicalDeviceAddress, UInt16 PhysicalDeviceAddress)
        {
            //MeterCommunicationResult commResult = MeterCommunicationResult.OK_OK;
            SetupSecurityMaterial(Anagrafica.Profile, CipheringType.Global, 0, null, null);
            LoggerManager.Debug($"ID {Anagrafica.IDTLT} - Requesting for association with HIGH security");
            string associationXML = NameReference.BuildXmlAssocationSecurityHigh(sm, ProposedMaxPduSize);
            return RequestAssociation(associationXML, clientProfile, BuildServerSAP(LogicalDeviceAddress, PhysicalDeviceAddress));
        }

        //- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

        private MeterCommunicationResult RequestAssociation(string associationXML, ushort client_sap, uint server_sap)
        {
            SetupEndPoints(client_sap, server_sap);

            if (!wrapper.bConnected && !wrapper.Connect())
            {
                LoggerManager.Error($"ID {_device.sHeaderLog} - HDLC connection error: {wrapper.sErrorResult}");
                return MeterCommunicationResult.NOK_MalformedPacket;
            }

            byte[] associationRequest = XmlToPdu(associationXML, sm);

            byte[] associationResponse;
            MeterCommunicationResult requestResult = SendReceive(associationRequest, out associationResponse);
            if (requestResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Association failed for Communication error: {requestResult}");
                return requestResult;
            }

            int iAssociationResult = ExtractAssociationResult(associationResponse, sm);
            if (iAssociationResult == 0 && sm != null)
            {
                if (sm.stoc != null)
                {
                    LoggerManager.Info("ID {0} - HLS: remoteSystemTitle = {1}, StoC = {2}",
                        _device.sHeaderLog,
                        StringByteHelper.ByteArrayToString(sm.remoteSystemTitle),
                        StringByteHelper.ByteArrayToString(sm.stoc));
                    iAssociationResult = CompleteHLSAssociation(associationResponse);
                }
                else
                    NameReference.Ciphering = CipheringType.Dedicated;
            }

            if (iAssociationResult != 0)
            {   //Fallimento nella associazione
                LoggerManager.Warn("ID {0} - Association: rejected-{1}", _device.sHeaderLog, (iAssociationResult == 1) ? "permanent" : "transient");
                switch (iAssociationResult)
                {
                    case 1:     //Rejected-permanent Questo va bene per la seconda associazione, ma se viene rifiutata la prima??????
                    case 2:     //Rejected-transient
                        return MeterCommunicationResult.KO_RejectedRequest;
                    case -2:    //Timeout nella richiesta di autenticazione (HLS)
                        return MeterCommunicationResult.KO_HostNotResponding;
                    case -1:    //Risposta mal formattata
                    default:
                        return MeterCommunicationResult.NOK_MalformedPacket;
                }
            }
            return MeterCommunicationResult.OK_OK;
        }

        protected int CompleteHLSAssociation(byte[] associationResponse)
        {
            //Passo 3: elaboro il StoC e mando al misuratore l'authentication tag ottenuto
            byte[] normActionResponse;
            switch (SendStoCAuthTag(out normActionResponse))
            {
                case MeterCommunicationResult.NOK_MalformedPacket:
                    return -1;
                case MeterCommunicationResult.NOK_HostNotResponding:
                    return -2;
            }
            //Passo 4: nella risposta al method invocation del passo 3 c'è il challenge CtoS elaborato, ossia l'authentication tag calcolato che il misuratore
            //ha calcolato sul CtoS. Devo estrarre la risposta e verificare la autenticazione attraverso il metodo rsm.decrypt passandogli un array nullo.
            byte[] receivedCtoSTag;
            byte[] receivedCtoSTagFrameCounter;

            if (!ExtractCtoSAuthTag(normActionResponse, out receivedCtoSTag, out receivedCtoSTagFrameCounter))
            {
                return -1;
            }
            //Non può succedere: in caso si solleva prima un'eccezione
            //if ((receivedCtoSTag == null) || (receivedCtoSTagFrameCounter == null))
            //{
            //    return -1;
            //}

            //Passo 5 devo verificare la autenticazione.
            //Devo verificare la autenticazione del cToSAuthTag, ossia devo verificare che l'authentication tag calcolato da me sul 
            //challenge clientToServer sia uguale a quella che lui mi ha rimandato indietro
            //La Authentication Tag è calcolata usando il GMAC su SC || AK || StoC (Green book pag 134)
            List<byte> additionalAuthenticatedData = new List<byte>(1 + sm.authenticationKey.Length + sm.ctos.Length);
            additionalAuthenticatedData.Add((byte)SecurityControl.SC_A);
            additionalAuthenticatedData.AddRange(sm.authenticationKey);
            additionalAuthenticatedData.AddRange(sm.ctos);
            sm.remoteFrameCounter = SecurityMaterial.ByteArrayToUint(receivedCtoSTagFrameCounter, 0, 4);
            //LoggerManager.Debug("ID {0} - remoteFrameCounter = {1}", _device.sHeaderLog, sm.remoteFrameCounter);

            //byte[] additionalAuthenticatedData = new byte[1 + sm.authenticationKey.Length + sm.ctos.Length];            
            //additionalAuthenticatedData[0] = (byte)SecurityControl.SC_A;
            //Array.Copy(sm.authenticationKey, 0, additionalAuthenticatedData, 1, sm.authenticationKey.Length);
            //Array.Copy(sm.ctos, 0, additionalAuthenticatedData, sm.authenticationKey.Length + 1, sm.ctos.Length);
            //sm.remoteFrameCounter = SecurityMaterial.ByteArrayToUint(receivedCtoSTagFrameCounter, 0, 4);

            byte[] computedCtoSTag = sm.verifyGMAC(additionalAuthenticatedData.ToArray(), receivedCtoSTagFrameCounter, KeyType.Global);
            LoggerManager.Info($"ID {_device.sHeaderLog} - Computed: CtoS_Tag = {StringByteHelper.ByteArrayToString(computedCtoSTag)}");

            //LoggerManager.Debug("ID {0}: sm.ctos: {1}", _device.sHeaderLog, StringByteHelper.ByteArrayToString(sm.ctos));
            //LoggerManager.Debug("ID {0}: cToSAuthTag: {1}", _device.sHeaderLog, StringByteHelper.ByteArrayToString(receivedCtoSTag));
            //LoggerManager.Debug("ID {0}: receivedCtoSTagFrameCounter: {1}", _device.sHeaderLog, StringByteHelper.ByteArrayToString(receivedCtoSTagFrameCounter));
            //LoggerManager.Debug("ID {0}: additionalAuthenticatedData: {1}", _device.sHeaderLog, StringByteHelper.ByteArrayToString(additionalAuthenticatedData));
            //LoggerManager.Debug("ID {0}: sm.globalEncryptionKey: {1}", _device.sHeaderLog, StringByteHelper.ByteArrayToString(sm.globalEncryptionKey));
            //LoggerManager.Debug("ID {0}: sm.dedicatedEncryptionKey: {1}", _device.sHeaderLog, StringByteHelper.ByteArrayToString(sm.dedicatedEncryptionKey));
            //LoggerManager.Debug("ID {0}: sm.authenticationKey: {1}", _device.sHeaderLog, StringByteHelper.ByteArrayToString(sm.authenticationKey));
            //LoggerManager.Debug("ID {0}: Auth tag ricevuto dal misuratore: {1}", _device.sHeaderLog, StringByteHelper.ByteArrayToString(receivedCtoSTag));
            //LoggerManager.Debug("ID {0}: Auth tag calcolato dal SAC:       {1}", _device.sHeaderLog, StringByteHelper.ByteArrayToString(computedCtoSTag));
            //LoggerManager.Debug("ID {0} - sm.remoteSystemTitle = {1}", _device.sHeaderLog, StringByteHelper.ByteArrayToString(sm.remoteSystemTitle));
            //LoggerManager.Debug("ID {0} - sm.remoteFrameCounter = {1:X}", _device.sHeaderLog, sm.remoteFrameCounter);
            //LoggerManager.Debug("ID {0}: Provo con un parametro in meno. Tag = {1}",  _device.sHeaderLog, StringByteHelper.ByteArrayToString(computedCtoSTag));

            //Devo verificare che il tag calcolato da me e quello che mi è stato inviato dal misuratore siano uguali
            if (!computedCtoSTag.SequenceEqual(receivedCtoSTag))
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Client to Server challenge failed. Communication break!");
                return 1;
            }
            //da questo momento il Security Material è definitivo e la comunicazione procede cifrata
            NameReference.Ciphering = CipheringType.Dedicated;
            return 0;
        }

        protected MeterCommunicationResult SendStoCAuthTag(out byte[] normActionResponse)
        {
            //NB: Dall'esempio inviato da Elster si ha la conferma che il Frame counter usato per il calcolo del
            //tag di autenticazione deve essere lo stesso del pacchetto con cui tale tag verrà inviato al misuratore.
            //Per adesso il SAC per comodità non incrementa mai il frame counter, ma se si dovesse decidere di incrementarlo
            //dobbiamo fare attenzione a calcolare il tag col frame counter del pacchetto che verrà usato per mandare il tag

            MeterCommunicationResult result = MeterCommunicationResult.OK_OK;
            //Devo trasformare RespondingAuthenticationValue in un array di bytes autenticarlo e rimandare indietro il tag di autenticazione

            //La Authentication Tag è calcolata usando il GMAC su SC || AK || StoC (Green book pag 134)
            List<byte> additionalAuthenticatedData = new List<byte>(1 + sm.authenticationKey.Length + sm.stoc.Length);
            additionalAuthenticatedData.Add((byte)SecurityControl.SC_A);
            additionalAuthenticatedData.AddRange(sm.authenticationKey);
            additionalAuthenticatedData.AddRange(sm.stoc);

            //byte[] additionalAuthenticatedData = new byte[1 + sm.authenticationKey.Length + sToCByteArr.Length];
            //additionalAuthenticatedData[0] = (byte)SecurityControl.SC_A;
            //Array.Copy(sm.authenticationKey, 0, additionalAuthenticatedData, 1, sm.authenticationKey.Length);
            //Array.Copy(sToCByteArr, 0, additionalAuthenticatedData, sm.authenticationKey.Length + 1, sToCByteArr.Length);

            byte[] authenticationTag = sm.GMAC(additionalAuthenticatedData.ToArray(), KeyType.Global);
            LoggerManager.Debug($"ID {_device.sHeaderLog} - Authentication Tag: {StringByteHelper.ByteArrayToString(authenticationTag)}");
            //Devo inviare F(StoC) ossia SC || FC || T (Green book pag 134)
            List<byte> sc_fc_tagStoC = new List<byte>(1 + 4 + authenticationTag.Length);
            sc_fc_tagStoC.Add((byte)SecurityControl.SC_A);
            sc_fc_tagStoC.AddRange(sm.localFrameCounterByteArray);
            sc_fc_tagStoC.AddRange(authenticationTag);

            //byte[] sc_fc_tagStoC = new byte[1 + 4 + authenticationTag.Length];
            //sc_fc_tagStoC[0] = (byte)SecurityControl.SC_A;
            //byte[] locFrameCount = sm.localFrameCounterByteArray;
            //Array.Copy(locFrameCount, 0, sc_fc_tagStoC, 1, locFrameCount.Length);
            //Array.Copy(authenticationTag, 0, sc_fc_tagStoC, 5, authenticationTag.Length);

            //LoggerManager.Debug("sc_fc_tagStoC  = {0}", StringByteHelper.ByteArrayToString(sc_fc_tagStoC));
            LoggerManager.Debug($"ID {_device.sHeaderLog} - SC||FC||T(StoC) = {StringByteHelper.ByteArrayToString(sc_fc_tagStoC)}");

            //devo inviare processedStoC
            DlmsFullObject currentAssoc = new DlmsFullObject(DlmsObjectId.CurrentAssociation, DlmsObjectInfo_Default.GetInfo(DlmsObjectId.CurrentAssociation));
            string processedStoCStr = StringByteHelper.ByteArrayToString(sc_fc_tagStoC);
            List<DlmsDataParameter> methodParameters = new List<DlmsDataParameter>();
            methodParameters.Add(new DlmsDataParameter(DlmsDataType.OctetString, processedStoCStr));
            //Il NameReference.Ciphering è a None quindi la Action non viene codificata
            string normActionRequest = BuildXmlNormalActionRequest(currentAssoc, DlmsMethodId.Method1, methodParameters);
            //LoggerManager.Debug("ID {0}: normActionRequest: {1}", _device.sHeaderLog, normActionRequest);
            LoggerManager.Debug($"ID {_device.sHeaderLog} - Sending XML: {LogHelper.StripXmlText(normActionRequest)}");
            //byte[] normActionRequestPdu = DlmsProtocol.XmlToPdu(normActionRequest, sm);
            byte[] normActionRequestPdu = XmlToPdu(normActionRequest, sm);
            //LoggerManager.Debug("ID {0}: Devo inviare il seguente campo information: {1}", HeaderLog, LogHelper.HexFormat(normActionRequestPdu));

            //Invio la PDU
            result = SendReceive(normActionRequestPdu, out normActionResponse);
            if (result != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog}: association: communication error {result}");
            }
            return result;
        }

        protected bool ExtractCtoSAuthTag(byte[] normActionResponse, out byte[] cToSAuthTag, out byte[] cToSAuthTagFrameCounter)
        {
            //Nella risposta ho  SC || FC || TAG
            cToSAuthTag = null;
            cToSAuthTagFrameCounter = null;

            if (normActionResponse == null || normActionResponse.Length == 0)
            {
                return false;
            }

            string xmlResponse = PduToXml(normActionResponse, sm);
            LoggerManager.Debug($"ID {_device.sHeaderLog} - Method invocation response XML:{LogHelper.StripXmlText(xmlResponse)}");

            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(xmlResponse);
            string strResult = ExtractXmlValue(xmlDocument, "ActionResponse", "/ActionResponse/ActionResponseNormal/ActionResponseWithOptionalData/Result");
            if (strResult == null)
                return false;

            LoggerManager.Debug("ID {0} - strResult = {1}", _device.sHeaderLog, strResult);
            //Verifica accettatazione dell'auth tag del StoC
            if ((strResult == "Success") || (strResult == "00") || (strResult == "0"))  //Success
            {
                //Vado a vedere anche il parametro opzionale
                strResult = ExtractXmlValue(xmlDocument, null, "/ActionResponse/ActionResponseNormal/ActionResponseWithOptionalData/DataResult/ReturnParameters/OctetString");
                LoggerManager.Debug($"ID {_device.sHeaderLog} - strResult = {strResult}");

                string CtoS_Tag = strResult.Substring(10, 24);
                string CtoS_FrameCnt = strResult.Substring(2, 8);
                LoggerManager.Info($"ID {_device.sHeaderLog} - SC = 10, Received: CtoS_Tag = {CtoS_Tag}, CtoS_FrameCnt = {CtoS_FrameCnt}");

                cToSAuthTag = StringByteHelper.StringToByteArray(CtoS_Tag);
                cToSAuthTagFrameCounter = StringByteHelper.StringToByteArray(CtoS_FrameCnt);

                //byte[] sc_fc_tagCtoS;
                //sc_fc_tagCtoS = StringByteHelper.StringToByteArray(strResult);
                //cToSAuthTag = new byte[12];
                //cToSAuthTagFrameCounter = new byte[4];
                //Array.Copy(sc_fc_tagCtoS, 1, cToSAuthTagFrameCounter, 0, 4);
                //Array.Copy(sc_fc_tagCtoS, 5, cToSAuthTag, 0, 12);
                return true;
            }
            return false;
        }

        public bool FirstAssociationDone = false;
        /// <summary>
        /// Estrazione valore della risposta ad una richiesta di associazione
        /// </summary>
        /// <param name="response">buffer di byte con la risposta ricevuta</param>
        /// <returns>-2: Conformance negoziata non accettabile, -1: error, 0: accepted, 1:rejected-permanent, 2: rejected-transient</returns>
        /// <remarks>Questo metodo potrebbe (dovrebbe) avere parti comuni col DataManager</remarks>
        protected int ExtractAssociationResult(byte[] response, SecurityMaterial keys)
        {
            if (response == null || response.Length == 0)
                return -1;

            string xmlResponse;
            try
            {
                xmlResponse = PduToXml(response, keys);
                LoggerManager.Debug("ID {0} - Association response XML:{1}", _device.sHeaderLog, LogHelper.StripXmlText(xmlResponse));
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception decoding association response {1}", _device.sHeaderLog, ex.Message);
                return -1;
            }

            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(xmlResponse);

            string strResult = ExtractXmlValue(xmlDocument, "AssociationResponse", "/AssociationResponse/AssociationResult");
            if (strResult == null)
                return -1;

            //Verifica accettatazione associazione
            try
            {
                if (strResult == "00")  //Success
                {
                    ContextInfo.NegotiatedMaxPduSize = int.Parse(ExtractXmlValue(xmlDocument, null, "//InitiateResponse/NegotiatedMaxPduSize"), NumberStyles.HexNumber);

                    string xPath = "//InitiateResponse/NegotiatedConformance/ConformanceBit";
                    List<XmlNode> ConformanceBits = new List<XmlNode>(xmlDocument.SelectNodes(xPath).Cast<XmlNode>());
                    ContextInfo.ConformanceBit_BlockTransferWithGet = (ConformanceBits.Find(p => (p.Attributes.GetNamedItem("Name").Value == "BlockTransferWithGet")) != null);

                    LoggerManager.Debug("ID {0} - Association result: 'success' with MaxPduSize of {1} bytes", _device.sHeaderLog, ContextInfo.NegotiatedMaxPduSize);
                    FirstAssociationDone = true;
                    return 0;
                }
                else                   //Failure
                {
                    int result = XmlConvert.ToInt32(strResult);
                    LoggerManager.Warn("ID {0} - Association failed: '{1}'", _device.sHeaderLog, strResult);
                    return result;
                }
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info("ID unknown - Closing thread {0}", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", ex, _device.sHeaderLog, ex.Message);
            }
            return -1;
        }

        #endregion

        #region Release =======================================================================================================

        public MeterCommunicationResult RequestRelease()
        {
            string sReleaseRequest = NameReference.BuildXmlReleaseRequest();
            return RequestRelease(sReleaseRequest);
        }
        public MeterCommunicationResult RequestRelease(ReleaseRequestReason rrr)
        {
            string sReleaseRequest = NameReference.BuildXmlReleaseRequest(rrr);
            return RequestRelease(sReleaseRequest);
        }
        private MeterCommunicationResult RequestRelease(string xmlRequest)
        {
            LoggerManager.Info("ID {0} - Releasing association profile {1}", RemoteID, wrapper.connectionParams.ClientSAP);
            byte[] releasseRequest = XmlToPdu(xmlRequest, sm);
            byte[] associationResponse;
            MeterCommunicationResult requestResult = SendReceive(releasseRequest, out associationResponse);
            return requestResult;
        }

        public MeterCommunicationResult ItronBuggedRequestReleaseWithoutDisconnection()
        {
            string sReleaseRequest = NameReference.BuildXmlReleaseRequest();
            LoggerManager.Info("ID {0} - Releasing association profile {1} with bugged Itron version", RemoteID, wrapper.connectionParams.ClientSAP);
            byte[] releasseRequest = XmlToPdu(sReleaseRequest, sm);
            releasseRequest[releasseRequest.Length - 1] = 0x03;
            byte[] associationResponse;
            MeterCommunicationResult requestResult = SendReceive(releasseRequest, out associationResponse);
            return requestResult;
        }
        #endregion

        #region Pre-set Associations ==========================================================================================

        /// <summary>
        /// Da usare con la UNI-TS 11291-11-2 che definisce le associazioni pre-stabilite (anche se a rigore la PUBLIC prestabilita non è prevista)
        /// </summary>
        /// <param name="sID">Stringa per log</param>
        /// <param name="client_sap">ID del client</param>
        /// <remarks>Utile per riprendere una precedente associazione non ancora chiusa</remarks>
        public virtual bool PresetPublicAssociation(string sID)
        {
            LoggerManager.Debug("ID {0} - Setting up pre-established public association", sID);
            if (sm != null)
            {
                online_frame_counter = sm.localFrameCounter;
                sm = null;
            }
            SetupEndPoints(CLIENT_SAP_PUBLIC_PROFILE, BuildServerSAP(SERVER_SAP_LOGICALDEVICE, SERVER_SAP_PHYSICALDEVICE));               //Impostazione SAP
            //Valori base della Associazione
            ContextInfo.NegotiatedMaxPduSize = 1024;
            ContextInfo.ConformanceBit_BlockTransferWithGet = true;
            NameReference.Ciphering = CipheringType.None;
            return true;
        }
        //public enum UNITS_PresetAssociation : ushort //Secondo la UNI/TS 11291-10:2013
        //{
        //    Public = 16,     //Esplicita
        //    Management = 1,  //Pre-stabilita
        //    Authority = 48,  //Pre-stabilita
        //    Installer = 3,   //Esplicita
        //}

        public bool PresetManagementAssociation(StrategyRegistryEnhanced Anagrafica, uint? counter, CipheringType Ciphering, byte[] remote_sysT, byte[] local_sysT, DLMS_context_info PresetContext)
        {
            LoggerManager.Debug("ID {0} - Setting up preset association #{1}", Anagrafica.IDTLT, CLIENT_SAP_MANAGEMENT_PROFILE);
            try
            {
                if (!counter.HasValue)
                {
                    if (online_frame_counter != null)
                        counter = online_frame_counter;
                    else
                        counter = (uint)(Anagrafica.Parameters.parameters.FCON ?? 1); //Valore di default da usare se non viene passato un valore letto dal dispositivo (online) o dal DB (offline)
                }
                LoggerManager.Debug("ID {0} - Local frame counter set to {1}", Anagrafica.IDTLT, counter.Value);

                SetupSecurityMaterial(Anagrafica.Profile, Ciphering, counter.Value, local_sysT, remote_sysT);

                SetupEndPoints(CLIENT_SAP_MANAGEMENT_PROFILE, BuildServerSAP(SERVER_SAP_LOGICALDEVICE, SERVER_SAP_PHYSICALDEVICE));               //Impostazione SAP

                //Valori base della Associazione
                if (PresetContext != null)
                {
                    ContextInfo = PresetContext;
                    LoggerManager.Debug("Id {0} - Max PDU size set to {1}", RemoteID, ContextInfo.NegotiatedMaxPduSize);
                }
                //ContextInfo.NegotiatedMaxPduSize = 1024;
                //ContextInfo.ConformanceBit_BlockTransferWithGet = true;

                //Da questo momento la comunicazione è cifrata, posso però effettuare delle forzature per il debug
                //NameReference.Ciphering = Ciphering;
                //NameReference.Ciphering = CipheringType.GloGeneral;
                //NameReference.Ciphering = CipheringType.None; //Per le prove
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception: {1}", ex, Anagrafica.IDTLT, ex.Message);
                return false;
            }
            return true;
        }

        //Spostato in DlmsBaseProtocol Per utilizzo anche con protocollo
        //che usano il TerranovaWrapper per la codifica dei pacchetti
        //public uint SetupSecurityMaterial(ProfileEntry Profile, CipheringType Ciphering, uint Counter, byte[] LocalSysT, byte[] RemoteSysT)
        //{
        //    byte[] encKey, autKey;
        //    encKey = StringByteHelper.StringToByteArray(Profile.KEY_MANAGEMENT);
        //    //Presunzione: se viene passato il RemoteSystemTitle sto usando una associazione prestabilita UNI/TS quindi Chiave di Cifratura e di Autentica sono uguali
        //    autKey = (RemoteSysT == null) ? StringByteHelper.StringToByteArray(Profile.KEY_GARANTE) : encKey;
        //    return SetupSecurityMaterial(encKey, autKey, Ciphering, Counter, LocalSysT, RemoteSysT);
        //}

        protected override uint SetupSecurityMaterial(byte[] encryptionKey, byte[] athenticationKey, CipheringType Ciphering, uint Counter, byte[] LocalSysT, byte[] RemoteSysT)
        {
            sm = BuildSecurityMaterial(encryptionKey, athenticationKey, Counter, LocalSysT, RemoteSysT);
            NameReference.Ciphering = Ciphering;
            if (Ciphering == CipheringType.GloGeneral || Ciphering == CipheringType.DedGeneral)
                NameReference.SystemTitle = StringByteHelper.ByteArrayToString(LocalSysT);  //Da inserire nelle PDU DLMS fully compliant
            return sm.localFrameCounter;
        }
        public static SecurityMaterial BuildSecurityMaterial(byte[] encryptionKey, byte[] athenticationKey, uint Counter, byte[] LocalSysT, byte[] RemoteSysT, SecurityControl SC)
        {
            SecurityMaterial sm = BuildSecurityMaterial(encryptionKey, athenticationKey, Counter, LocalSysT, RemoteSysT);
            sm.localSecurityControl = (byte)SC;
            sm.remoteSecurityControl = (byte)SC;
            return sm;
        }

        //Spostato in DlmsBaseProtocol Per utilizzo anche con protocollo
        //che usano il TerranovaWrapper per la codifica dei pacchetti
        //public static SecurityMaterial BuildSecurityMaterial(byte[] encryptionKey, byte[] athenticationKey, uint Counter, byte[] LocalSysT, byte[] RemoteSysT)
        //{
        //    try
        //    {
        //        SecurityMaterial tmpSecurity = new SecurityMaterial();
        //        //Counter
        //        tmpSecurity.localFrameCounter = Counter;
        //        //System titles
        //        tmpSecurity.localSystemTitle = LocalSysT ?? UNITS_MANAGEMENT_SYSTEM_TITLE;
        //        tmpSecurity.remoteSystemTitle = RemoteSysT;
        //        //Keys
        //        tmpSecurity.globalEncryptionKey = encryptionKey;
        //        tmpSecurity.authenticationKey = athenticationKey;
        //        tmpSecurity.createNewDedicatedKey();
        //        //Methods
        //        tmpSecurity.encrypt = SlimCryptoLibInterface.SimpleEncrypt;
        //        tmpSecurity.decrypt = SlimCryptoLibInterface.SimpleDecrypt;
        //        return tmpSecurity;
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error(ex);
        //        return null;
        //    }
        //}

        public static byte[] GetSysT(string LDN)
        {
            return UNITSHelper.GetSysT(LDN) ?? new byte[8] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
        }

        /// <summary>
        /// Calcola il Sistem Title in BigEndian (Serve solo per gli ITRON 169 vecchia versione)
        /// </summary>
        /// <param name="LDN"></param>
        /// <returns></returns>
        public static byte[] GetSysT_BigEndian(string LDN)
        {
            byte[] result = GetSysT(LDN);
            //Manufacturer id SWAP (2 byte)
            (result[0], result[1]) = (result[1], result[0]);
            //Serial SWAP (4 byte)
            (result[2], result[3], result[4], result[5]) = (result[5], result[4], result[3], result[2]);
            //Version remain (1 byte only)
            //Type remain (1 byte only)
            return result;
        }

        #endregion


        protected MeterCommunicationResult RequestPdr(string sHeaderLog, IdentifyData identifData)
        {
            MeterCommunicationResult commResult;
            string sLDN = RequestLDN(sHeaderLog, out commResult);
            if (commResult != MeterCommunicationResult.OK_OK)           //errore nelle comunicazioni
            {
                identifData.idtlt = string.Empty;
                return commResult;
            }
            sLDN = FormatLDN(sLDN);
            if (string.IsNullOrEmpty(sLDN))   //LDN non letto (per normativa non può essere nullo, quindi non è stato letto
            {
                identifData.idtlt = GetPDRbyRead(sHeaderLog, out commResult);
                return commResult;
            }
            identifData.idtlt = sLDN;
            return MeterCommunicationResult.OK_OK;
        }

        /// <summary>
        /// Permette di prendere solo una parte dell'LDN ricevuto (la matrice nel caso dei GME è solo una parte dell'LDN)
        /// </summary>
        /// <param name="ldn"></param>
        /// <returns></returns>
        protected virtual string FormatLDN(string ldn)
        {
            return ldn;
        }

        /// <summary>
        /// Estrae il LDN dalla push iniziale ricevuta. Deve tornare LDN per coparire nei log ed in RDB
        /// </summary>
        /// <param name="HeaderLog"></param>
        /// <param name="commResult"></param>
        /// <returns>Stringa che comparira nei log ma soprattutto nella RDB</returns>
        protected virtual string RequestLDN(string HeaderLog, out MeterCommunicationResult commResult)
        {
            string sResult = ReadStringFromAtt2Of(DlmsObjectId.COSEMLogicalDeviceName, HeaderLog, out commResult);
            if (!string.IsNullOrEmpty(sResult))
            {
                LoggerManager.Info($"Device {HeaderLog} has Logical Device Name {sResult}");
            }
            else
            {
                LoggerManager.Info($"Error retriving Logical Device Name from {HeaderLog}");
            }
            return sResult;
        }

        protected string RequestManufacturingNumber(string HeaderLog, out MeterCommunicationResult commResult)
        {
            string sResult = ReadStringFromAtt2Of(DlmsObjectId.ManufacturingNumber, HeaderLog, out commResult);
            if (!string.IsNullOrEmpty(sResult))
            {
                LoggerManager.Info("Device {0} has Manufacturing Number {1}", HeaderLog, sResult);
            }
            else
            {
                LoggerManager.Info("Error on retriving Device Manufacturing Number from device {0}", HeaderLog);
            }
            return sResult;
        }

        /* come da email di Simone Benvenuti di giovedì 27/04/2017 18:20:
         * "In effetti vedo che l’oggetto richiesto è il 7.0.0.2.13.255 che è il "converter type" e non l’LDN"
         */
        protected string RequestConverterType(string HeaderLog, out MeterCommunicationResult commResult)
        {
            string sResult = ReadStringFromAtt2Of(DlmsObjectId.ConverterType, HeaderLog, out commResult);
            if (!string.IsNullOrEmpty(sResult))
            {
                // Gabriele: fix introdotta per evitare parsing caratteri NULL (00h)
                // esempio: <VisibleString Value='4543533134333430313638313537390000000000' />
                sResult = sResult.Replace('\0', ' ').Trim();
                LoggerManager.Info("Device {0} has Converter Type {1}", HeaderLog, sResult);
            }
            else
            {
                LoggerManager.Info("Error on retriving Device Converter Type from device {0}", HeaderLog);
            }
            return sResult;
        }

        protected string GetPDRbyRead(string sHeaderLog, out MeterCommunicationResult commResult)
        {
            string pdr = ReadPdR(sHeaderLog, out commResult);
            if (commResult != MeterCommunicationResult.OK_OK)
                return null;
            return pdr;
        }

        private string ReadPdR(string sHeaderLog, out MeterCommunicationResult commResult)
        {
            //IPOTESI TERRANOVA il PDR deve SEMPRE rimanere definito come OCTETSTRING
            string pdr = ReadStringFromAtt2Of(DlmsObjectId.Pdr, sHeaderLog, out commResult);
            if (commResult != MeterCommunicationResult.OK_OK)
            {
                return string.Empty;
            }
            if (string.IsNullOrEmpty(pdr))
            {
                commResult = MeterCommunicationResult.KO_UnknownDevice;
                return string.Empty;
            }
            return pdr;
        }
        private string ReadStringFromAtt2Of(DlmsObjectId objId, string HeaderTxt, out MeterCommunicationResult commResult)
        {
            commResult = MeterCommunicationResult.OK_OK;
            DlmsFullObject dlmsFO = new DlmsFullObject(objId, DlmsObjectInfo_Default.GetInfo(objId));
            object oResult = RetrieveObjectValue(dlmsFO, DlmsAttributeId.Attr2, HeaderTxt, ref commResult);
            string sResult = null;
            if (oResult != null)
            {
                if (oResult.GetType() == typeof(string))
                {
                    sResult = (string)oResult;
                }
                else if (oResult.GetType() == typeof(byte[]))
                {
                    sResult = StringByteHelper.StripNonVisibleChar(Encoding.ASCII.GetString((byte[])oResult));
                }
                else if (oResult.GetType() == typeof(UInt64))
                {
                    sResult = ((UInt64)oResult).ToString();
                }
                else
                {
                    sResult = null;
                }
            }
            return sResult;
        }

        #region XML <-> Byte[]

        public static ICube.XmlPdu.SecurityMaterial MapSecurityMaterial(SecurityMaterial sm)
        {
            if (sm == null)
                return null;
            return new ICube.XmlPdu.SecurityMaterial()
            {
                localSystemTitle = sm.localSystemTitle,
                remoteSystemTitle = sm.remoteSystemTitle,

                localFrameCounter = sm.localFrameCounter,
                remoteFrameCounter = sm.remoteFrameCounter,

                globalEncryptionKey = sm.globalEncryptionKey,
                dedicatedEncryptionKey = sm.dedicatedEncryptionKey,
                authenticationKey = sm.authenticationKey,

                stoc = sm.stoc,
                localSecurityControl = sm.localSecurityControl,
                remoteSecurityControl = sm.remoteSecurityControl,

                decrypt = new ICube.XmlPdu.SecurityMaterial.DecryptFunction(sm.decrypt),
                encrypt = new ICube.XmlPdu.SecurityMaterial.EncryptFunction(sm.encrypt)
            };
        }
        public static void ReMapSecurityMaterial(SecurityMaterial sm, ICube.XmlPdu.SecurityMaterial smx)
        {
            if (smx != null)
            {
                sm.localSystemTitle = smx.localSystemTitle;
                sm.remoteSystemTitle = smx.remoteSystemTitle;

                sm.localFrameCounter = smx.localFrameCounter;
                sm.remoteFrameCounter = smx.remoteFrameCounter;

                sm.globalEncryptionKey = smx.globalEncryptionKey;
                sm.dedicatedEncryptionKey = smx.dedicatedEncryptionKey;
                sm.authenticationKey = smx.authenticationKey;

                sm.stoc = smx.stoc;
                sm.localSecurityControl = smx.localSecurityControl;
                sm.remoteSecurityControl = smx.remoteSecurityControl;

                sm.decrypt = new SecurityMaterial.DecryptFunction(sm.decrypt);
                sm.encrypt = new SecurityMaterial.EncryptFunction(sm.encrypt);
            }
        }

        public static byte[] XmlToPdu(string xmlRequest, SecurityMaterial sm)
        {
            //è il local security material
            StringBuilder sbRequest = new StringBuilder(xmlRequest);
            //TODO: Ricompilare XCude per WM
            //ICube.XmlPdu.SecurityMaterial smx = CreateFromSecurityMaterial(sm);

            ICube.XmlPdu.SecurityMaterial smx = MapSecurityMaterial(sm);
            using (MemoryStream pduStream = ICube.XmlPdu.XmlPduInterface.XmlToPdu(sbRequest, smx))
            {
                ReMapSecurityMaterial(sm, smx);
                byte[] pduRequest = pduStream.ToArray();
                return pduRequest;
            }
        }

        public static string PduToXml(byte[] response, SecurityMaterial sm)
        {
            using (MemoryStream msResponse = new MemoryStream(response))
            {
                //TODO: Ricompilare XCude per WM

                ICube.XmlPdu.SecurityMaterial smx = MapSecurityMaterial(sm);
                StringBuilder sbXml = ICube.XmlPdu.XmlPduInterface.PduToXml(msResponse, smx);
                ReMapSecurityMaterial(sm, smx);
                return sbXml.ToString();
            }
        }


        //        public static string PduToXml(byte[] response)
        //        {
        //            using (MemoryStream msResponse = new MemoryStream(response))
        //            {
        //                //TODO: Ricompilare XCude per WM
        //                StringBuilder sbXml = XmlPduInterface.PduToXml(msResponse);
        //                return sbXml.ToString();
        //            }
        //        }

        #endregion

        #region Metodi di supporto alle strategie

        public object[] RetrieveObjectListValues(IEnumerable<DlmsObjectDescriptor> Requests, string sLogId, ref MeterCommunicationResult cResult)
        {
            XmlDocument docResponse = RequestXmlResponse(Requests, sLogId, ref cResult);
            if (docResponse == null)
                return null;
            //return Dlms_DataManager.ExtractObjectValuesFromListResponse(docResponse, "//Data");
            return Dlms_DataManager.ExtractObjectValuesFromListResponse(docResponse);
        }

        public object RetrieveObjectValue(DlmsFullObject dlmsFO, DlmsAttributeId attrId, string sLogId, ref MeterCommunicationResult cResult)
        {
            XmlDocument docResponse = RequestXmlResponse(dlmsFO, attrId, sLogId, ref cResult);
            if (docResponse == null)
                return null;
            return Dlms_DataManager.ExtractObjectValueFromNormalResponse(docResponse);
        }

        //La classe protocollo si interfaccia con le classi Strategia tramite XML mentre si interfaccia con la classe BaseProtocol con Byte[]
        //Il metodo ReceiveXmlResponse (e di conseguenza anche il RequestXmlResponse) esegue una conversione sulle risposte a blocchi per 
        //facilitare gli utilizzatori. Qualora la risposta ad una richiesta venga effettuata a blocchi, il metodo stesso si occupa di rihiedere via via
        //il blocco successivo e alla fine di decodificarli in un unico elemento XML.
        //Alla fine il documento XML creato darà molto simile a quello che si avrebbe con la risposta unica, l'unica differenza
        //nell'elemento <GetResponseNormal> che in questo caso si chiama <GetResponsewithDataBlock>.
        //I dati utili saranno sempre disponibili nel nodo "//Result/Data"
        public XmlDocument RequestXmlResponse(string sXMLrequest, string sHeaderLog, ref MeterCommunicationResult res)
        {
            LoggerManager.Debug($"ID {sHeaderLog} - Sending XML: {LogHelper.StripXmlText(sXMLrequest)}");
            byte[] byteRequest = XmlToPdu(sXMLrequest, sm);

            res = CombinedSendReceive(byteRequest, sXMLrequest, out XmlDocument docResponse);

            if (res != MeterCommunicationResult.OK_OK)
                return null;

            //Caso della risposta con trasmissione a blocchi ....
            // ... la presenza di blocchi viene verificata
            //     ... se non ci sono blocchi il messaggio è pronto per essere riportato
            //     ... se sono presenti blocchi i dati vengono accantonati e vengono richiesti i blocchi rimanenti fino a ricomporre un unico messaggio all'arrivo dell'ultimo blocco
            if (!IsResponseWithDataBlock(docResponse))
                return docResponse;

            StringBuilder sbRawData = new StringBuilder();
            bool isLastBlock;
            int iBlockNumber;
            byte iInvokeIdAndPriority;
            string strRawData;
            int LastReceivedBlockNumber;
            //Lettura del primo blocco appena ricevuto
            bool bRawDataBlock = ExtractRawDataBlock(docResponse, out iInvokeIdAndPriority, out iBlockNumber, out isLastBlock, out strRawData);
            if (bRawDataBlock)
            {
                sbRawData.Append(strRawData);
                LastReceivedBlockNumber = iBlockNumber;
            }
            else
            {
                LoggerManager.Warn("ID {0} - Error receiving first block: {1}", sHeaderLog, strRawData);
                return null;
            }
            int iFirstBlockSize = strRawData.Length;
            XmlDocument xDocBlockResponse;
            byte[] nextDataBlockRequest = null;
            string xmlRequest;
            bool SkipFirstSend = false;
            while (!isLastBlock)
            {
                if (SkipFirstSend == false)
                {
                    xmlRequest = NameReference.BuildXmlRequestForNextDataBlock(SentInvokeId, (uint)iBlockNumber);
                    LoggerManager.Debug($"ID {sHeaderLog} - Requesting next (#{iBlockNumber + 1}) XML: {LogHelper.StripXmlText(xmlRequest)}");
                    nextDataBlockRequest = XmlToPdu(xmlRequest, sm);
                }
                res = CombinedSendReceive(nextDataBlockRequest, sXMLrequest, out xDocBlockResponse, SkipFirstSend);
                SkipFirstSend = false;  //Alla prossima attesa dovrebbe essere spedita una nuova richiesta ... se nessuno mette a true questo flag!

                // test results show that the device (due to a bug) does not set the LastBlock flag
                // and does not reply to the request following the last block
                // so, when no reply is received, it may mean that the trasmission is completed
                // with valid data, even though in an irregular way                
                // for these reasons, here we do not manage errors and restore executeResult to OK
                if (xDocBlockResponse == null)
                {
                    if (ItronLastBlockBug)
                        res = MeterCommunicationResult.OK_OK; //questa riga vale solo per ITRON?!??
                    LoggerManager.Warn($"ID {sHeaderLog} - Next data block response not received: {ErrorResult}");
                    break;  //Fa uscire comunque dal while
                }

                bRawDataBlock = ExtractRawDataBlock(xDocBlockResponse, out iInvokeIdAndPriority, out iBlockNumber, out isLastBlock, out strRawData);
                //il blocco è ricevuto correttamente se: 
                //1) è un blocco dati
                //2) non è abilitato il controllo sull'InvokeId oppure se è abilitato, sono coerenti gli InvokeId
                if (bRawDataBlock && (!InvokeIdCheck || ((SentInvokeId & 0x0F) == (iInvokeIdAndPriority & 0x0F))))
                {
                    if (LastReceivedBlockNumber < iBlockNumber)
                    {
                        sbRawData.Append(strRawData);
                        LastReceivedBlockNumber = iBlockNumber;
                        LoggerManager.Info("ID {0} - Received data block #{1}, {2} last block", sHeaderLog, iBlockNumber, isLastBlock ? "it is" : "not");
                    }
                    else
                    {
                        LoggerManager.Warn("ID {0} - Received duplicated data block #{1}", sHeaderLog, iBlockNumber);
                        SkipFirstSend = true;   //Torna in attesa senza chiedere il prossim blocco
                    }
                }
                else
                {
                    LoggerManager.Warn("ID {0} - Error receiving block", sHeaderLog);
                    return null;
                }
                //RISCHIO!!!!
                //Per ovviare al problema dell'Itron che non setta il LastBlock ricorro alla speranza che la dimensione dell'ultimo blocco sia minore di quella del primo
                if (strRawData.Length < iFirstBlockSize && ItronLastBlockBug)
                {
                    isLastBlock = true;
                    LoggerManager.Debug("ID {0} - Block transfer interrupted for alleged completeness", sHeaderLog);
                }
            }
            try
            {
                //Dal nodo Result tolgo i figli LastBlock, BlockNumber e Result, inserirò poi un nuovo nodo Data che conterrà la decodifica dei RawData ricevuti
                XmlNode node = docResponse.DocumentElement.SelectSingleNode(NameReference.ResultsNodeForDataBlocks); //"/GetResponse/GetResponsewithDataBlock/Result" ovvero "/ReadResponse/DataBlockResult"

                if (node == null)
                {
                    LoggerManager.Warn("ID {0} - Unable to parse the XML response", sHeaderLog);
                    return null;
                }
                node.RemoveAll();
                sbRawData.Insert(0, "FF");      //Inseriemento intestazione per permettere la decodifica PduToXml come 'Data'
                node.InnerXml = LogHelper.StripXmlText(PduToXml(StringByteHelper.StringToByteArray(sbRawData.ToString()), sm));
                LoggerManager.Debug("ID {0} - Received {1} blocks response", sHeaderLog, iBlockNumber);
            }
            catch (ICube.XmlPdu.Infra.XmlPduException ex)
            {
                LoggerManager.Error("ID {0} - Block transfer reconstruction failed: {1}", ex, sHeaderLog, ex.Message);
                docResponse = null;
            }
            return docResponse;
        }

        public XmlDocument RequestXmlResponse(DlmsFullObject dlmsFO, DlmsAttributeId attrId, string sHeaderLog, ref MeterCommunicationResult res)
        {
            SentInvokeId++;
            string sRequest = NameReference.BuildXmlGetRequest(SentInvokeId, dlmsFO, attrId);
            if (string.IsNullOrEmpty(sRequest))
            {
                LoggerManager.Warn("ID {0} - No data access to OBIS code '{1}'", _device.sHeaderLog, dlmsFO.oId);
                return null;
            }
            return RequestXmlResponseUNI(sRequest, sHeaderLog, ref res);
        }

        public XmlDocument RequestXmlResponse(IEnumerable<DlmsObjectDescriptor> Requests, string sHeaderLog, ref MeterCommunicationResult res)
        {
            SentInvokeId++;
            string sRequest = NameReference.BuildXmlGetRequestWithList(SentInvokeId, Requests);
            if (string.IsNullOrEmpty(sRequest))
            {
                LoggerManager.Warn("ID {0} - Unknown element in List", _device.sHeaderLog);
                return null;
            }
            return RequestXmlResponseUNI(sRequest, sHeaderLog, ref res);
        }

        //Metodo intermedio per la cattura della Notification prevista da UNI/TS nell'antireplay
        //Sebbene tipico di UNI/TS non danneggia il DLMS standard (lo ritarda appena un po')
        public XmlDocument RequestXmlResponseUNI(string sXMLrequest, string sHeaderLog, ref MeterCommunicationResult res)
        {
            try
            {
                XmlDocument xmlResponse = RequestXmlResponse(sXMLrequest, sHeaderLog, ref res);
                //Brutto meccanismo per intercettare le NAK per errore del frame counter e ripetere la richiesta con il counter giusto in maniera trasparente all'utente
                //Se la risposta è un NAK dell'UNI/TS estraggo la CF21 con il giusto contatore e ripeto la richiesta
                if (Dlms_UNITS_DataManager.IsNotificationResponse(xmlResponse))
                {
                    LoggerManager.Debug("Id {0} - Detected notification from device", RemoteID);
                    //Estrazione CF21 per contatore
                    UInt32 OnlineCounter, OfflineCounter;
                    if (Dlms_UNITS_DataManager.GetCounterFromNAK(xmlResponse, out OnlineCounter, out OfflineCounter))
                    {
                        sm.localFrameCounter = OnlineCounter + 1;
                        offline_frame_counter = OfflineCounter + 1;
                        LoggerManager.Info("Id {0} - Updated online frame counter to {1}", RemoteID, OnlineCounter);
                        xmlResponse = RequestXmlResponse(sXMLrequest, sHeaderLog, ref res);     //In questo caso ripete la richiesta
                    }
                }

                return xmlResponse; //Inserire qui una verifica per la DataNotification del NAK del meccanismo Anti-replay
            }
            catch (SlimCryptoLib2.CryptographicDecodeException ex)
            {
                res = MeterCommunicationResult.NOK_SecurityError;
                LoggerManager.Warn($"ID {RemoteID} - Cryptographic exception: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                if (res == MeterCommunicationResult.OK_OK)   // Aggiunta per intercettare exception della send o pacchetti non interpretati correttamente
                    res = (ex.Message.Contains(": illegal tag")) ? MeterCommunicationResult.NOK_MalformedPacket : MeterCommunicationResult.NOK_HostNotResponding;
                LoggerManager.Warn($"ID {RemoteID} - Exception: " + ex.Message);
                throw;
            }
        }


        protected static bool IsResponseWithDataBlock(XmlDocument xmlDocument)
        {
            XmlNode nodeBlockNumber = xmlDocument.DocumentElement.SelectSingleNode("//BlockNumber");
            return nodeBlockNumber != null;
        }
        protected static bool ExtractRawDataBlock(XmlDocument xmlDocument, out byte invokeIdAndPriority, out int blockNumber, out bool isLastBlock, out string sData)
        {
            XmlNode nodeDocument;
            nodeDocument = xmlDocument.DocumentElement.SelectSingleNode("//LastBlock/@Value");
            //int lastBlockValue = XmlConvert.ToInt32(nodeDocument.Value);
            int lastBlockValue = int.Parse(nodeDocument.Value, NumberStyles.HexNumber);
            isLastBlock = (lastBlockValue != 0);

            nodeDocument = xmlDocument.DocumentElement.SelectSingleNode("//InvokeIdAndPriority/@Value");
            //invokeIdAndPriority = XmlConvert.ToInt32(nodeDocument.Value);
            invokeIdAndPriority = byte.Parse(nodeDocument.Value, NumberStyles.HexNumber);

            nodeDocument = xmlDocument.DocumentElement.SelectSingleNode("//BlockNumber/@Value");
            //blockNumber = XmlConvert.ToInt32(nodeDocument.Value);
            blockNumber = int.Parse(nodeDocument.Value, NumberStyles.HexNumber);

            nodeDocument = xmlDocument.DocumentElement.SelectSingleNode("//RawData/@Value");
            if (nodeDocument == null)
            {
                nodeDocument = xmlDocument.DocumentElement.SelectSingleNode("//DataAccessResult/@Value");
                sData = nodeDocument.Value;
                return false;
            }
            sData = nodeDocument.Value;
            return true;
        }

        public string ExtractWriteResult(XmlDocument xmlDocument)
        {
            if (xmlDocument.InnerXml == DlmsObjectInfo.XML_SPECIAL_ANSWER)
                return "Success";

            return NameReference.GetWriteResult(xmlDocument);
        }

        public string ExtractXmlValue(XmlDocument xDoc, string root, string path)
        {
            if (!string.IsNullOrEmpty(root))
            {
                if (xDoc.DocumentElement.Name != root)
                {
                    LoggerManager.Warn("ID {0} - Unexpected root element: {1}", _device.sHeaderLog, xDoc.DocumentElement.Name);
                    return null;
                }
            }
            XmlNode resultNode = xDoc.DocumentElement.SelectSingleNode(path + "/@Value");
            if (resultNode == null)
                return null;
            return resultNode.Value;
        }

        protected MeterCommunicationResult CombinedSendReceive(byte[] byteRequest, string sXMLrequest, out XmlDocument docResponse)
        {
            return CombinedSendReceive(byteRequest, sXMLrequest, out docResponse, false);
        }
        private MeterCommunicationResult CombinedSendReceive(byte[] byteRequest, string sXMLrequest, out XmlDocument docResponse, bool SkipFirstSend)
        {
            //Se l'ultima send è statao un retry e l'InvokeId non è gestito non posso andare avanti perché non saprei gestire adeguatamente la risposta
            if (ReTry != 0 && !InvokeIdCheck)
            {
                LoggerManager.Error("ID {0} - A previous timeout and the missing invoke Id from the device force to stop the procedure", RemoteID);
                docResponse = null;
                return MeterCommunicationResult.NOK_HostNotResponding;
            }

            byte[] response;
            MeterCommunicationResult res = SendReceive(byteRequest, out response, SkipFirstSend);
            docResponse = null;
            if (res != MeterCommunicationResult.OK_OK)
                return res;

            //Workaround per Metersit. Nei Metersit la risposta ActionResponseNormal è troppo breve, manca un byte in fondo con 00.
            //Lo aggiungo in fondo alla response se questa è una ActionResponseNormal (primo byte == C7)
            if (response[0] == 0xC7)
            {
                //e' una actionResponseNormal
                byte[] newResponse = new byte[response.Length + 1];
                Array.Copy(response, newResponse, response.Length);
                newResponse[newResponse.Length - 1] = 0x00;
                response = newResponse;
            }

            string xmlResponse = PduToXml(response, sm);
            xmlResponse = LogHelper.StripXmlText(xmlResponse);
            if (xmlResponse != DlmsObjectInfo.XML_SPECIAL_ANSWER)
                LoggerManager.Debug($"ID {RemoteID} - Received response XML: {xmlResponse}");

            docResponse = new XmlDocument();
            docResponse.PreserveWhitespace = false;
            docResponse.LoadXml(xmlResponse);

            //Se la risposta è una ExceptionResponse non controllo l'InvokeId 
            if (Dlms_UNITS_DataManager.IsExceptionResponse(docResponse))
            {
                Dlms_UNITS_DataManager.GetCounterFromExceptionResponse(docResponse, out uint? OnlineCounter, out string Message);
                LoggerManager.Warn(Message);

                //Per i meter per i quali siamo sicuri che il frame counter della ExceptionResponse è corretto possiamo provare a utilizzarlo,
                //Per gli altri no Riccardo
                if (OnlineCounter != null && UpdateFCFromExceptionResponse)
                {
                    LoggerManager.Info($"ID {RemoteID} - Update frame counter online from {sm.localFrameCounter} to {OnlineCounter}");
                    sm.localFrameCounter = (uint)OnlineCounter;
                    byte[] byteRequestForRetry = XmlToPdu(sXMLrequest, sm);
                    return CombinedSendReceive(byteRequestForRetry, sXMLrequest, out docResponse, false);
                }

                //Siccome è una ExceptionResponse inutile andare avanti.
                //Se è un Texnopark (ma forse anche altri tipi di meter) è probabile che sia stata usata una chiave sbagliata
                return MeterCommunicationResult.KO_SecurityError;
            }

            if (!InvokeIdCheck)
                return res;

            //Verifica che la risposta appena ottenuta sia effettivamente la risposta alla richiesta appena effettuata
            //L'invokeId DEVE corrispondere altrimenti è una intrusione da scartare
            int ReceivedInvokeId = Dlms_UNITSpxx_DataManager.ExtractInvokeId(docResponse);
            if (ReceivedInvokeId < 0)
            {
                //C'è un errore di qualche tipo
                LoggerManager.Warn($"ID {RemoteID} - Error extracting InvokeID and Priority");
                return MeterCommunicationResult.NOK_MalformedPacket;
            }
            if (ReceivedInvokeId == (SentInvokeId & 0x0F))
                return res;

            if (Dlms_UNITS_DataManager.IsNotificationResponse(docResponse))
            {
                if (IsUNITSPP)
                {
                    //Per gli UNITSPP non controlliamo l'invoke ID perchè il FIORENTINI_RSE_NBIOT genera una CF21 con IvokeID sempre a zero
                    LoggerManager.Warn($"ID {RemoteID} - Check InvokeID skipped for Notification from UNITSPP meter");
                    return res;
                }
                if (anagrafica?.COST == Costruttore.AEM_GSM_UNITS)
                {
                    LoggerManager.Warn($"ID {RemoteID} - Check InvokeID skipped for Notification from AEM meter");
                    return res;
                }
            }
            //Ripetizione dell'attesa
            LoggerManager.Warn($"ID {RemoteID} - Discarded message with wrong InvokeId ({ReceivedInvokeId} instead of {SentInvokeId & 0x0F})");
            return CombinedSendReceive(byteRequest, sXMLrequest, out docResponse, true);

            //if (IsUNITSPP && Dlms_UNITS_DataManager.IsNotificationResponse(docResponse))
            //    {
            //        //Per gli UNITSPP non controlliamo l'invoke ID perchè il FIORENTINI_RSE_NBIOT genera una CF21 con IvokeID sempre a zero
            //        LoggerManager.Warn($"ID {RemoteID} - Check InvokeID skipped for Notification from UNITSPP meter");
            //    }
            //    else if (anagrafica?.COST == Costruttore.AEM_GSM_UNITS && Dlms_UNITS_DataManager.IsNotificationResponse(docResponse))
            //    {
            //        LoggerManager.Warn($"ID {RemoteID} - Check InvokeID skipped for Notification from AEM meter");
            //    }
            //    else
            //    {
            //        //Ripetizione dell'attesa
            //        LoggerManager.Warn($"ID {RemoteID} - Discarded message with wrong InvokeId ({ReceivedInvokeId} instead of {SentInvokeId & 0x0F})");
            //        res = CombinedSendReceive(byteRequest, sXMLrequest, out docResponse, true);
            //    }
            //return res;
        }

        /// <summary>
        /// Metodo base per lo scambio di PDU verso il device
        /// </summary>
        /// <param name="pduRequest">Sequenza di byte da spedire</param>
        /// <param name="pduResponse">Sequenza di byte ricevuti</param>
        /// <returns>Esito della comunicazione</returns>
        protected MeterCommunicationResult SendReceive(byte[] pduRequest, out byte[] pduResponse)
        {
            return SendReceive(pduRequest, out pduResponse, false);
        }

        /// <summary>
        /// Metodo base per lo scambio di PDU verso il device
        /// </summary>
        /// <param name="pduRequest">Sequenza di byte da spedire</param>
        /// <param name="pduResponse">Sequenza di byte ricevuti</param>
        /// <param name="OnlyRetries">Parametro per indicare se effettuare anche la prima trasmissione regolare (utile in caso di retry per fallimenti di InvokeId)</param>
        /// <returns>Esito della comunicazione</returns>
        protected override MeterCommunicationResult SendReceive(byte[] pduRequest, out byte[] pduResponse, bool SkipFirstSend)
        {
            MeterCommunicationResult cr = base.SendReceive(pduRequest, out pduResponse, SkipFirstSend);
            if (cr == MeterCommunicationResult.OK_OK && sm != null) //Nota: nelle prime fasi dell'asociazione il FrameCounter non viene incrementato perchè ancora temporaneo
            {
                sm.localFrameCounter++;
#if DEBUG
                LoggerManager.Debug("ID {0} - Updated localFrameCounter to {1}", RemoteID, sm.localFrameCounter);
#endif
            }
            return cr;
        }

        #endregion
    }

    public class DlmsBroadcast
    {
        SecurityMaterial sm;
        //public DlmsEssentials(string Id, string EncryptedKey, byte[] SysT, uint fc)
        //{
        //    byte[] forget = SlimCryptoLibInterface.SimpleEncrypt(StringByteHelper.StringToByteArray(EncryptedKey), Constants.password, null, Encoding.UTF8.GetBytes(Id.PadRight(16, '0')));
        //    sm = DlmsProtocol.BuildSecurityMaterial(forget, forget, fc, SysT, null);
        //}
        //public DlmsEssentials(string Key, byte[] SysT, uint FCnt)
        //{            
        //    byte[] forget = StringByteHelper.StringToByteArray(Key);
        //    sm = DlmsProtocol.BuildSecurityMaterial(forget, forget, FCnt, SysT, null);
        //}

        //public DlmsBroadcast(string Key, SecurityControl SC)    //Senza parametri setta il BROADCAST
        //{
        //    byte[] forget = StringByteHelper.StringToByteArray(Key);
        //    sm = DlmsProtocol.BuildSecurityMaterial(forget, forget, 0, DlmsProtocol.UNITS_BROADCAST_SYSTEM_TITLE, null, SC);
        //}
        public DlmsBroadcast(string Key, SecurityControl SC, byte[] broadcast_system_title)
        {
            byte[] forget = StringByteHelper.StringToByteArray(Key);
            sm = DlmsProtocol.BuildSecurityMaterial(forget, forget, 0, broadcast_system_title, null, SC);
        }
        public byte[] Encode(string src)    //Solo trasmissioni
        {
            sm.localFrameCounter++;
            return DlmsProtocol.XmlToPdu(src, sm);
        }
    }
}
