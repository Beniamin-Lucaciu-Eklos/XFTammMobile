using PersistentStore;
using PersistentStore.FileStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Protocols
{
    public class DlmsSocketProtocolTnv : DlmsProtocolTnv
    {
        public DlmsSocketProtocolTnv(IBaseDevice device)
            : base(device, new TCP_Connector(), new DlmsLogicalNameReferenceTnv())
        {
        }
    }

    public class DlmsSocketLNLegacyProtocolTnv : DlmsLegacyProtocolTnv   //Itron, Metersit, Terranova
    {
        public DlmsSocketLNLegacyProtocolTnv(IBaseDevice device)
            : base(device, new TCP_Connector()) { }
    }

    public class DlmsHdlcSNProtocolTnv : DlmsProtocolTnv    //LandisGyrProtocol deriva da questo
    {
        public DlmsHdlcSNProtocolTnv(IBaseDevice device)
            : base(device, new HDLC_Connector(), new DlmsShortNameReferenceTnv())
        {
        }

    }


    public class DlmsProtocolTnv : DlmsBaseProtocolTnv
    {
        private WrapperRequest LastWrapperReq = null;


        public DlmsContextInfo ContextInfo { get; protected set; }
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


        protected DlmsNameReferenceTnv NameReference;

        protected AuthenticatedComm AuthComm = AuthenticatedComm.NotInitialized;

        //Serve per bloccare l'incremento del local Frame Counter durante le richieste a blocchi.
        //Il Wrapper non gradisce perchè fa il parse della concatenazione dei pacchetti ricevuti
        //e si calcola il LFC da utilizzare nell'ack al pacchetto I-esimo partendo dall'LFC che 
        //aveva usato nella prima richiesta aggiungendo il numero di pacchetti parsati
        protected bool IncrementLocalFrameCounter = true;

        ////Il flag seguente cambia il metodo di verifica di ricezione dell'ultimo blocco in una trsmissione a blocchi.
        ////Normalmente l'arrivo dell'ultimo blocco è segnalato all'interno della stessa PDU ma Itron non lo fa e si andrebbe
        ////incontro ad un TimeOut in attesa. Con il flag settato il controllo viene effettuato sulla dimensione dei blocchi
        ////nella speranza (praticamente sempre fondata) che siano tutte uguali tranne che per l'ultimo blocco. Il flag nasconde
        ////anche il TimeOut nello sfortunato caso che i blocchi siano tutti della stessa dimensione permettendo così (forse) di
        ////recuperare ugualmente la comunicazione.
        //public bool ItronLastBlockBug;

        //Con l'utilizzo del Wrapper il flag ItronLastBlockBug non è più utilizzabile perchè non è il SAC ad estrarre il blocco
        //ma è il Wrapper. Per informare il Wrapper del fatto che non deve fare affidamento sull'indicazione di ultimo blocco
        //non si usa il flag come avveniva nel SAC ma si usa una nuance: la nuance DlmsNuanceTsmMap.OmitLastBlockBitCheck
        //Per questo motivo nella strategia dell'Itron, solo per i CORUS si modifica la nuance prestabilita per la comunicazione
        //aggiungendo il flag DlmsNuanceTsmMap.OmitLastBlockBitCheck

        /// <summary>
        /// Contiene la push completa ricevuta dal device (compreso il TCP wrapper)
        /// </summary>
        public byte[] Datagram { get; set; }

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

        protected bool PublicAssociationRequiredForIdentification;

        public DlmsProtocolTnv(IBaseDevice device, WrapperConnector wc, DlmsNameReferenceTnv nr)
            : base(device, wc)
        {
            InvokeIdCheck = false;
            ContextInfo = new DlmsContextInfo() { NegotiatedMaxPduSize = 100, ConformanceBit_BlockTransferWithGet = false };   //Set temporaneo per consentire l'invio dei messaggi di associazione. Poi andrà aggiornato con il valore negoziato
            //NegotiatedMaxPduSize = 100;     //Set temporaneo della MaxPduSize per consentire l'invio dei messaggi di associazione. Una volta stabilita l'associazione verrà utilizzato il valore negoziato
            protoc = Protocolli.DLMS_TNV;
            cmod = (wc.TipoDelWrapper == WrapperType.TCP) ? StrategyMode.GPRS_Inbound : StrategyMode.GSM_Outbound; //TODO (Simone) Forse non sarà sempre vera ma per ora va bene Che differenza c'è con il CommunicationMode che finisce nella strategyResult (passato nella Execute)?
            //bAnonymousAssociationActive = bPrivateAssociationActive = false;
            ProposedMaxPduSize = DEFAULT_PROPOSED_MAX_PDU_SIZE; //Andrebbe messa a 0 per lasciare la scelta al dispositivo ma alcuni dispositivi (Metersit) non lo gradiscono
            NameReference = nr;
            PublicAssociationRequiredForIdentification = true;
            if (device != null) //devo effettuare questo test perché può capitare che il protocollo venga creato in assenza di reale device per verificarne il possibile utilizzo
            {
                _device.sHeaderLog = _device.RemoteAddress;
            }
        }

        /// <summary>
        /// Cambia il tipo di selettore temporale
        /// </summary>
        /// <param name="st">Tipo del selettore da impostare</param>
        public void ChangeTimeSelectorBuilder(TimeRangeSelectorType st)
        {
            if (!NameReference.ChangeTimeSelectorBuilder(st))
                LoggerManager.Error("ID {0} - Unknown Time Selector Builder '{1}' for '{2}'", _device.sHeaderLog, st, LogHelper.GetStringAfterLastChar(NameReference.ToString(), '.'));
        }

        /// <summary>
        /// Cambia il tipo di selettore basato sull'indice
        /// </summary>
        /// <param name="st">Tipo del selettore da impostare</param>
        public void ChangeIndexSelectorBuilder(IndexSelectorType st)
        {
            if (NameReference.ChangeIndexSelectorBuilder(st))
                LoggerManager.Debug("ID {0} - Index Selector Builder changed to '{1}' for '{2}'", _device.sHeaderLog, st, LogHelper.GetStringAfterLastChar(NameReference.ToString(), '.'));
            else
                LoggerManager.Error("ID {0} - Unknown Index Selector Builder '{1}' for '{2}'", _device.sHeaderLog, st, LogHelper.GetStringAfterLastChar(NameReference.ToString(), '.'));
        }

        #region Creazione dei DlmsDecoder e dei DecoderParameters

        #region Creazione dei DlmsDecoder

        public void CreatePreEstablishedDlmsDecoder(StrategyRegistryEnhanced anagrafica)
        {
            DlmsDecoderParameters parameters = CreateDlmsPreEstablishedDecoderParameters(anagrafica);
            NameReference.DlmsDecoder = DlmsDecoderCreator.CreateDecoder(parameters);
        }

        public void CreateNoSecurityDlmsDecoder()
        {
            DlmsDecoderParameters parameters = CreateDlmsNoSecDecoderParameters();
            NameReference.DlmsDecoder = DlmsDecoderCreator.CreateDecoder(parameters);
        }

        public TerranovaDlmsDecoder GetNewNoCypherDlmsDecoder()
        {
            DlmsDecoderParameters parameters = CreateDlmsNoSecDecoderParameters();
            parameters.decoderType = DecoderType.CompleteHls;
            return DlmsDecoderCreator.CreateDecoder(parameters);
        }

        public void CreateLLSDlmsDecoder(StrategyRegistryEnhanced anagrafica)
        {
            DlmsDecoderParameters parameters = CreateDlmsLLSDecoderParameters(anagrafica);
            NameReference.DlmsDecoder = DlmsDecoderCreator.CreateDecoder(parameters);
        }

        public void CreateHlsDlmsDecoder(StrategyRegistryEnhanced anagrafica)
        {
            DlmsDecoderParameters parameters = CreateDlmsHlsDecoderParameters(anagrafica);
            NameReference.DlmsDecoder = DlmsDecoderCreator.CreateDecoder(parameters);
        }

        public void ClearSecurityInfo()
        {
            sm = null;
            NameReference.DlmsDecoder = null;
        }

        #endregion Creazione dei DlmsDecoder

        #region Creazione dei DecoderParameters

        //Questo è il metodo base, ogni protocollo crea i parametri per creare il decoder di cui ha bisogno

        protected DlmsDecoderParameters CreateDlmsPreEstablishedDecoderParameters(StrategyRegistryEnhanced anagrafica)
        {
            return CreateDlmsPreEstablishedDecoderParameters(anagrafica, this.sm);
        }

        public virtual DlmsDecoderParameters CreateDlmsPreEstablishedDecoderParameters(StrategyRegistryEnhanced anagrafica, SecurityMaterial sm)
        {
            DlmsDecoderParameters parameters = new DlmsDecoderParameters();

            //ushort clientProfile = 41;
            parameters.decoderType = DecoderType.Standard;
            parameters.securityLevel = SecurityLevel.HighLevelSecurity;

            parameters.dlmsChannelParameters = new DlmsChannelParameters();
            parameters.dlmsChannelParameters.nuance = Tsm.Dlms.DlmsNuance.None;
            //parameters.dlmsChannelParameters.timeoutMS = 10000;
            //parameters.dlmsChannelParameters.txMaxPDUSize = 1024;
            parameters.dlmsChannelParameters.securityMaterial = sm;
            //parameters.dlmsChannelParameters.preEstablished = true;
            //parameters.dlmsChannelParameters.clientId = clientProfile;
            //parameters.inputPolicy = Tsm.Dlms.Security.DlmsSecuritySuiteFeatures.Encryption;
            //parameters.outputPolicy = Tsm.Dlms.Security.DlmsSecuritySuiteFeatures.Encryption;

            parameters.sendLocalSystemTitle = CheckIfSendLocalSystemTitle(anagrafica);

            return parameters;
        }

        /// <summary>
        /// Crea un DlmsDecoder senza cifratura nè autenticazione
        /// </summary>
        public virtual DlmsDecoderParameters CreateDlmsNoSecDecoderParameters()
        {
            DlmsDecoderParameters parameters = new DlmsDecoderParameters();

            //ushort clientProfile = 41;
            parameters.decoderType = DecoderType.NoSecurity;

            //Popolo i ChannelParameters
            parameters.dlmsChannelParameters = new DlmsChannelParameters();
            parameters.dlmsChannelParameters.securityMaterial = null;
            parameters.dlmsChannelParameters.nuance = Tsm.Dlms.DlmsNuance.DoNotSendRelease;

            //Popolo gli OptionParameters
            parameters.dlmsOptionParameters = new DlmsOptionParameters();
            //parameters.dlmsOptionParameters.Conformance = Tsm.Dlms.DlmsConformance.TsmSupported;

            //scelta ApplicationContext e Conformance in base alla NameReference
            if (NameReference is DlmsShortNameReferenceTnv) //SN
            {
                parameters.dlmsOptionParameters.Conformance = Tsm.Dlms.DlmsConformance.Read | Tsm.Dlms.DlmsConformance.Write |
                                                          Tsm.Dlms.DlmsConformance.ParameterizedAccess;
                parameters.dlmsOptionParameters.ACSEApplicationContextId = Tsm.Dlms.ApplicationContext.Sn_No_Ciphering;
            }
            else //LN
            {
                parameters.dlmsOptionParameters.Conformance = Tsm.Dlms.DlmsConformance.Exec | Tsm.Dlms.DlmsConformance.Select |
                                                          Tsm.Dlms.DlmsConformance.Set | Tsm.Dlms.DlmsConformance.Get |
                                                          Tsm.Dlms.DlmsConformance.MultipleReferences | Tsm.Dlms.DlmsConformance.BlockTransferOnGet;
                parameters.dlmsOptionParameters.ACSEApplicationContextId = Tsm.Dlms.ApplicationContext.Ln_No_Ciphering;
            }

            //parameters.dlmsOptionParameters.MaxPDUSize = 1024;
            parameters.dlmsOptionParameters.MaxPDUSize = 0xFFFF;
            parameters.dlmsOptionParameters.SessionKey = null;
            parameters.dlmsOptionParameters.UserId = null;

            parameters.dlmsOptionParameters.AuthenticationMechanismId = Tsm.Dlms.AuthenticationMechanism.LowestLevelSecurity;
            parameters.dlmsOptionParameters.AuthenticationValue = null;
            parameters.dlmsOptionParameters.APTitle = UNITS_MANAGEMENT_SYSTEM_TITLE;

            parameters.securityLevel = SecurityLevel.NoSecurity;


            //parameters.inputPolicy = Tsm.Dlms.Security.DlmsSecuritySuiteFeatures.Authentication; //???
            //parameters.outputPolicy = Tsm.Dlms.Security.DlmsSecuritySuiteFeatures.Authentication; //???

            return parameters;
        }

        public virtual DlmsDecoderParameters CreateDlmsLLSDecoderParameters(StrategyRegistryEnhanced anagrafica)
        {
            //Ipotizzo controlli a monte
            string password = anagrafica.Profile.PSW0;


            DlmsDecoderParameters parameters = new DlmsDecoderParameters();

            //ushort clientProfile = 41;
            parameters.decoderType = DecoderType.LLSNoCiphering;

            //Popolo i channel Parameters
            parameters.dlmsChannelParameters = new DlmsChannelParameters();
            parameters.dlmsChannelParameters.securityMaterial = null;
            parameters.dlmsChannelParameters.nuance = Tsm.Dlms.DlmsNuance.None;

            parameters.dlmsOptionParameters = new DlmsOptionParameters();
            //parameters.dlmsOptionParameters.Conformance = Tsm.Dlms.DlmsConformance.TsmSupported;

            //scelta ApplicationContext e Conformance in base alla NameReference
            if (NameReference is DlmsShortNameReferenceTnv) //SN
            {
                parameters.dlmsOptionParameters.Conformance = Tsm.Dlms.DlmsConformance.Read | Tsm.Dlms.DlmsConformance.Write |
                                                          Tsm.Dlms.DlmsConformance.ParameterizedAccess;
                parameters.dlmsOptionParameters.ACSEApplicationContextId = Tsm.Dlms.ApplicationContext.Sn_No_Ciphering;
            }
            else //LN
            {
                parameters.dlmsOptionParameters.Conformance = Tsm.Dlms.DlmsConformance.Exec | Tsm.Dlms.DlmsConformance.Select |
                                                          Tsm.Dlms.DlmsConformance.Set | Tsm.Dlms.DlmsConformance.Get |
                                                          Tsm.Dlms.DlmsConformance.MultipleReferences | Tsm.Dlms.DlmsConformance.BlockTransferOnGet;
                parameters.dlmsOptionParameters.ACSEApplicationContextId = Tsm.Dlms.ApplicationContext.Ln_No_Ciphering;
            }

            //parameters.dlmsOptionParameters.MaxPDUSize = 1024;
            parameters.dlmsOptionParameters.MaxPDUSize = 0xFFFF;
            parameters.dlmsOptionParameters.SessionKey = null;
            parameters.dlmsOptionParameters.UserId = null;

            parameters.dlmsOptionParameters.AuthenticationMechanismId = Tsm.Dlms.AuthenticationMechanism.LowLevelSecurity;
            parameters.dlmsOptionParameters.AuthenticationValue = StringByteHelper.StringToByteArray(password);
            parameters.dlmsOptionParameters.APTitle = UNITS_MANAGEMENT_SYSTEM_TITLE;

            parameters.securityLevel = SecurityLevel.LowLevelSecurity;


            //parameters.inputPolicy = Tsm.Dlms.Security.DlmsSecuritySuiteFeatures.Authentication; //???
            //parameters.outputPolicy = Tsm.Dlms.Security.DlmsSecuritySuiteFeatures.Authentication; //???

            parameters.sendLocalSystemTitle = CheckIfSendLocalSystemTitle(anagrafica);

            return parameters;
        }

        public virtual DlmsDecoderParameters CreateDlmsHlsDecoderParameters(StrategyRegistryEnhanced anagrafica)
        {
            DlmsDecoderParameters parameters = new DlmsDecoderParameters();

            //ushort clientProfile = 41;
            parameters.decoderType = DecoderType.HighLevelSecurity;
            parameters.securityLevel = SecurityLevel.HighLevelSecuritySessionKey;

            parameters.dlmsChannelParameters = new DlmsChannelParameters();
            parameters.dlmsChannelParameters.securityMaterial = sm;
            //parameters.dlmsChannelParameters.preEstablished = true;
            //parameters.dlmsChannelParameters.clientId = clientProfile;
            //parameters.inputPolicy = Tsm.Dlms.Security.DlmsSecuritySuiteFeatures.Encryption;
            //parameters.outputPolicy = Tsm.Dlms.Security.DlmsSecuritySuiteFeatures.Encryption;

            //Max PDU Size
            parameters.dlmsOptionParameters = new DlmsOptionParameters();
            parameters.dlmsOptionParameters.MaxPDUSize = ProposedMaxPduSize;

            //NOTA: queste informazioni sono già contenute nel campo dlmsChannelParameters.securityMaterial (authentication value è il CtoS)
            //Authentication value
            parameters.dlmsOptionParameters.AuthenticationValue = new byte[sm.ctos.Length];
            Array.Copy(sm.ctos, parameters.dlmsOptionParameters.AuthenticationValue, sm.ctos.Length);

            //Dedicated encryption key
            parameters.dlmsOptionParameters.SessionKey = new byte[sm.dedicatedEncryptionKey.Length];
            Array.Copy(sm.dedicatedEncryptionKey, parameters.dlmsOptionParameters.SessionKey, sm.dedicatedEncryptionKey.Length);

            parameters.sendLocalSystemTitle = CheckIfSendLocalSystemTitle(anagrafica);

            return parameters;
        }

        /// <summary>
        /// Sulla base dei dati presenti in anagrafica decido se nel colloqui col meter 
        /// debba essere inviato il LocalSystemTitle
        /// </summary>
        /// <returns></returns>
        public static bool CheckIfSendLocalSystemTitle(StrategyRegistryEnhanced anagrafica)
        {
            if (anagrafica == null)
                return false;

            switch (anagrafica.COST)
            {
                case Costruttore.PANASONIC_DLMS_NBIOT:
                case Costruttore.FIORENTINI_HM_ICON_NBIOT:
                    return true;
            }
            return false;
        }

        #endregion Creazione dei i DecoderParameters

        /// <summary>
        /// Aggiunge un flag di Nuance al decoder
        /// </summary>
        public bool AddDecoderNuance(DlmsNuanceTsmMap decoderNuance)
        {
            if (NameReference.DlmsDecoder == null)
                return false;

            return NameReference.DlmsDecoder.AddDecoderNuance(decoderNuance);
        }

        /// <summary>
        /// Ritorna il valore del LocalFrameCounter
        /// </summary>
        public int? GetLocalFrameCounter()
        {
            if (NameReference.DlmsDecoder != null)
                return (int)NameReference.GetLocalFrameCounter();
            else
                return null;
        }

        /// <summary>
        /// Prova l'estrazione del FrameCounter aggiornato dalla DlmsreceivedData. Se lo estrae, lo aggiorna
        /// </summary>
        /// <param name="recvData"></param>
        /// <returns>True se il FrameCounter è stato aggiornato</returns>
        public bool UpdateFrameCounterFromNack(DlmsReceivedData recvData)
        {
            uint? NewFC = DlmsUniTsDataManagerTnv.GetCounterFromExceptionResponse(recvData);
            if (NewFC.HasValue)
            {
                NameReference.UpdateLocalFrameCounter(NewFC.Value);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Ritorna l'InvokeID utilizzato per l'ultima send
        /// </summary>
        public int GetSentInvokeID()
        {
            if (NameReference.DlmsDecoder != null)
                return (int)NameReference.GetSentInvokeID();
            else
                return -1;
        }

        #endregion Creazione dei DlmsDecoder e dei DecoderParameters


        #region Gestione delle Associazioni ===================================================================================

        #region Richiesta ed estrazione risultati

        private MeterCommunicationResult RequestAssociation(ushort client_sap, uint server_sap)
        {
            SetupEndPoints(client_sap, server_sap);

            if (!wrapper.bConnected && !wrapper.Connect())
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - HDLC connection error: {wrapper.sErrorResult}");
                return MeterCommunicationResult.NOK_MalformedPacket;
            }

            byte[] associationRequest = NameReference.GetBytesForAssociationRequest();

            //byte[] associationResponse;
            MeterCommunicationResult requestResult = SendReceive(associationRequest, out byte[] associationResponse);
            if (requestResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Association failed for Communication error: {requestResult}");
                return requestResult;
            }

            DlmsReceivedData dlmsReceivedData = DecodeReceivedPacket(associationResponse);
            if (dlmsReceivedData == null)
            {
                //Assumiamo che se il decoder è cifrato, allora è un errore di chiave
                if (NameReference.IsCypheredDecoder())
                    requestResult = MeterCommunicationResult.KO_SecurityError;
                else
                    requestResult = MeterCommunicationResult.KO_InternalError;
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Association failed for Decoding error: {requestResult}");
                return requestResult;
            }

            //Estrazione esito associazione
            DlmsResult associationResult = ExtractAssociationResult(_device.sHeaderLog, dlmsReceivedData);
            if ((associationResult == DlmsResult.AuthRequired) && sm != null && sm.stoc != null && sm.remoteSystemTitle != null)
            {
                //Se ho estratto correttamente il token StoC e il RemoteSystemTitle
                LoggerManager.Info($"ID: {_device.sHeaderLog} HLS: System Title {StringByteHelper.ByteArrayToString(sm.remoteSystemTitle)} StoC: {StringByteHelper.ByteArrayToString(sm.stoc)}");
                if (CompleteHlsAssociation() < 0)
                {
                    LoggerManager.Error($"ID: {_device.sHeaderLog} - High Level Association Failed");
                    return MeterCommunicationResult.KO_SecurityError;
                }

                //HLS Ass completata con successo
                //Da ora si cambia chiave e RemoteSystemTitle con i valori della sessione in corso
                NameReference.DlmsDecoder.SwitchToDedicatedSessionParameters(sm.remoteSystemTitle);
                LoggerManager.Debug($"ID: {_device.sHeaderLog} - HLS Association correctly completed");
            }

            if (associationResult != DlmsResult.Success && associationResult != DlmsResult.AuthRequired)
            {
                string mode = (associationResult == DlmsResult.HardwareFault) ? "permanent" : "transient";
                LoggerManager.Warn($"ID {_device.sHeaderLog}: Association: rejected-{mode}");
                switch (associationResult)
                {
                    case DlmsResult.HardwareFault:          //Rejected-permanent Questo va bene per la seconda associazione, ma se viene rifiutata la prima??????
                    case DlmsResult.TemporaryFailure:       //Rejected-transient
                        return MeterCommunicationResult.KO_RejectedRequest;
                    case DlmsResult.NoAnswer:               //Timeout nella richiesta di autenticazione (HLS)
                        return MeterCommunicationResult.KO_HostNotResponding;
                    case DlmsResult.AuthenticationFailure:  //Autentication falure indica chiave o password sbagliata
                        return MeterCommunicationResult.KO_SecurityError;
                    case DlmsResult.TnvLibraryErrcode:      //Risposta mal formattata
                    default:
                        return MeterCommunicationResult.NOK_MalformedPacket;
                }
            }

            return MeterCommunicationResult.OK_OK;
        }

        /// <summary>
        /// Estrazione valore della risposta ad una richiesta di associazione
        /// </summary>
        /// <param name="dlmsReceivedData">DlmsReceivedData con la risposta ricevuta</param>
        /// <remarks>Questo metodo potrebbe (dovrebbe) avere parti comuni col DataManager</remarks>
        public DlmsResult ExtractAssociationResult(string id, DlmsReceivedData dlmsReceivedData)
        {
            if (dlmsReceivedData == null)
            {
                return DlmsResult.NoAnswer;
            }

            if (dlmsReceivedData.dlmsServiceType != DlmsServiceType.ConnectResponse)
            {
                LoggerManager.Warn($"ID {id}: Unextpected packet type: '{dlmsReceivedData.dlmsServiceType}'");
                return DlmsResult.TypeUnmatched;
            }

            if ((dlmsReceivedData.DlmsResult == DlmsResult.Success) || (dlmsReceivedData.DlmsResult == DlmsResult.AuthRequired))
            {
                //Estraggo la MaxPduSize
                if (dlmsReceivedData.tryGetMaxPduSize(out int maxPduSize))
                    ContextInfo.NegotiatedMaxPduSize = maxPduSize;

                //Verifico se sono consentite block response
                if (dlmsReceivedData.isBlockTransferWithGetAllowed(out bool btwg))
                    ContextInfo.ConformanceBit_BlockTransferWithGet = btwg; //TODO (Simone) Verifica necessità di questa 'complicazione'

                //Se è una AssociationResult che indica che è necessaria l'autenticazione
                //Qui si acquisiscono le informazioni sul token StoC che manda il device e sul RemoteSystemTitle, contenuti nel campo dlmsAssociationOptions del DlmsReceivedData della response. 
                if (dlmsReceivedData.DlmsResult == DlmsResult.AuthRequired)
                {
                    sm.stoc = dlmsReceivedData.dlmsAssociationOptions.AuthenticationValue;
                    sm.remoteSystemTitle = dlmsReceivedData.dlmsAssociationOptions.APTitle;
                }

                string yesNo = btwg ? string.Empty : "not ";
                FirstAssociationDone = true;
                LoggerManager.Debug($"ID {id} - Association result: '{dlmsReceivedData.DlmsResult}' with MaxPduSize of {ContextInfo.NegotiatedMaxPduSize} bytes and block responses {yesNo}allowed");
            }
            else
            {
                LoggerManager.Warn($"ID {id} - Association failed: '{dlmsReceivedData.DlmsResult}'");
            }

            return dlmsReceivedData.DlmsResult;
        }

        #endregion Richiesta ed estrazione risultati

        #region ========= N O   S E C U R I T Y ===========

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
        public MeterCommunicationResult AssociationWithSecurityLevelNone(ushort clientProfile, ushort LogicalDeviceAddress, ushort PhysicalDeviceAddress)
        {
            MeterCommunicationResult commRes;
            LoggerManager.Debug($"Device at {_device.sHeaderLog} - Requesting for association with NO security");

            CreateNoSecurityDlmsDecoder();
            commRes = RequestAssociation(clientProfile, BuildServerSAP(LogicalDeviceAddress, PhysicalDeviceAddress));

            return commRes;
        }

        #endregion ========= N O   S E C U R I T Y ===========

        #region ========= L O W   L E V E L    S E C U R I T Y ===========

        /// <summary>
        /// Il metodo viene richiesto dai PDR che hanno bisogno di una associazione con PASSWORD. Per default viene utilizzato il profilo amministrativo (1) sul dispositivo logico 1 e fisico 0
        /// </summary>
        /// <param name="Anagrafica">Dispositivo da associare (e di cui ricercare la password)</param>
        /// <returns>Esito della comunicazione e quindi della associazione</returns>
        public MeterCommunicationResult AssociationWithSecurityLevelLow(StrategyRegistryEnhanced Anagrafica)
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
        public virtual MeterCommunicationResult AssociationWithSecurityLevelLow(StrategyRegistryEnhanced Anagrafica, ushort clientProfile, ushort LogicalDeviceAddress, ushort PhysicalDeviceAddress, bool encryption_required)
        {
            try
            {
                MeterCommunicationResult commRes;
                string password = Anagrafica.Profile.PSW0;

                if (password == null)
                    return MeterCommunicationResult.KO_SecurityMissing;
                LoggerManager.Debug($"ID {Anagrafica.IDTLT} - Requesting association with LOW security");

                CreateLLSDlmsDecoder(Anagrafica);
                commRes = RequestAssociation(clientProfile, BuildServerSAP(LogicalDeviceAddress, PhysicalDeviceAddress));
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

        #endregion ========= L O W   L E V E L    S E C U R I T Y ===========

        #region========= H I G H   L E V E L    S E C U R I T Y ===========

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
        public MeterCommunicationResult AssociationWithSecurityLevelHigh(StrategyRegistryEnhanced Anagrafica, ushort clientProfile, ushort LogicalDeviceAddress, ushort PhysicalDeviceAddress)
        {
            MeterCommunicationResult commRes;

            if (Anagrafica.Profile.KEY_MANAGEMENT == null)
                return MeterCommunicationResult.KO_SecurityMissing;

            SetupSecurityMaterial(Anagrafica.Profile, 0, null, null);
            LoggerManager.Debug($"ID {Anagrafica.IDTLT} - Requesting for association with HIGH security");

            CreateHlsDlmsDecoder(Anagrafica);
            commRes = RequestAssociation(clientProfile, BuildServerSAP(LogicalDeviceAddress, PhysicalDeviceAddress));

            return commRes;
        }

        /// <summary>
        /// Invia il tag StoC al meter, chiede al meter di calcolarlo sul CtoS e verifica che i due Tag coincidano
        /// </summary>
        /// <returns>0 se non ci sono errori. Un valore negativo altrimenti.</returns>
        protected int CompleteHlsAssociation()
        {
            //Passo 3: elaboro il StoC e mando al misuratore l'authentication tag ottenuto
            switch (SendStoCAuthTag(out byte[] normActionResponse))
            {
                case MeterCommunicationResult.NOK_MalformedPacket:
                    return -1;
                case MeterCommunicationResult.NOK_HostNotResponding:
                    return -2;
            }


            //Passo 4: nella risposta al method invocation del passo 3 c'è il challenge CtoS elaborato, ossia l'authentication tag calcolato che il misuratore
            //ha calcolato sul CtoS. Devo estrarre la risposta e verificare la autenticazione attraverso il metodo rsm.decrypt passandogli un array nullo.
            if (!ExtractCtoSAuthTag(normActionResponse, out byte[] receivedCtoSTag, out byte[] receivedCtoSTagFrameCounter))
            {
                return -1;
            }


            //Passo 5 devo verificare la autenticazione.
            //Devo verificare la autenticazione del cToSAuthTag, ossia devo verificare che l'authentication tag calcolato da me sul 
            //challenge ClientToServer sia uguale a quello che lui mi ha rimandato indietro
            //La Authentication Tag è calcolata usando il GMAC su SC || AK || StoC (Green book pag 134)
            List<byte> additionalAuthenticatedData = new List<byte>(1 + sm.authenticationKey.Length + sm.ctos.Length);
            additionalAuthenticatedData.Add((byte)SecurityControl.SC_A);
            additionalAuthenticatedData.AddRange(sm.authenticationKey);
            additionalAuthenticatedData.AddRange(sm.ctos);
            //Per calcolarlo devo usare lo stesso framecounter che ha usato il meter. Per questo uso il receivedCtoSTagFrameCounter
            sm.remoteFrameCounter = SecurityMaterial.ByteArrayToUint(receivedCtoSTagFrameCounter, 0, 4);

            //Verifico il GMAC, il che significa che devo usare il systemTitle di chi ha creato il tag, ossia quello remoto
            byte[] computedCtoSTag = sm.verifyGMAC(additionalAuthenticatedData.ToArray(), receivedCtoSTagFrameCounter, KeyType.Global);
            LoggerManager.Info($"ID {_device.sHeaderLog} - Computed CtoSTag: {StringByteHelper.ByteArrayToString(computedCtoSTag)} Received CtoSTag: {StringByteHelper.ByteArrayToString(receivedCtoSTag)}");

            //Devo verificare che il tag calcolato da me e quello che mi è stato inviato dal misuratore siano uguali
            if (!computedCtoSTag.SequenceEqual(receivedCtoSTag))
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Client to Server challenge failed. Communication break!");
                return -3;
            }

            //Terminazione corretta
            return 0;
        }

        /// <summary>
        /// Calcola AuthTag da Server a Client. Esegue una ActionRequest e ottiene una risposta che mette in out sottoforma di byte[].
        /// </summary>
        /// <param name="normActionResponse"></param>
        /// <returns>Un MeterCommunicationResult che indica l'esito dell'operazione.</returns>
        protected MeterCommunicationResult SendStoCAuthTag(out byte[] normActionResponse)
        {
            //NB: Dall'esempio inviato da Elster si ha la conferma che il Frame counter usato per il calcolo del
            //tag di autenticazione deve essere lo stesso del pacchetto con cui tale tag verrà inviato al misuratore.
            //Per adesso il SAC per comodità non incrementa mai il frame counter, ma se si dovesse decidere di incrementarlo
            //dobbiamo fare attenzione a calcolare il tag col frame counter del pacchetto che verrà usato per mandare il tag

            //Devo trasformare RespondingAuthenticationValue in un array di bytes autenticarlo e rimandare indietro il tag di autenticazione

            //La Authentication Tag è calcolata usando il GMAC su SC || AK || StoC (Green book pag 134)
            List<byte> additionalAuthenticatedData = new List<byte>(1 + sm.authenticationKey.Length + sm.stoc.Length);
            additionalAuthenticatedData.Add((byte)SecurityControl.SC_A);
            additionalAuthenticatedData.AddRange(sm.authenticationKey);
            additionalAuthenticatedData.AddRange(sm.stoc);


            //Viene incrementato il Local FrameCounter del SecurityMaterial del protocollo, perchè il prossimo pacchetto (e solo il prossimo) viene chiesto ad un altro decoder (senza cifratura).
            //Inoltre, la funzione calculateGMAC utilizza il Local FrameCounter per il calcolo dell'AuthenticationTag e il Local Frame Counter deve essere lo stesso con cui poi verrà inviato il pacchetto.
            sm.localFrameCounter = NameReference.GetLocalFrameCounter() + 1;
            LoggerManager.Debug($"ID {_device.sHeaderLog} - Calculating Authentication Tag using Local Frame Counter: {sm.localFrameCounter}");

            //Calcolo dell'Authentication Tag
            byte[] authenticationTag = sm.GMAC(additionalAuthenticatedData.ToArray(), KeyType.Global);
            LoggerManager.Debug($"ID {_device.sHeaderLog} - Authentication Tag: {StringByteHelper.ByteArrayToString(authenticationTag)}");

            //Devo inviare F(StoC) ossia SC || FC || T (Green book pag 134)
            List<byte> sc_fc_tagStoC = new List<byte>(1 + 4 + authenticationTag.Length);
            sc_fc_tagStoC.Add((byte)SecurityControl.SC_A);
            sc_fc_tagStoC.AddRange(sm.localFrameCounterByteArray);
            sc_fc_tagStoC.AddRange(authenticationTag);

            LoggerManager.Debug($"ID {_device.sHeaderLog} - SC||FC||T(StoC) = {StringByteHelper.ByteArrayToString(sc_fc_tagStoC)}");

            //Devo inviare il processedStoC
            DlmsFullObject currentAssoc = new DlmsFullObject(DlmsObjectId.CurrentAssociation, DlmsObjectInfo_Default.GetInfo(DlmsObjectId.CurrentAssociation));
            string processedStoCStr = StringByteHelper.ByteArrayToString(sc_fc_tagStoC);
            List<DlmsDataParameter> methodParameters = new List<DlmsDataParameter>
            {
                new DlmsDataParameter(DlmsDataType.OctetString, processedStoCStr)
            };

            //Creazione di un decoder temporaneo senza cifratura dal quale ottenere i byte per la ActionRequest (che deve essere mandata in chiaro)
            TerranovaDlmsDecoder TmpDecoder = GetNewNoCypherDlmsDecoder();

            byte[] normActionRequestPdu = NameReference.GetBytesForCompleteHlsAssoc(TmpDecoder, currentAssoc, DlmsMethodId.Method1, methodParameters);


            //Invio la PDU contenente la ActionRequest
            LoggerManager.Debug($"ID {_device.sHeaderLog}: Sending ActionRequest with Parameter: {processedStoCStr}");
            MeterCommunicationResult result = SendReceive(normActionRequestPdu, out normActionResponse);
            if (result != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog}: association: communication error {result}");
            }

            return result;
        }

        /// <summary>
        /// Estrae l'authentication tag dalla ActionResponse
        /// </summary>
        /// <param name="normActionResponse">PDU della ActionResponse</param>
        /// <param name="cToSAuthTag">CtoS Autenticato</param>
        /// <param name="cToSAuthTagFrameCounter">Frame counter usato per autenticare il CtoS</param>
        /// <returns>True se l'estrazione è riuscita</returns>
        protected bool ExtractCtoSAuthTag(byte[] normActionResponse, out byte[] cToSAuthTag, out byte[] cToSAuthTagFrameCounter)
        {
            //Nella risposta ho  SC || FC || TAG
            cToSAuthTag = null;
            cToSAuthTagFrameCounter = null;

            if (normActionResponse == null || normActionResponse.Length == 0)
            {
                return false;
            }

            DlmsReceivedData dlmsReceivedData = DecodeReceivedPacket(normActionResponse);
            if (dlmsReceivedData == null)
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} - Error in decoding ActionResponse packet: {StringByteHelper.ByteArrayToString(normActionResponse)}");
                return false;
            }

            //Verifica accettatazione dell'auth tag del StoC
            if (dlmsReceivedData.DlmsResult == DlmsResult.Success)
            {
                //Vado a vedere anche il parametro opzionale
                byte[] Result = (byte[])dlmsReceivedData.dlmsValueAndType.value;

                //Il risultato è del tipo SC (1 byte) || FC (4 byte) || A_TAG(12 byte)

                cToSAuthTag = new byte[12];
                Array.Copy(Result, 5, cToSAuthTag, 0, cToSAuthTag.Length);
                cToSAuthTagFrameCounter = new byte[4];
                Array.Copy(Result, 1, cToSAuthTagFrameCounter, 0, cToSAuthTagFrameCounter.Length);

                LoggerManager.Info($"ID {_device.sHeaderLog} - Received: SC: {Result[0]:X2} || CtoSFrameCnt: {StringByteHelper.ByteArrayToString(cToSAuthTagFrameCounter)} || CtoSTag: {StringByteHelper.ByteArrayToString(cToSAuthTag)}");

                return true;
            }
            return false;
        }

        /// <summary>
        /// Inizializzata a false
        /// </summary>
        public bool FirstAssociationDone { get; set; } = false;

        /// <summary>
        /// Ritorna true se il decoder è diverso da null
        /// </summary>
        public bool DecoderIsSet { get { return NameReference.DlmsDecoder != null; } }

        #endregion ========= H I G H   L E V E L    S E C U R I T Y ===========

        #endregion Gestione delle Associazioni


        #region Pre-set Associations ==========================================================================================

        /// <summary>
        /// Da usare con la UNI-TS 11291-11-2 che definisce le associazioni pre-stabilite (anche se a rigore la PUBLIC prestabilita non è prevista)
        /// </summary>
        /// <param name="sID">Stringa per log</param>
        /// <param name="client_sap">ID del client</param>
        /// <remarks>Utile per riprendere una precedente associazione non ancora chiusa</remarks>
        public virtual bool PresetPublicAssociation(string sID, bool CreateNewDecoder = true)
        {
            LoggerManager.Debug($"ID {sID} - Setting up pre-established public association");
            if (sm != null)
            {
                online_frame_counter = sm.localFrameCounter;
                sm = null;
            }
            SetupEndPoints(CLIENT_SAP_PUBLIC_PROFILE, BuildServerSAP(SERVER_SAP_LOGICALDEVICE, SERVER_SAP_PHYSICALDEVICE));  //Impostazione SAP
            //Valori base della Associazione
            ContextInfo.NegotiatedMaxPduSize = 1024;
            ContextInfo.ConformanceBit_BlockTransferWithGet = true;

            //È necessario creare un nuovo decoder nel caso si debba fare una richiesta in pubblica dopo che
            //è stata già avviata la management (caso di richiesta frame counter) altrimenti verrebbe fatta cifrata.
            //Terminate le richieste in pubblica assicurarsi di creare un nuovo decoder cifrato.
            if (CreateNewDecoder)
                CreateNoSecurityDlmsDecoder();

            return true;
        }

        public bool PresetManagementAssociation(StrategyRegistryEnhanced Anagrafica, uint? counter, byte[] remoteSysT, byte[] localSysT, DlmsContextInfo PresetContext)
        {
            LoggerManager.Debug($"ID {Anagrafica.IDTLT} - Setting up preset association using System Title {StringByteHelper.ByteArrayToString(remoteSysT)} and ManagementProfile #{CLIENT_SAP_MANAGEMENT_PROFILE}");
            try
            {
                if (!counter.HasValue)
                {
                    if (online_frame_counter != null)
                        counter = online_frame_counter;
                    else
                        counter = (uint)(Anagrafica.Parameters.parameters.FCON ?? 1); //Valore di default da usare se non viene passato un valore letto dal dispositivo (online) o dal DB (offline)
                }
                LoggerManager.Debug($"ID {Anagrafica.IDTLT} - Local frame counter set to {counter.Value}");

                SetupSecurityMaterial(Anagrafica.Profile, counter.Value, localSysT, remoteSysT);

                //Popolo la anagrafica del protocollo che sarà necessaria poi per la creazione del decoder
                CreatePreEstablishedDlmsDecoder(Anagrafica);

                SetupEndPoints(CLIENT_SAP_MANAGEMENT_PROFILE, BuildServerSAP(SERVER_SAP_LOGICALDEVICE, SERVER_SAP_PHYSICALDEVICE));               //Impostazione SAP

                //Valori base della Associazione
                if (PresetContext != null)
                {
                    ContextInfo = PresetContext;
                    LoggerManager.Debug($"ID {RemoteID} - Max PDU size set to {ContextInfo.NegotiatedMaxPduSize}");
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {Anagrafica.IDTLT} - Exception: {ex.Message}", ex);
                return false;
            }
            return true;
        }

        #endregion Pre-set Associations =======================================================================================


        #region Release =======================================================================================================

        /// <summary>
        /// ATTENZIONE!!!! la reason non viene usata
        /// </summary>
        /// <param name="rrr"></param>
        /// <returns>Esito della comunicazione</returns>
        public MeterCommunicationResult RequestRelease(ReleaseRequestReason? rrr = null)
        {
            byte[] packetRequest = NameReference.GetBytesForReleaseRequest(rrr);

            (DlmsReceivedData dlmsReceivedData, MeterCommunicationResult Res) = RequestTnvResponse(packetRequest, IDTLT);

            if (Res != MeterCommunicationResult.OK_OK)
                return Res;

            if (dlmsReceivedData?.DlmsResult == DlmsResult.Success)
                return MeterCommunicationResult.OK_OK;

            LoggerManager.Info($"ID {IDTLT} - Error in releasing request (with reason '{rrr}')");
            return MeterCommunicationResult.NOK_InternalError;
        }

        public MeterCommunicationResult ItronBuggedRequestReleaseWithoutDisconnection()
        {
            LoggerManager.Info($"ID {RemoteID} - Releasing association profile {wrapper.connectionParams.ClientSAP} with bugged Itron version");
            return RequestReleaseNoAnswer();
        }

        /// <summary>
        /// Manda la richiesta di rilascio dell'associazione ma non controlla il pacchetto di ritorno.
        /// </summary>
        /// <returns>Sempre OK_OK</returns>
        public MeterCommunicationResult RequestReleaseNoAnswer()
        {
            byte[] packetRequest = NameReference.GetBytesForReleaseRequest();

            SendMessageAndGetReceivedPacket(packetRequest);
            return MeterCommunicationResult.OK_OK;
        }

        //ATTENZIONE!!!! la reason non viene usata
        /// <summary>
        /// Manda la richiesta di rilascio dell'associazione ma non controlla il pacchetto di ritorno.
        /// </summary>
        /// <returns>Sempre OK_OK</returns>
        public MeterCommunicationResult RequestReleaseNoAnswer(ReleaseRequestReason rrr)
        {
            byte[] packetRequest = NameReference.GetBytesForReleaseRequest(rrr);

            byte[] receivedPacket = SendMessageAndGetReceivedPacket(packetRequest);
            return MeterCommunicationResult.OK_OK;
        }

        #endregion Release


        #region Identificazione ===============================================================================================

        public class DlmsContextInfo
        {
            public int NegotiatedMaxPduSize;
            public bool ConformanceBit_BlockTransferWithGet;
        }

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

                if (NameReference is DlmsShortNameReferenceTnv)             //Se usano lo Short Name protocol
                {
                    commRes = UpdateTableForSNReference(identifData);    //Viene caricata la CAT
                }
            }
            return commRes;
        }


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
                    LoggerManager.Warn($"ID at {_device.RemoteAddress}: Anonymous association failed: {commRes}");
                    return commRes;
                }
            }
            else
                LoggerManager.Info($"ID at {_device.RemoteAddress}: Anonymous association skipped");
            ReTry = 0;  // Inserito per evitare che un retry avvenuto durante l'AssociationWithSecurityLevelNone impedisca di andare avanti
                        // Serve per il problema dei Meteritalia che rispondono oltre i 20 secondi di timeout
            if (RequestPdr(_device.RemoteAddress, identifData) != MeterCommunicationResult.OK_OK)
            {
                //Simone: qui si arriva solo in caso di problemi di connessione perchè altrimenti ritorna OK con PDR = Unknown
                LoggerManager.Warn($"ID at {_device.RemoteAddress} Anonymous connection: failed to retrieve ID");
                return MeterCommunicationResult.KO_UnknownDevice;
            }
            return commRes;
        }


        #region Richieste PDR LDN ed altro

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
                LoggerManager.Info($"Device {HeaderLog} has Manufacturing Number {sResult}");
            }
            else
            {
                LoggerManager.Info($"Error on retriving Device Manufacturing Number from device {HeaderLog}");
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
                LoggerManager.Info($"Device {HeaderLog} has Converter Type {sResult}");
            }
            else
            {
                LoggerManager.Info($"Error on retriving Device Converter Type from device {HeaderLog}");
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



        #endregion Richieste PDR LDN ed altro

        #endregion Identificazione ===============================================================================================


        #region Encoding ===============================================================================================

        public byte[] GetBytesForActionRequest(DlmsFullObject dlmsFO, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            LastWrapperReq = new WrapperRequest("GetBytesForActionRequest", new object[] { dlmsFO, methodId, methodParameters });
            return NameReference.GetBytesForActionRequest(dlmsFO, methodId, methodParameters);
        }

        public byte[] GetBytesForTimedSelectiveAccess(DlmsFullObject dlmsSelectorFo, DlmsAttributeId attr2, DateTime selectionStart, DateTime selectionEnd)
        {
            LastWrapperReq = new WrapperRequest("GetBytesForTimedSelectiveAccess", new object[] { dlmsSelectorFo, attr2, selectionStart, selectionEnd });
            return NameReference.GetBytesForTimedSelectiveAccessRequest(dlmsSelectorFo, attr2, selectionStart, selectionEnd);
        }

        public byte[] GetBytesForSetRequest(DlmsFullObject dlmsFO, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            LastWrapperReq = new WrapperRequest("GetBytesForSetRequest", new object[] { dlmsFO, attributeId, setParameters });
            return NameReference.GetBytesForSetRequest(dlmsFO, attributeId, setParameters);
        }

        public byte[] GetBytesForRangeSelectiveAccessGetRequest(DlmsFullObject dlmsProfileFo, DlmsAttributeId attr2, DlmsFullObject dlmsSelectorFo, DlmsAttributeId selectorAttribId, DlmsDataParameter start, DlmsDataParameter end)
        {
            LastWrapperReq = new WrapperRequest("GetBytesForRangeSelectiveAccessGetRequest", new object[] { dlmsProfileFo, attr2, dlmsSelectorFo, selectorAttribId, start, end });
            return NameReference.GetBytesForRangeSelectiveAccessRequest(dlmsProfileFo, attr2, dlmsSelectorFo, selectorAttribId, start, end);
        }

        public byte[] GetBytesForGetRequest(DlmsFullObject dlmsSelectorFo, DlmsAttributeId attr)
        {
            LastWrapperReq = new WrapperRequest("GetBytesForGetRequest", new object[] { dlmsSelectorFo, attr });
            return NameReference.GetBytesForGetRequest(dlmsSelectorFo, attr);
        }

        public byte[] GetBytesForGetRequestWithList(List<DlmsObjectDescriptor> requests)
        {
            LastWrapperReq = new WrapperRequest("GetBytesForGetRequestWithList", new object[] { requests });
            return NameReference.GetBytesForGetRequestWithList(requests);
        }

        public byte[] GetBytesForIndexedSelectiveAccessGetRequest(DlmsFullObject dlmsProfileFo, DlmsAttributeId attr2, DlmsDataParameter start, DlmsDataParameter end)
        {
            LastWrapperReq = new WrapperRequest("GetBytesForIndexedSelectiveAccessGetRequest", new object[] { dlmsProfileFo, attr2, start, end });
            return NameReference.GetBytesForIndexedSelectiveAccessRequest(dlmsProfileFo, attr2, start, end);
        }

        private byte[] RepeatLastEncodingRequest()
        {
            //Quando si ripete la stessa richiesta con FC diverso, verrà incrementato di nuovo l'InvokeID. 
            //Questo è indifferente e non causa problemi.
            LoggerManager.Debug($"ID {_device.sHeaderLog} - Last encoding request was: {LastWrapperReq}");
            MethodInfo EncodingMethod = this.GetType().GetMethod(LastWrapperReq.MethodName, BindingFlags.Instance | BindingFlags.Public);
            byte[] Bytes = (byte[])EncodingMethod.Invoke(this, LastWrapperReq.MethodParams);
            return Bytes;
        }

        #endregion Encoding ===============================================================================================


        #region Decoding ===============================================================================================

        public DlmsReceivedData DecodeReceivedPacket(byte[] receivedPacket)
        {
            DlmsReceivedData dlmsReceivedData = NameReference.DlmsDecoder.DecodeReceivedPacket(receivedPacket, RemoteID);
            if (dlmsReceivedData != null)
                LoggerManager.Debug($"ID {RemoteID} - Decoding DlmsReceivedData in: {dlmsReceivedData}");
            return dlmsReceivedData;
        }

        #endregion Decoding =====================================================================


        #region CAT ===========================================================================================================

        private MeterCommunicationResult UpdateTableForSNReference(IdentifyData identifData)
        {
            //Recupero indirizzi base
            //Per evitare lunghi periodi di connessione per il recupero della tabella una copia è stata salvata nel file
            //CAT_vfw.xml che è inserito come Risorsa Embedded nell'eseguibile.
            //A seguito della identificazione si potrà estrarre da anagrafica la versione FW utilizzata e quindi la tabella corrispondente

            //Simone: il file contenente la tabella è identificato dalla versione firmware: qualora due costruttori diversi realizzassero due dispositivi diversi ma
            //con lo stesso identificativo firmware saremo nei guai. Occorre pensare di aggiungere qualche altro campo per creare chiavi univoche.

            StrategyRegistryEnhanced Anagrafica = null;
            try
            {
                IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();
                pdrInfoSource.GetRegistryByIDTLT(identifData, out Anagrafica);
            }
            catch (Exception ex)
            {
                LoggerManager.Warn("Exception: " + ex.Message, ex);
            }
            if (Anagrafica == null)
            {
                UpdateUnknownMeters(identifData.idtlt, RemoteAddress);
                return MeterCommunicationResult.KO_UnknownDevice;
            }
            MeterCommunicationResult RequestResult = MeterCommunicationResult.OK_OK;

            DlmsValueAndType MeterCat = LoadCatFromFile(identifData.idtlt, Anagrafica.VF);

            //Se non è stato letto da file, lo richiedo al dispositivo remoto
            if (MeterCat == null)
            {
                MeterCat = LoadCatFromMeter(identifData.idtlt, Anagrafica.VF);
            }

            //Qui la tabella è stata caricata in uno dei due modi: da file oppure da remoto
            if (MeterCat != null)
            {
                ((DlmsShortNameReferenceTnv)NameReference).LoadTranslateDictionary(MeterCat);
                LoggerManager.Debug($"ID {identifData.idtlt} - Loaded {((DlmsShortNameReferenceTnv)NameReference).CountEntries()} table entries");
            }
            else
            {
                LoggerManager.Error($"ID {identifData.idtlt} - Error retreiving CAT from remote.  ShortName address table update failed");
                RequestResult = MeterCommunicationResult.KO_NoAnswer;
            }
            return RequestResult;
        }

        /// <summary>
        /// Esegue la richiesta al meter. Se ottiene risposta prova a salvare su file la tabella ottenuta.
        /// </summary>
        /// <param name="vF"></param>
        /// <returns></returns>
        private DlmsValueAndType LoadCatFromMeter(string idtlt, string vF)
        {
            LoggerManager.Debug($"ID {idtlt} - Unknown device ... reading CAT from remote");
            DlmsValueAndType MeterCat = AskCAT(idtlt);

            //TODO Simone ... studiare meglio
            //Il prelievo da dispositivo della CAT si potrebbe essere reso necesario perchè in anagrafica non era presente la versione del FW
            //Una volta caricata la CAT è opportuno procedere con la lettura della versione FW per verificare se salvare o meno la CAT stessa
            //La lettura però è molto legata alla strategia quindi sarebbe meglio rimandarla e fare eseguire il tutto alla strategia

            if (MeterCat != null)
            {
                if (StoreCAT(idtlt, vF, MeterCat))
                    LoggerManager.Info($"ID {idtlt} - CAT for FW {vF} correctly received and stored on file");
                else
                    LoggerManager.Warn($"ID {idtlt} - Error writing external resource file (CAT) for FW {vF}");
                //In ogni caso ritorno ciò che ho ricavato dal meter
                return MeterCat;
            }
            return null;
        }

        /// <summary>
        /// Cerca il file relativo alla CAT da caricare e ottiene un DLmsValueAndType partendo dall'XML del file. Elimina il file se viene generata una eccezione.
        /// </summary>
        /// <param name="idtlt"></param>
        /// <param name="vF"></param>
        /// <returns>Null se non riesce a parsare l'XML.</returns>
        private DlmsValueAndType LoadCatFromFile(string idtlt, string vF)
        {
            Stream CatStream = FileOperations.CAT_InputStream(idtlt, vF);
            if (CatStream != null)
            {
                try
                {
                    //Deserializzazione
                    XmlDocument xDoc = new XmlDocument();
                    xDoc.Load(CatStream);
                    XmlNode DataNode = xDoc.SelectSingleNode("//Data");
                    string DataString = DataNode.InnerXml;
                    CatStream.Close();

                    return DlmsValueAndTypeXmlSerializer.XmlStringToDlmsValueAndType(DataString);
                }
                catch (Exception e)
                {
                    // eccezione sollevata anche nel caso in cui il file sia vuoto "Root element missing" o ci siano errori di conversione in DlmsValueAndType
                    CatStream.Close();
                    FileOperations.DeleteFileCATByDeviceId(idtlt);

                    LoggerManager.Warn($"{idtlt} - Eccezione nella decodifica di una CAT dall'XML. File eliminato. Ex: {e.Message}");
                    return null;
                }
            }
            return null;
        }


        /// <summary>
        /// Carica una nuova tabella di conversione a ShortName da file
        /// </summary>
        public void LoadNewCat(string idtlt, string vF)
        {
            DlmsValueAndType MeterCat = LoadCatFromFile(idtlt, vF);
            if (MeterCat != null)
            {
                ((DlmsShortNameReferenceTnv)NameReference).LoadTranslateDictionary(MeterCat);
                LoggerManager.Debug($"ID {idtlt} - Loaded {((DlmsShortNameReferenceTnv)NameReference).CountEntries()} table entries from file {vF}");
            }

            else
                LoggerManager.Error($"ID {idtlt} - Error loading from file {vF} CAT");
        }


        /// <summary>
        /// Recupera informazioni sui meter che hanno chiamato ma sono sconosciuti al sistema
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
            LoggerManager.Info($"New element for the unknown LDN table: LDN {id} from {address}");

            redis.AddPdrLdnCouple(address, id);
        }

        //NOTA: La sposterei in NameReference
        /// <summary>
        /// Serializza la risposta del dispositvo e salva su file usando la FV o, se non è possibile, il PDR
        /// </summary>
        public bool StoreCAT(string sIdentifiedPDR, string sVF, DlmsValueAndType toSaveCat)
        {
            //sarebbe meglio gestire il salvataggio con la VF letta, non con quella da anagrafica ... non si corre il rischio di sbagliare CAT?
            Stream CATstream;
            //Intercetto eventuali errori nel salvataggio delle informazioni per consentire cmq la prosecuzione della comunicazione con il dispositivo remoto
            try
            {
                if (string.IsNullOrEmpty(sVF) || sVF.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                    CATstream = FileOperations.CAT_OutputStream(sIdentifiedPDR, sIdentifiedPDR);  //In caso di VF non usabile come filename ripiego sul PDR
                else
                    CATstream = FileOperations.CAT_OutputStream(sIdentifiedPDR, sVF);

                XmlDocument xDoc = new XmlDocument();
                xDoc.LoadXml(DlmsValueAndTypeXmlSerializer.CreateXmlCatFromDlmsValueAndType(toSaveCat));
                xDoc.Save(CATstream);
                CATstream.Close();
                //TODO (Simone) Inviare una mail di segnalazione che è stato trovato un nuovo dispositivo? Così potremmo poi inserirlo come risorsa embedded
                return true;
            }
            catch (Exception e)
            {
                LoggerManager.Error($"ID {sIdentifiedPDR} - Exception storing CAT file: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Esegue una GetRequest dell'oggetto per la tabella di conversione. Ritorna il DlmsValueAndType estratto dalla risposta. Null se non riesce ad ottenerlo.
        /// </summary>
        public DlmsValueAndType AskCAT(string idtlt)
        {
            DlmsFullObject dlmsFO = new DlmsFullObject(DlmsObjectId.CurrentAssociation, null); //CurrentAssociation è standard posso parrasa da Id a Full tranquillamente

            byte[] Request = NameReference.GetBytesForGetRequest(dlmsFO, DlmsAttributeId.Attr2);
            (DlmsReceivedData Response, MeterCommunicationResult Res) = RequestTnvResponse(Request, idtlt);
            if (Res != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error($"ID {idtlt} - Error retreiving CAT from remote: MeterCommunicationResult = {Res}");
                return null;
            }

            if (Response?.DlmsResult == DlmsResult.Success)
                return Response.dlmsValueAndType;
            else
            {
                LoggerManager.Error($"ID {idtlt} - Error retreiving CAT from remote: response was null or Result != Success");
                return null;
            }
        }

        #endregion CAT =========================================================================================


        #region UNITS

        /// <summary>
        /// Decrypt the datagram and return the Dlms Value and Type 
        /// </summary>
        /// <param name="Value">dlmsValueAndType.value</param>
        /// <returns>
        /// true = Success
        /// false = Security error or malformed datagram
        /// </returns>
        public bool ExtractFromDatagram(out object Value)
        {
            //Se Datagram fosse null non saremmo arrivati fin qui quindi non servono controlli
            
            if (Datagram.Length < 8) //Controllo minimo per evitare eccezioni di decodifica
            {
                Value = null;
                LoggerManager.Error($"ID {RemoteID} - Datagram too short: {Datagram.Length} bytes");
                return false;
            }
            Datagram = Datagram.Skip(8).ToArray(); //Eliminazione dell'header TCP
            DlmsReceivedData Response = DecodeReceivedPacket(Datagram);

            if (Response is null)
            {
                Value = null;
                LoggerManager.Error($"ID {RemoteID} - Decode error");
                return false;
            }
            Value = Response.dlmsValueAndType.value;
            return true;           
        }

        /// <summary>
        /// Prima di chiudere la comunicazione si prende il FrameCounter aggiornato dal decoder.
        /// </summary>
        public override void CloseCommunication()
        {
            //online_frame_counter viene utilizzato per il salvataggio nel campo FCON della StrategyResult
            if (NameReference.DlmsDecoder != null)
                online_frame_counter = NameReference.GetLocalFrameCounter();
            LoggerManager.Debug($"ID {RemoteID} - Updating FrameCounterOnline to {online_frame_counter}");
            base.CloseCommunication();
        }

        #endregion UNITS


        #region Metodi di supporto alle strategie

        /// <summary>
        /// Ovverride che incrementa il Local FrameCounter dopo aver inviato il pacchetto.
        /// </summary>
        public override MeterCommunicationResult SendReceive(byte[] pduRequest, out byte[] pduResponse)
        {
            return SendReceive(pduRequest, out pduResponse, false);
        }

        /// <summary>
        /// Ovverride che incrementa il Local FrameCounter dopo aver inviato il pacchetto.
        /// </summary>
        protected override MeterCommunicationResult SendReceive(byte[] pduRequest, out byte[] pduResponse, bool SkipFirstSend)
        {
            MeterCommunicationResult Result = base.SendReceive(pduRequest, out pduResponse, SkipFirstSend);
            if ((Result == MeterCommunicationResult.OK_OK) && (IncrementLocalFrameCounter))
                NameReference.IncrementLocalFrameCounter();

            return Result;
        }

        /// <summary>
        /// Esegue una SendReceive e ritorna il byte[] che rappresenta la risposta.
        /// </summary>
        /// <param name="packetRequest">byte[] da spedire</param>
        private byte[] SendMessageAndGetReceivedPacket(byte[] packetRequest)
        {
            MeterCommunicationResult mcr = SendReceive(packetRequest, out byte[] pduResponse);
            if ((mcr != MeterCommunicationResult.OK_OK) || (pduResponse == null))
                return null;

            return pduResponse;
        }


        /// <summary>
        /// Esegue una GetRequestWithList e ritorna gli oggetti recuperati
        /// </summary>
        /// <param name="requests">Lista dei descrittori degli oggetti da chiedere</param>
        /// <param name="sLogId">ID del dispositivo, usato solo per log</param>
        /// <param name="cResult">Esito della comunicazione</param>
        /// <returns>Un array di oggetti</returns>
        public object[] RetrieveObjectListValues(List<DlmsObjectDescriptor> requests, string sLogId, ref MeterCommunicationResult cResult)
        {
            LoggerManager.Debug($"ID {sLogId} - Asking {requests.Count} objects using GetRequestWithList");

            byte[] PacketRequest = GetBytesForGetRequestWithList(requests);

            (DlmsReceivedData dlmsReceivedData, MeterCommunicationResult Res) = RequestTnvResponse(PacketRequest, sLogId);
            cResult = Res;
            if (dlmsReceivedData == null)
                return null;

            //Nota: qui non si può eseguire un controllo sul servizio GetResponseWithList. Nel caso sfortunato in cui si esegua
            //una richiesta con lista di un solo oggetto, il decoder non riesce a individuare che il servizio è GetResponseWithList,
            //ma lascerà solamente GetResponse. Questo perchè la distinzione è fatta solamente dal SAC e non dal Wrapper, sulla base
            //della lunghezza del campo Data. Per questo si controlla solamente il Result.
            if (dlmsReceivedData.DlmsResult != DlmsResult.Success)
            {
                LoggerManager.Info($"ID {sLogId} - Error on retriving objects using GetRequestWithList with result = {dlmsReceivedData.DlmsResult}");
                return null;
            }

            List<object> ObtainedValues = new List<object>();
            foreach (var item in dlmsReceivedData.ValueAndTypeList)
                ObtainedValues.Add(item.value);

            LoggerManager.Debug($"ID {sLogId} - Retrieved {ObtainedValues.Count} objects using GetRequestWithList");

            return ObtainedValues.ToArray();
        }

        /// <summary>
        /// Esegue una SendReceive e ritorna l'oggetto del DlmsValueAndType contenuto nella risposta.
        /// </summary>
        public object RetrieveObjectValue(DlmsFullObject dlmsFO, DlmsAttributeId attributeId, string sLogId, ref MeterCommunicationResult cResult)
        {
            LoggerManager.Debug($"ID {sLogId} - Asking {dlmsFO.oId}/{attributeId}");
            byte[] packetRequest = GetBytesForGetRequest(dlmsFO, attributeId);

            DlmsReceivedData dlmsReceivedData;
            (dlmsReceivedData, cResult) = RequestTnvResponse(packetRequest, sLogId);

            if (dlmsReceivedData == null)
                return null;

            if (dlmsReceivedData.DlmsResult != DlmsResult.Success)
            {
                LoggerManager.Info($"ID {sLogId} - Error on retriving {dlmsFO.oId} attribute {attributeId}");
                return null;
            }

            return dlmsReceivedData.dlmsValueAndType.value;
        }

        public DlmsReceivedData RetrieveDlmsReceivedData(DlmsFullObject dlmsFO, DlmsAttributeId attributeId, string sLogId, ref MeterCommunicationResult cResult)
        {
            LoggerManager.Debug($"ID {sLogId} - Asking {dlmsFO.oId}/{attributeId}");
            byte[] packetRequest = GetBytesForGetRequest(dlmsFO, attributeId);

            DlmsReceivedData dlmsReceivedData;
            (dlmsReceivedData, cResult) = RequestTnvResponse(packetRequest, sLogId);

            return dlmsReceivedData;
        }

        #region Gestione Risposta a blocchi con blocchi ricomposti dal SAC

        //NOTA 11/12/23: nel caso di comunicazione cifrata ed autenticata, il wrapper dovrebbe comportarsi allo stesso modo,
        //pertanto, non si devono apportare modifiche a questa funziona, se non per le stampe dei log. Non è infatti possibile estrarre il numero di blocco
        //ricevuto da un pacchetto cifrato. Nè tantomeno si hanno i pacchetti decifrati. Le operazioni di decifratura avvengono
        //solo all'interno del wrapper che restituisce solo strutture dati contenenti i vari campi del pacchetto e mai un array di byte che rappresenti
        //il pacchetto ricevuto.


        //La classe protocollo si interfaccia con le classi Strategia tramite DlmsReceivedData mentre si interfaccia con la classe BaseProtocol
        //con Byte[]
        //Il metodo ReceiveTnvResponse (e di conseguenza anche il RequestTnvResponse) esegue una conversione sulle risposte a blocchi per 
        //facilitare gli utilizzatori. Qualora la risposta ad una richiesta venga effettuata a blocchi, il metodo stesso si occupa di rihiedere
        //via via il blocco successivo e alla fine di decodificarli in un unico elemento tramite il Wrapper.
        public (DlmsReceivedData, MeterCommunicationResult) RequestTnvResponse(byte[] packetRequest, string sHeaderLog)
        {
            LoggerManager.Debug($"ID {sHeaderLog} - Sending bytes {StringByteHelper.ByteArrayToString(packetRequest)}");

            byte[] packetResponse;
            MeterCommunicationResult res = CombinedSendReceive(packetRequest, out packetResponse, false, out DlmsReceivedData dlmsReceivedData);

            if ((res != MeterCommunicationResult.OK_OK) || (packetResponse == null))
                return (null, res);

            if (dlmsReceivedData == null)
                dlmsReceivedData = DecodeReceivedPacket(packetResponse);

            if (dlmsReceivedData == null)
            {
                LoggerManager.Warn($"ID {sHeaderLog} - Error in decoding received packet: {StringByteHelper.ByteArrayToString(packetResponse)}");
                return (null, res);
            }
            //Caso della risposta con trasmissione a blocchi.
            //La presenza di blocchi viene verificata.
            //Se non ci sono blocchi si restituisce la DlmsReceivedData contenente la risposta.
            //Se sono presenti blocchi i dati vengono concatenati ed ogni volta si passa al wrapper tutto quello che è stato ricevuto.
            //Se la risposta è completa il Wrapper restituisce la decodifica della risposta.
            //Se la risposta non è completa il Wrapper restituisce il pacchetto da inviare al meter per la richiesta del blocco successivo
            if (!IsResponseWithDataBlock(dlmsReceivedData))
            {
                LoggerManager.Debug($"ID {sHeaderLog} - Response received (no blocks): {StringByteHelper.ByteArrayToString(packetResponse)}");
                return (dlmsReceivedData, res);
            }

            //Da qui in poi siamo nel caso di risposta a blocchi. A causa di come il wrapper gestisce le risposte a blocchi, si deve agire nel seguente modo:
            //quando si inizia la gestione di una risposta a blocchi, si deve smettere di incrementare il LocalFrameCounter, perchè il wrapper deve vedere sempre lo stesso.
            //Allo stesso tempo, però si deve tenere conto di quanti pacchetti si inviano, perchè una volta terminata la risposta a blocchi, siamo
            //noi a dover fornire nuovamente al wrapper il LocalFrameCounter, che non deve ripartire da dove avevamo smesso di incrementarlo, ma appunto,
            //deve tenere conto in ogni caso dei pacchetti che sono stati inviati gestendo la risposta a blocchi.

            //Da adesso in poi smetteremo di incrementare il FrameCounter: dobbiamo però salvarci il valore che aveva prima dell'inizio della gestione dei blocchi,
            //per continuare ad aumentarlo localmente, senza passarlo al wrapper.
            uint NormalFrameCounter = NameReference.GetLocalFrameCounter();

            try
            {
                //Interrompiamo l'incremento del LocalFrameCounter
                IncrementLocalFrameCounter = false;

                if (AuthComm == AuthenticatedComm.NotInitialized)
                {
                    if (IsAuthenticatedCommunication())
                        AuthComm = AuthenticatedComm.Authenticated;
                    else
                        AuthComm = AuthenticatedComm.NotAuthenticated;
                }

                if (!ConditionedBlockNumberExtraction(sHeaderLog, packetResponse, out int iReceivedBlockNumber))
                    return (null, res);

                if (!ExtractBlockResponse(dlmsReceivedData, out int iNextBlockNumber, out byte[] nextDataBlockRequest))
                {
                    LoggerManager.Warn($"ID {sHeaderLog} - Error in extracting block number from packet: {StringByteHelper.ByteArrayToString(packetResponse)}");
                    return (null, res);
                }

                //Metto da parte i pacchetti ricevuti per la decodifica del pacchetto successivo
                List<byte> totalBlocks = new List<byte>();
                totalBlocks.AddRange(packetResponse);
                byte[] totalResponse = totalBlocks.ToArray();

                bool SkipFirstSend = false;

                //Entriamo nel loop di gestione dei blocchi
                while (IsResponseWithDataBlock(dlmsReceivedData))
                {
                    if (AuthComm == AuthenticatedComm.Authenticated)
                        LoggerManager.Debug($"ID {sHeaderLog} - Sending Ack to received block");
                    else
                        LoggerManager.Debug($"ID {sHeaderLog} - Sending Ack to block {iReceivedBlockNumber}. Requesting next (#{iNextBlockNumber + 1}) block");

                    res = CombinedSendReceive(nextDataBlockRequest, out byte[] nextBlockResponse, SkipFirstSend, true, true, out dlmsReceivedData);

                    if ((res != MeterCommunicationResult.OK_OK) || (nextBlockResponse == null))
                        return (null, res);

                    //Incrementiamo il contatore per tenere conto del pacchetto di Ack al blocco che abbiamo inviato
                    NormalFrameCounter++;

                    totalBlocks.AddRange(nextBlockResponse);
                    totalResponse = totalBlocks.ToArray();

                    //Se non è l'ultimo blocco qui dentro ci trovo l'array di bytes da inviare al meter per la richiesta
                    //del pacchetto successivo
                    //Se è l'ultimo blocco ci trovo la decodifica di tutti i blocchi.
                    //Il Wrapper fa anche dei controlli di coerenza dell'invokeId, pertanto qui vengono omessi

                    //[Lorenzo 20/02/24]: La decode receive packet viene eseguita all'interno della CombinedSendReceive e viene messo in out il DlmsReceivedData. Tuttavia, nel caso di risposta a blocchi,
                    //si deve fornire al wrapper la risposta totale, quindi in questo caso va invocata nuovamente
                    dlmsReceivedData = DecodeReceivedPacket(totalResponse);
                    if (dlmsReceivedData == null)
                    {
                        LoggerManager.Warn($"ID {sHeaderLog} - Error in decoding total response: {StringByteHelper.ByteArrayToString(totalResponse)}");
                        return (null, res);
                    }

                    //Se nella DlmsReceivedData non c'è la GetNextBlock da inviare all'apparato allora significa che ho appena processato
                    //l'ultimo blocco e quindi posso restituire il risutato
                    if (!IsResponseWithDataBlock(dlmsReceivedData))
                    {
                        LoggerManager.Debug($"ID {sHeaderLog} - Last block received. RawData of TotalResponse: {PrintRowData(StringByteHelper.ByteArrayToString(totalResponse))}");
                        return (dlmsReceivedData, res);
                    }

                    if (!ConditionedBlockNumberExtraction(sHeaderLog, nextBlockResponse, out iReceivedBlockNumber))
                    {
                        LoggerManager.Warn($"ID {sHeaderLog} - Error in decoding received packet: {StringByteHelper.ByteArrayToString(nextBlockResponse)}");
                        return (null, res);
                    }

                    if (!ExtractBlockResponse(dlmsReceivedData, out iNextBlockNumber, out nextDataBlockRequest))
                    {
                        LoggerManager.Warn($"ID {sHeaderLog} - Error in extracting NextDataBlockRequest from DlmsReceivedData obtained by: {StringByteHelper.ByteArrayToString(totalResponse)}");
                        return (null, res);
                    }
                }
            }
            finally
            {
                //Prima di uscire rimetto a true il flag per incrementare il LFC e contestualmente riporto il valore del LFC
                //a quello che deve assumere nel prossimo pacchetto, visto che abbiamo continuato ad incrementare il counter
                IncrementLocalFrameCounter = true;
                NameReference.UpdateLocalFrameCounter(NormalFrameCounter);
            }

            return (dlmsReceivedData, res);
        }


        /// <summary>
        /// Funzione di utilità per rimuovere l'intestazione dei blocchi da una risposta totale
        /// </summary>
        /// <returns>Solo i RawData concatenati.</returns>
        private string PrintRowData(string v)
        {
            string RawData = v;
            while (RawData.Contains("C402"))
            {
                int index = RawData.IndexOf("C402");
                RawData = RawData.Remove(index, 24);
            }
            return RawData;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="byteRequest">Array di byte da spedire</param>
        /// <param name="byteResponse">Array di byte ricevuti in risposta</param>
        /// <param name="responseWithBlock">Indica se si attendono dei blocchi o no</param>
        /// <param name="dlmsReceivedData">Dati ricevuti già decodificati col decoder, solo se responseWithBlock = true</param>
        /// <returns></returns>
        protected MeterCommunicationResult CombinedSendReceive(byte[] byteRequest, out byte[] byteResponse, bool responseWithBlock, out DlmsReceivedData dlmsReceivedData)
        {
            return CombinedSendReceive(byteRequest, out byteResponse, false, responseWithBlock, true, out dlmsReceivedData);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="byteRequest">Array di byte da spedire</param>
        /// <param name="byteResponse">Array di byte ricevuti in risposta</param>
        /// <param name="SkipFirstSend">Indica se eseguire lo skip della prima Send</param>
        /// <param name="responseWithBlock">Indica se si attendono dei blocchi o no</param>
        /// <param name="dlmsReceivedData">Dati ricevuti già decodificati col decoder, solo se responseWithBlock = true</param>
        /// <returns></returns>
        private MeterCommunicationResult CombinedSendReceive(byte[] byteRequest, out byte[] byteResponse, bool SkipFirstSend, bool responseWithBlock, bool repeat, out DlmsReceivedData dlmsReceivedData)
        {
            byteResponse = null;
            dlmsReceivedData = null;
            //Se l'ultima send è stata un retry e l'InvokeId non è gestito non posso andare avanti perché non saprei gestire
            //adeguatamente la risposta
            if (ReTry != 0 && !InvokeIdCheck)
            {
                LoggerManager.Error($"ID {RemoteID} - A previous timeout and the missing InvokeIdCheck force to stop the procedure");
                return MeterCommunicationResult.NOK_HostNotResponding;
            }

            MeterCommunicationResult res = SendReceive(byteRequest, out byteResponse, SkipFirstSend);
            if (res != MeterCommunicationResult.OK_OK)
            {
                return res;
            }

            //Se mi aspetto un blocco, è inutile eseguire la decodifica qui dentro,
            //perchè il wrapper ha bisogno di tutti i blocchi concatenati.
            if (responseWithBlock)
                return res;

            //Se invece è una risposta singola, o il primo di una serie di blocchi, posso decodificare direttamente qui
            dlmsReceivedData = DecodeReceivedPacket(byteResponse);
            //Se il wrapper non riesce a decodificarla non posso fare nessuno dei controlli successivi
            if (dlmsReceivedData == null)
                return res;

            //Controllo se il meter ha valutato il FrameCounter come errato e ci ha mandato quello nuovo
            bool IsNack21 = IsNackCF21(dlmsReceivedData);
            if (dlmsReceivedData.dlmsServiceType == DlmsServiceType.ExceptionResponse || IsNack21)
            {
                if (UpdateFrameCounterAndRepeatRequest(dlmsReceivedData, IsNack21))
                {
                    //Se sono qui, significa che ho aggiornato il FrameCounter con quello ottenuto dal dispositivo.
                    //Ripeto la richiesta fatta in precedenza.
                    if (repeat)
                    {
                        LoggerManager.Debug($"ID {RemoteID} - Repeating last request with the correct FrameCounter provided by the device");
                        byte[] ByteRequestForRetry = RepeatLastEncodingRequest();
                        return CombinedSendReceive(ByteRequestForRetry, out byteResponse, SkipFirstSend, responseWithBlock, false, out dlmsReceivedData);
                    }
                    else
                        return MeterCommunicationResult.KO_SecurityError;
                }
                else
                {
                    LoggerManager.Warn($"ID {RemoteID} - Discarded message with wrong frame counter. Cannot retrieve new FrameCounter");
                    return MeterCommunicationResult.KO_SecurityError;
                }
            }

            if (!InvokeIdCheck || dlmsReceivedData.dlmsServiceType == DlmsServiceType.DisconnectResponse || dlmsReceivedData.dlmsServiceType == DlmsServiceType.RequestNextBlock)
            {
                if (InvokeIdCheck)
                    LoggerManager.Debug($"ID {RemoteID} - Skipped check on InvokeID (service is: {dlmsReceivedData.dlmsServiceType})");
                return res;
            }


            //Verifica che la risposta appena ottenuta sia effettivamente la risposta alla richiesta appena effettuata
            //L'invokeId DEVE corrispondere altrimenti è una intrusione da scartare
            int SentInvokeID = GetSentInvokeID() & 0x0F;
            int ReceivedInvokeId = dlmsReceivedData.InvokeId & 0x0F;

            if (ReceivedInvokeId == SentInvokeID)
                return res;

            if (dlmsReceivedData.dlmsServiceType == DlmsServiceType.DataNotification)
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

            //Ripetizione dell'attesa con SkipFirstSend = true: attendo che arrivi il pacchetto con InvokeID corretto, non è necessario che ripeta la send
            LoggerManager.Warn($"ID {RemoteID} - Discarded message with wrong InvokeId ({ReceivedInvokeId} instead of {SentInvokeID})");
            return CombinedSendReceive(byteRequest, out byteResponse, SkipFirstSend: true, responseWithBlock, true, out dlmsReceivedData);
        }

        /// <summary>
        /// Controlla la risposta vedendo se è un NACK con un nuovo FrameCounter da utilizzare
        /// </summary>
        /// <param name="dlmsReceivedData"></param>
        /// <returns>True se ha aggiornato il decoder con il nuovo FrameCounter, false altrimenti</returns>
        private bool UpdateFrameCounterAndRepeatRequest(DlmsReceivedData dlmsReceivedData, bool isNack21)
        {
            LoggerManager.Info($"ID {RemoteID} - Meter replied with NACK: possibly due to an incorrect FrameCounter");
            uint? NewOnlineCounter = SearchNewFC(dlmsReceivedData);

            //Per i meter per i quali siamo sicuri che il frame counter della ExceptionResponse è corretto possiamo provare a utilizzarlo,
            //Per gli altri no Riccardo
            //Se il FC lo ricavo dalla ExceptionResponse devo verificare che sia affidabile ossevando il flag UpdateFCFromExceptionResponse.
            //Se invece lo ricavo dalla CF21 non devo fare verifiche e procedo 
            if (NewOnlineCounter.HasValue &&
                ((!isNack21 && UpdateFCFromExceptionResponse) || isNack21))
            {
                LoggerManager.Info($"ID {RemoteID} - Update frame counter online from {sm.localFrameCounter} to {NewOnlineCounter}");
                sm.localFrameCounter = (uint)NewOnlineCounter;
                NameReference.UpdateLocalFrameCounter(NewOnlineCounter.Value);
                return true;
            }

            return false;
        }

        ///// <summary>
        ///// Controlla se è un NACK che probabilmente contiene il FrameCounter corretto
        ///// </summary>
        ///// <param name="dlmsReceivedData"></param>
        ///// <returns>True se è una risposta inaspetatta</returns>
        //private bool IsNackResponse(DlmsReceivedData dlmsReceivedData)
        //{
        //    return dlmsReceivedData.dlmsServiceType == DlmsServiceType.ExceptionResponse || IsNackCF21(dlmsReceivedData);
        //}

        /// <summary>
        /// Cerca un nuovo valore del FrameCounter
        /// </summary>
        /// <param name="dlmsReceivedData"></param>
        /// <returns>Null se non è stato possibile ricavarlo. Il valore da utilizzzare altrimenti.</returns>
        private uint? SearchNewFC(DlmsReceivedData dlmsReceivedData)
        {
            //Se la risposta è una ExceptionResponse 
            if (dlmsReceivedData.dlmsServiceType == DlmsServiceType.ExceptionResponse)
            {
                LoggerManager.Debug($"ID {RemoteID} - Looking for new FrameCounter in ExceptionResponse");
                return DlmsUniTsDataManagerTnv.GetCounterFromExceptionResponse(dlmsReceivedData);
            }
            //Alcuni meter più vecchi usano la CF21 al posto della ExceptionResponse, per comunicare il nuovo FC
            else if (IsNackCF21(dlmsReceivedData))
            {
                LoggerManager.Debug($"ID {RemoteID} - Looking for new FrameCounter in CF21");
                return DlmsUniTsDataManagerTnv.GetCounterFromCF21(dlmsReceivedData);
            }
            return null;
        }

        /// <summary>
        /// Stabilisce se la risposta è una CF21 utilizzata come NACK, per inidicare un FrameCounterErrato
        /// </summary>
        /// <param name="dlmsReceivedData">Risposta ricevuta</param>
        private bool IsNackCF21(DlmsReceivedData dlmsReceivedData)
        {
            if (dlmsReceivedData.dlmsServiceType == DlmsServiceType.DataNotification)
            {
                byte[] CF = (byte[])dlmsReceivedData.dlmsValueAndType.value;
                if (CF[0] == 21)
                    return true;
            }
            return false;
        }


        /// <param name="dlmsReceivedData">Pacchetto decodificato dal wrapper</param>
        /// <returns>True se nel DlmsReceiveData passatogli c'è la richiesta per il blocco. False se c'è la risposta totale decodificata</returns>
        private bool IsResponseWithDataBlock(DlmsReceivedData dlmsReceivedData)
        {
            return dlmsReceivedData.dlmsServiceType == DlmsServiceType.RequestNextBlock;
        }

        private bool IsAuthenticatedCommunication()
        {
            return NameReference.IsAuthenticatedCommunication();
        }

        /// <summary>
        /// Estrae il numero del blocco ricevuto, solo se la comunicazione non è cifrata.
        /// </summary>
        /// <param name="sHeaderLog">Stringa per log</param>
        /// <param name="packetResponse">PDU della risposta</param>
        /// <param name="iReceivedBlockNumber">-1 se il pacchetto è cifrato. Il numero del blocco ricevuto se è in chiaro</param>
        /// <returns>True se non ci sono errori.</returns>
        private bool ConditionedBlockNumberExtraction(string sHeaderLog, byte[] packetResponse, out int iReceivedBlockNumber)
        {
            iReceivedBlockNumber = -1;
            if (AuthComm == AuthenticatedComm.NotAuthenticated)
            {
                if (!ExtractReceivedBlockNumber(packetResponse, out iReceivedBlockNumber))
                {
                    LoggerManager.Warn($"ID {sHeaderLog} - Error in decoding received packet: {StringByteHelper.ByteArrayToString(packetResponse)}");
                    return false;
                }
                LoggerManager.Debug($"ID {sHeaderLog} - Received blocks response: block n. {iReceivedBlockNumber}");
            }
            else
                LoggerManager.Debug($"ID {sHeaderLog} - Can't get Received block number from an encrypted packet.");

            return true;
        }

        /// <summary>
        /// Estrae il numero di blocco dalla PDU ricevuta.
        /// </summary>
        /// <param name="receivedBlock">PDU ricevuta</param>
        /// <param name="iBlockNumber">Numero del blocco</param>
        private bool ExtractReceivedBlockNumber(byte[] receivedBlock, out int iBlockNumber)
        {
            iBlockNumber = 0;
            int offset = 4;
            if (!EstraiValore(receivedBlock, ref offset, out uint uiReceivedBlock))
                return false;

            iBlockNumber = (int)uiReceivedBlock;
            return true;
        }

        /// <summary>
        /// Estrae la risposta a blocchi, indipendentemente dal tipo di comunicazione (cifrata o meno)
        /// </summary>
        private bool ExtractBlockResponse(DlmsReceivedData dlmsReceivedData, out int iNextBlockNumber, out byte[] nextDataBlockRequest)
        {
            if (AuthComm == AuthenticatedComm.Authenticated)
                return ExtractBlockResponseAuth(dlmsReceivedData, out iNextBlockNumber, out nextDataBlockRequest);
            else
                return ExtractBlockResponseNotAuth(dlmsReceivedData, out iNextBlockNumber, out nextDataBlockRequest);
        }

        /// <summary>
        /// Estrae il blocco ricevuto da un pacchetto in chiaro
        /// </summary>
        /// <param name="dlmsReceivedData"></param>
        /// <param name="iNextBlockNumber">Numero del prossimo blocco</param>
        /// <param name="nextDataBlockRequest">PDU per ichiesta del prossimo blocco</param>
        /// <returns></returns>
        private bool ExtractBlockResponseNotAuth(DlmsReceivedData dlmsReceivedData, out int iNextBlockNumber, out byte[] nextDataBlockRequest)
        {
            iNextBlockNumber = 0;

            nextDataBlockRequest = null;
            if ((dlmsReceivedData.dlmsServiceType != DlmsServiceType.RequestNextBlock) ||
                (dlmsReceivedData.dlmsValueAndType.dlmsDataType != DlmsDataType.OctetString))
                return false;

            nextDataBlockRequest = new byte[((byte[])dlmsReceivedData.dlmsValueAndType.value).Length];
            Array.Copy(((byte[])dlmsReceivedData.dlmsValueAndType.value), nextDataBlockRequest, ((byte[])dlmsReceivedData.dlmsValueAndType.value).Length);

            int offset = 3;
            if (!EstraiValore(nextDataBlockRequest, ref offset, out uint uiNextBlock))
                return false;

            iNextBlockNumber = (int)uiNextBlock;
            return true;
        }

        /// <summary>
        /// Estrae il blocco ricevuto da un pacchetto cifrato.
        /// </summary>
        /// <param name="dlmsReceivedData">DlmsReceivedData decodificato dal wrapper. Contiene la richiesta per il prossimo blocco.</param>
        /// <param name="iNextBlockNumber">Sempre -1</param>
        /// <param name="nextDataBlockRequest">Se PDU richiesta del prossimo blocco</param>
        /// <returns></returns>
        private bool ExtractBlockResponseAuth(DlmsReceivedData dlmsReceivedData, out int iNextBlockNumber, out byte[] nextDataBlockRequest)
        {
            iNextBlockNumber = -1;

            nextDataBlockRequest = null;
            if ((dlmsReceivedData.dlmsServiceType != DlmsServiceType.RequestNextBlock) ||
                (dlmsReceivedData.dlmsValueAndType.dlmsDataType != DlmsDataType.OctetString))
                return false;

            nextDataBlockRequest = new byte[((byte[])dlmsReceivedData.dlmsValueAndType.value).Length];
            Array.Copy(((byte[])dlmsReceivedData.dlmsValueAndType.value), nextDataBlockRequest, ((byte[])dlmsReceivedData.dlmsValueAndType.value).Length);

            return true;
        }

        private static bool EstraiValore(byte[] buffer, ref int iOffset, out UInt32 uResult)
        {
            int offset = EstraiValore(buffer, iOffset, out uResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        private static int EstraiValore(byte[] buffer, int iOffset, out uint uiResult)
        {
            if (buffer == null || buffer.Length < iOffset + 4)
            {
                uiResult = 0;
                return iOffset;
            }
            uiResult = buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            return iOffset;
        }
        #endregion Gestione Risposta a blocchi con blocchi ricomposti dal SAC


        #region Preprotected Packets

        public MeterCommunicationResult SendPreprotected(byte[] packetRequest)
        {
            NameReference.IncrementLocalFrameCounter();
            return wrapper.SendPreprotected(packetRequest);
        }

        /// <summary>
        /// Esegue una SendReceive e ritorna l'oggetto del DlmsValueAndType contenuto nella risposta.
        /// </summary>
        public MeterCommunicationResult PreprotectedForAskValue(DlmsFullObject dlmsFO, DlmsAttributeId attributeId, string sLogId)
        {
            LoggerManager.Debug($"ID {sLogId} - Creating preprotected packet for {dlmsFO.oId}/{attributeId}");
            byte[] packetRequest = GetBytesForGetRequest(dlmsFO, attributeId);

            return wrapper.SendPreprotected(packetRequest);
        }


        /// <summary>
        /// Esegue una GetRequestWithList e ritorna gli oggetti recuperati
        /// </summary>
        /// <param name="requests">Lista dei descrittori degli oggetti da chiedere</param>
        /// <param name="sLogId">ID del dispositivo, usato solo per log</param>
        /// <param name="cResult">Esito della comunicazione</param>
        /// <returns>Un array di oggetti</returns>
        public MeterCommunicationResult PreprotectedForRetrieveObjectListValues(List<DlmsObjectDescriptor> requests, string sLogId)
        {
            LoggerManager.Debug($"ID {sLogId} - Creating packet to ask {requests.Count} objects using GetRequestWithList");
            byte[] packetRequest = NameReference.GetBytesForGetRequestWithList(requests);
            return wrapper.SendPreprotected(packetRequest);
        }

        #endregion Preprotected Packets

        #endregion Metodi di supporto alle strategie


        #region PER RIPETERE L'ULTIMA RICHIESTA DI CODIFICA AL TNV

        private class WrapperRequest
        {
            public string MethodName;
            public object[] MethodParams;

            public WrapperRequest(string methodName, object[] methodParams)
            {
                MethodName = methodName;
                MethodParams = methodParams;
            }

            public override string ToString()
            {
                return MethodName;
            }
        }

        #endregion PER RIPETERE L'ULTIMA RICHIESTA DI CODIFICA AL TNV
    }

    public enum AuthenticatedComm
    {
        NotInitialized,
        NotAuthenticated,
        Authenticated
    }

}
