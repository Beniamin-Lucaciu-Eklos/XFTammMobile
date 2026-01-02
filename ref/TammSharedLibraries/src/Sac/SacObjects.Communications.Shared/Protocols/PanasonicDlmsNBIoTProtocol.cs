using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Protocols
{
    public class PanasonicDlmsNBIoTProtocol : DlmsTnvProtocol, IPacketIdentifier
    {
        private PacketIdentifier identifier;
        private EncodingRequest lastRequest;

        public PanasonicDlmsNBIoTProtocol(IBaseDevice device, WrapperConnector wc) : base(device, wc, new DlmsLogicalNameReferenceTnv(TimeRangeSelectorType.Unix))
        {
            identifier = PacketIdentifier.BuildPacketIdentifierFor("DLMS");
            protoc = Protocolli.DLMS_TNV;
            cmod = StrategyMode.NBIoT;
            SetupEndPoints(0x0001, 0x00010000);
        }

        public EncodingRequest getLastRequest()
        {
            return lastRequest;
        }

        //Crea un decoder specifico per il Panasonic
        public void createDlmsDecoder()
        {
            DlmsDecoderParameters parameters = new DlmsDecoderParameters();

            //ushort clientProfile = 41;
            parameters.decoderType = DecoderType.Panasonic;
            parameters.dlmsChannelParameters = new DlmsChannelParameters();
            parameters.securityLevel = SecurityLevel.NoSecurity;
            parameters.dlmsChannelParameters.nuance = Tsm.Dlms.DlmsNuance.None;
            //parameters.dlmsChannelParameters.timeoutMS = 3600000; //metto un timeout spropositato di un'ora per andare in debug 10000;
            //parameters.dlmsChannelParameters.txMaxPDUSize = 1024;
            parameters.dlmsChannelParameters.securityMaterial = sm;
            //parameters.dlmsChannelParameters.preEstablished = true;
            //parameters.dlmsChannelParameters.clientId = clientProfile;
            parameters.inputPolicy = Tsm.Dlms.Security.DlmsSecuritySuiteFeatures.Encryption;
            parameters.outputPolicy = Tsm.Dlms.Security.DlmsSecuritySuiteFeatures.Encryption;

            NameReference.DlmsDecoder = DlmsDecoderCreator.CreateDecoder(parameters);
        }

        public void setHeaderLog(string headerLog)
        {
            _device.sHeaderLog = headerLog;
        }


        #region encoding

        /// <summary>
        /// Generates bytes to send to device for a GetRequest
        /// </summary>
        /// <param name="dlmsfo"></param>
        /// <param name="attributeId"></param>
        /// <returns></returns>
        public override byte[] GetBytesForGetRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId)
        {
            byte[] beforeTcpWrapper = base.GetBytesForGetRequest(dlmsFo, attributeId);
            ((TCP_Wrapper)wrapper).Send(beforeTcpWrapper);
            byte[] afterTcpWrapper = new byte[(((IByteArrayDevice)_device).bytesToSend.Length)];
            Array.Copy(((IByteArrayDevice)_device).bytesToSend, afterTcpWrapper, ((IByteArrayDevice)_device).bytesToSend.Length);

            //Per adesso metto qui l'incremento del localFrameCounter, ma probabilmente non va bene nel caso di ritrasmissioni
            //Attenzione!! Questo incrementa il localFrameCounter dell' ICube.XmlPdu.SecurityMaterial che è stato usato 
            //per creare il Tsm.Dlms.Security.IDlmsSecurityMaterial che è quello usato dal Wrapper.
            //Il localFrameCounter del Tsm.Dlms.Security.IDlmsSecurityMaterial viene aggiornato autonomamente dal Wrapper.
            //Pertanto l'aggiornamento del localFrameCounter dell' ICube.XmlPdu.SecurityMaterial non serve.
            //Lo aggiorno comunque, perchè se dovessi creare un nuovo Tsm.Dlms.Security.IDlmsSecurityMaterial basandomi
            //sull' ICube.XmlPdu.SecurityMaterial lo avrei già pronto.
            incrementLocalFrameCounter();
            lastRequest = new EncodingRequestForGet(EncodingType.GetRequest, dlmsFo, attributeId);
            return afterTcpWrapper;
        }

        /// <summary>
        /// Generates bytes to send to device for a SetRequest
        /// </summary>
        /// <param name="dlmsFo"></param>
        /// <param name="attributeId"></param>
        /// <param name="objectValue"></param>
        /// <param name="sad"></param>
        /// <returns></returns>
        public override byte[] GetBytesForSetRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            byte[] beforeTcpWrapper = base.GetBytesForSetRequest(dlmsFo, attributeId, setParameters);
            ((TCP_Wrapper)wrapper).Send(beforeTcpWrapper);
            byte[] afterTcpWrapper = new byte[(((IByteArrayDevice)_device).bytesToSend.Length)];
            Array.Copy(((IByteArrayDevice)_device).bytesToSend, afterTcpWrapper, ((IByteArrayDevice)_device).bytesToSend.Length);

            //Per adesso metto qui l'incremento del localFrameCounter, ma probabilmente non va bene nel caso di ritrasmissioni
            //Attenzione!! Questo incrementa il localFrameCounter dell' ICube.XmlPdu.SecurityMaterial che è stato usato 
            //per creare il Tsm.Dlms.Security.IDlmsSecurityMaterial che è quello usato dal Wrapper.
            //Il localFrameCounter del Tsm.Dlms.Security.IDlmsSecurityMaterial viene aggiornato autonomamente dal Wrapper.
            //Pertanto l'aggiornamento del localFrameCounter dell' ICube.XmlPdu.SecurityMaterial non serve.
            //Lo aggiorno comunque, perchè se dovessi creare un nuovo Tsm.Dlms.Security.IDlmsSecurityMaterial basandomi
            //sull' ICube.XmlPdu.SecurityMaterial lo avrei già pronto.
            incrementLocalFrameCounter();
            lastRequest = new EncodingRequestForSet(EncodingType.SetRequest, dlmsFo, attributeId, setParameters);
            return afterTcpWrapper;
        }

        public override byte[] GetBytesForTimedSelectiveAccess(DlmsFullObject dlmsFo, DlmsAttributeId attributeId, DateTime selectionStart, DateTime selectionEnd)
        {
            byte[] beforeTcpWrapper = base.GetBytesForTimedSelectiveAccess(dlmsFo, attributeId, selectionStart, selectionEnd);
            ((TCP_Wrapper)wrapper).Send(beforeTcpWrapper);
            byte[] afterTcpWrapper = new byte[(((IByteArrayDevice)_device).bytesToSend.Length)];
            Array.Copy(((IByteArrayDevice)_device).bytesToSend, afterTcpWrapper, ((IByteArrayDevice)_device).bytesToSend.Length);

            //Per adesso metto qui l'incremento del localFrameCounter, ma probabilmente non va bene nel caso di ritrasmissioni
            //Attenzione!! Questo incrementa il localFrameCounter dell' ICube.XmlPdu.SecurityMaterial che è stato usato 
            //per creare il Tsm.Dlms.Security.IDlmsSecurityMaterial che è quello usato dal Wrapper.
            //Il localFrameCounter del Tsm.Dlms.Security.IDlmsSecurityMaterial viene aggiornato autonomamente dal Wrapper.
            //Pertanto l'aggiornamento del localFrameCounter dell' ICube.XmlPdu.SecurityMaterial non serve.
            //Lo aggiorno comunque, perchè se dovessi creare un nuovo Tsm.Dlms.Security.IDlmsSecurityMaterial basandomi
            //sull' ICube.XmlPdu.SecurityMaterial lo avrei già pronto.
            incrementLocalFrameCounter();
            lastRequest = new EncodingRequestForTimeSelectiveGet(EncodingType.TimeSelectiveGet, dlmsFo, attributeId, selectionStart, selectionEnd);
            return afterTcpWrapper;
        }

        public override byte[] GetBytesForRangeSelectiveAccessGetRequest(DlmsFullObject dlmsProfileFo, DlmsAttributeId profAttrId, DlmsFullObject dlmsSelectorFo, DlmsAttributeId selectorAttrId, DlmsDataParameter start, DlmsDataParameter end)
        {
            byte[] beforeTcpWrapper = base.GetBytesForRangeSelectiveAccessGetRequest(dlmsProfileFo, profAttrId, dlmsSelectorFo, selectorAttrId, start, end);
            ((TCP_Wrapper)wrapper).Send(beforeTcpWrapper);
            byte[] afterTcpWrapper = new byte[(((IByteArrayDevice)_device).bytesToSend.Length)];
            Array.Copy(((IByteArrayDevice)_device).bytesToSend, afterTcpWrapper, ((IByteArrayDevice)_device).bytesToSend.Length);

            //Per adesso metto qui l'incremento del localFrameCounter, ma probabilmente non va bene nel caso di ritrasmissioni
            //Attenzione!! Questo incrementa il localFrameCounter dell' ICube.XmlPdu.SecurityMaterial che è stato usato 
            //per creare il Tsm.Dlms.Security.IDlmsSecurityMaterial che è quello usato dal Wrapper.
            //Il localFrameCounter del Tsm.Dlms.Security.IDlmsSecurityMaterial viene aggiornato autonomamente dal Wrapper.
            //Pertanto l'aggiornamento del localFrameCounter dell' ICube.XmlPdu.SecurityMaterial non serve.
            //Lo aggiorno comunque, perchè se dovessi creare un nuovo Tsm.Dlms.Security.IDlmsSecurityMaterial basandomi
            //sull' ICube.XmlPdu.SecurityMaterial lo avrei già pronto.
            incrementLocalFrameCounter();
            lastRequest = new EncodingRequestForRangeSelectiveGet(EncodingType.RangeSelectiveGet, dlmsProfileFo, profAttrId, dlmsSelectorFo, selectorAttrId, start, end);
            return afterTcpWrapper;
        }

        public byte[] repeatLastEncoding()
        {
            byte[] encodedBytes = null;
            if (lastRequest != null)
            {
                switch (lastRequest.encodingType)
                {
                    case EncodingType.GetRequest:
                        encodedBytes = GetBytesForGetRequest(((EncodingRequestForGet)lastRequest).dlmsFo,
                            ((EncodingRequestForGet)lastRequest).attributeId);
                        break;

                    case EncodingType.SetRequest:
                        encodedBytes = NameReference.GetBytesForSetRequest(((EncodingRequestForSet)lastRequest).dlmsFo,
                            ((EncodingRequestForSet)lastRequest).attributeId,
                            ((EncodingRequestForSet)lastRequest).parametersList);
                        break;

                    case EncodingType.TimeSelectiveGet:
                        encodedBytes = GetBytesForTimedSelectiveAccess(((EncodingRequestForTimeSelectiveGet)lastRequest).dlmsFo,
                            ((EncodingRequestForTimeSelectiveGet)lastRequest).attributeId,
                            ((EncodingRequestForTimeSelectiveGet)lastRequest).selectionStart,
                            ((EncodingRequestForTimeSelectiveGet)lastRequest).selectionEnd);
                        break;

                    case EncodingType.RangeSelectiveGet:
                        encodedBytes = GetBytesForRangeSelectiveAccessGetRequest(((EncodingRequestForRangeSelectiveGet)lastRequest).dlmsProfileFo,
                            ((EncodingRequestForRangeSelectiveGet)lastRequest).profAttrId,
                            ((EncodingRequestForRangeSelectiveGet)lastRequest).dlmsSelectorFo,
                            ((EncodingRequestForRangeSelectiveGet)lastRequest).selectorAttrId,
                            ((EncodingRequestForRangeSelectiveGet)lastRequest).start,
                            ((EncodingRequestForRangeSelectiveGet)lastRequest).end);
                        break;
                }
            }
            return encodedBytes;
        }

        #endregion encoding

        #region decoding

        /// <summary>
        /// Extract content of GetRequest responce from device
        /// </summary>
        /// <param name="receivedPacket"></param>
        /// <returns> an instance of DlmsReceivedData containing received data</returns>
        public override DlmsReceivedData decodeReceivedPacket(byte[] receivedPacket)
        {
            ((IByteArrayDevice)_device).setReceivedBytes(receivedPacket);

            byte[] afterTcpWrapper;
            ((TCP_Wrapper)wrapper).Receive(out afterTcpWrapper);

            //Se la trama è troppo corta il Wrapper restituisce null.
            //Inutile tentare di decodificare il null
            if (afterTcpWrapper == null)
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} Invalid packet received: {StringByteHelper.ByteArrayToString(afterTcpWrapper)}");
                return null;
            }

            LoggerManager.Debug($"ID {_device.sHeaderLog} Received packet after TCP Wrapper: {StringByteHelper.ByteArrayToString(afterTcpWrapper)}");
            return base.decodeReceivedPacket(afterTcpWrapper);
        }

        ///// <summary>
        ///// Extract content of GetRequest responce from device
        ///// </summary>
        ///// <param name="receivedPacket"></param>
        ///// <returns> an instance of DlmsReceivedData containing received data</returns>
        //public DlmsReceivedData decodeReceivedGetResponse(byte[] receivedPacket)
        //{
        //    return decodeReceivedPacket(receivedPacket);
        //}
        #endregion decoding

        #region implementazione interfaccia IPacketIdentifier

        public NewSessionManagement CanStartNewSession(byte[] packet)
        {
            return NewSessionManagement.StartNewSessionIfNotPresent;
        }

        public string GetPacketIdtlt(byte[] packet)
        {
            byte[] Syst = identifier.GetIdentificationPacket(packet).Indirizzo;
            return StringByteHelper.ByteArrayToString(Syst);
        }

        public bool IsFormallyCorrect(byte[] packet)
        {
            MacAddress mac = identifier.GetIdentificationPacket(packet);
            if (mac == null)
                return false;

            return mac.Indirizzo != null;
        }

        #endregion implementazione interfaccia IPacketIdentifier

        #region localframeCounter
        //online_frame_counter è una property del DlmsBaseProtocol. Ne ho fatto un override nel
        //DlmsTnvBasedProtocol.
        //Nell'override ne ho inibito la set ed ho fatto in modo che la get restituisca il frame
        //counter usato dal wrapper. Pertanto non ha senso aggiornarla.
        //Potrei anche mettere a chiamata ad updateLocalFrameCounter nella set della property 
        //online_frame_counter, in questo modo la gestione del frame counter sul wrapper sarebbe
        //trasparente, ma non lo faccio perchè la updateLocalFrameCounter non si limita ad aggiornare
        //il localFrameCounter sul wrapper, ma crea un nuovo securityMaterial con il nuovo 
        //localFrameCounter, quindi vorrei che fosse chiamata solo quando è veramente necesserio,
        //ossia solo alla ricezione di una CF21.

        ////    //online_frame_counter = sm.localFrameCounter;

        //Attenzione!! Secondo quanto detto da Tommaso il Wrapper non incrementa il localFrameCounter
        //Quando è usato per la codifica dei pacchetti, pertanto resta al chiamante l'onere di incrementare
        //il localFrameCounter. Purtroppo però il Wrapper usa un oggetto SecurityMaterial che implementa
        //l'interfaccia Tsm.Dlms.Security.IDlmsSecurityMaterial ed in questo oggetto il campo localFrameCounter
        //é readOnly, pertanto dobbiamo istanziare un nuovo SecurityMaterial ad ogni pacchetto.
        //Questo può tornare comodo nel caso di comunicazioni asincrone.
        private void incrementLocalFrameCounter()
        {
            updateLocalFrameCounter(sm.localFrameCounter + 1);
        }

        //Attenzione!! Il metodo updateLocalFrameCounter è chiamato dal metodo incrementLocalFrameCounter
        //Ma è chiamato anche quando si deve aggiornare il localFrameCounter in seguito alla ricezione di una CF21
        //Per questo motivo preferisco aggiornare sm.localFrameCounter dentro updateLocalFrameCounter e non
        //aggiornarlo dentro incrementLocalFrameCounter. In realtà sm.localFrameCounter è usato solo quando
        //si crea il Tsm.Dlms.Security.IDlmsSecurityMaterial, quindi non è indispensabile tenerlo aggiornato
        //anche se preferisco omunque farlo.
        public void updateLocalFrameCounter(uint localFrameCounter)
        {
            //Attenzione!! Aggiornare il localFrameCounter dell' ICube.XmlPdu.SecurityMaterial non serve.
            //E' necessario aggiornare il localFrameCounter del Tsm.Dlms.Security.IDlmsSecurityMaterial.
            //Aggiorno comunque anche il localFrameCounter dell' ICube.XmlPdu.SecurityMaterial.
            sm.localFrameCounter = localFrameCounter;

            //online_frame_counter è una property del DlmsBaseProtocol. Ne ho fatto un override nel
            //DlmsTnvBasedProtocol.
            //Nell'override ne ho inibito la set ed ho fatto in modo che la get restituisca il frame
            //counter usato dal wrapper. Pertanto non ha senso aggiornarla.
            //Potrei anche mettere a chiamata ad updateLocalFrameCounter nella set della property 
            //online_frame_counter, in questo modo la gestione del frame counter sul wrapper sarebbe
            //trasparente, ma non lo faccio perchè la updateLocalFrameCounter non si limita ad aggiornare
            //il localFrameCounter sul wrapper, ma crea un nuovo securityMaterial con il nuovo 
            //localFrameCounter.

            //online_frame_counter = sm.localFrameCounter;

            NameReference.UpdateLocalFrameCounter(localFrameCounter);
        }
        #endregion localframeCounter
    }

    public class EncodingRequest
    {
        public readonly EncodingType encodingType;

        public EncodingRequest(EncodingType encodingType)
        {
            this.encodingType = encodingType;
        }
    }

    public class EncodingRequestForGet : EncodingRequest
    {
        public readonly DlmsFullObject dlmsFo;
        public readonly DlmsAttributeId attributeId;

        public EncodingRequestForGet(EncodingType encodingType, DlmsFullObject dlmsFo, DlmsAttributeId attributeId) : base(encodingType)
        {
            this.dlmsFo = dlmsFo;
            this.attributeId = attributeId;
        }
    }

    public class EncodingRequestForSet : EncodingRequestForGet
    {
        public List<DlmsDataParameter> parametersList;

        public EncodingRequestForSet(EncodingType encodingType, DlmsFullObject dlmsFo, DlmsAttributeId attributeId, List<DlmsDataParameter> parametersList) : base(encodingType, dlmsFo, attributeId)
        {
            this.parametersList = parametersList;
        }
    }

    public class EncodingRequestForTimeSelectiveGet : EncodingRequest
    {
        public DlmsFullObject dlmsFo;
        public DlmsAttributeId attributeId;
        public DateTime selectionStart;
        public DateTime selectionEnd;

        public EncodingRequestForTimeSelectiveGet(EncodingType encodingType, DlmsFullObject dlmsFo, DlmsAttributeId attributeId, DateTime selectionStart, DateTime selectionEnd) : base(encodingType)
        {
            this.dlmsFo = dlmsFo;
            this.attributeId = attributeId;
            this.selectionStart = selectionStart;
            this.selectionEnd = selectionEnd;
        }
    }

    public class EncodingRequestForRangeSelectiveGet : EncodingRequest
    {
        public DlmsFullObject dlmsProfileFo;
        public DlmsAttributeId profAttrId;
        public DlmsFullObject dlmsSelectorFo;
        public DlmsAttributeId selectorAttrId;
        public DlmsDataParameter start;
        public DlmsDataParameter end;

        public EncodingRequestForRangeSelectiveGet(EncodingType encodingType, DlmsFullObject dlmsProfileFo, DlmsAttributeId profAttrId,
            DlmsFullObject dlmsSelectorFo, DlmsAttributeId selectorAttrId, DlmsDataParameter start, DlmsDataParameter end) : base(encodingType)
        {
            this.dlmsProfileFo = dlmsProfileFo;
            this.profAttrId = profAttrId;
            this.dlmsSelectorFo = dlmsSelectorFo;
            this.selectorAttrId = selectorAttrId;
            this.start = start;
            this.end = end;
        }
    }

    public enum EncodingType
    {
        GetRequest,
        SetRequest,
        TimeSelectiveGet,
        RangeSelectiveGet,
    }
}
