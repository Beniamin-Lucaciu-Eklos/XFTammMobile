using System;
using System.Collections.Generic;
using SACObjects.Communications;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Protocols
{

    public class DlmsTnvProtocol : DlmsBaseProtocol
    {
        protected DlmsNameReferenceTnv NameReference;

        //online_frame_counter è una property del DlmsBaseProtocol. Ne ho fatto qui un override.
        //Nell'override ne ho inibito la set ed ho fatto in modo che la get restituisca il frame
        //counter usato dal wrapper. Pertanto non ha senso aggiornarla.
        //Potrei anche mettere a chiamata ad updateLocalFrameCounter nella set della property 
        //online_frame_counter, in questo modo la gestione del frame counter sul wrapper sarebbe
        //trasparente, ma non lo faccio perchè la updateLocalFrameCounter non si limita ad aggiornare
        //il localFrameCounter sul wrapper, ma crea un nuovo securityMaterial con il nuovo 
        //localFrameCounter, quindi vorrei che fosse chiamata solo quando è veramente necesserio,
        //ossia solo alla ricezione di una CF21.
        public override uint? online_frame_counter
        {
            get { return NameReference.DlmsDecoder.GetLocalFrameCounter(); }
            protected set { throw new InvalidOperationException(); }
        }


        public DlmsTnvProtocol(IBaseDevice device, WrapperConnector wc, DlmsNameReferenceTnv nr) : base(device, wc)
        {
            NameReference = nr;
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            throw new NotImplementedException();
        }

        //protected override SetupSecurityMaterial(ProfileEntry Profile, CipheringType Ciphering, uint Counter, byte[] LocalSysT, byte[] RemoteSysT)
        //{
        //    base.SetupSecurityMaterial(Profile, Ciphering, Counter, LocalSysT, RemoteSysT);
        //}


        #region encoding

        //public virtual byte[] GetBytesForAssociationRequest()
        //{
        //    return NameReference.GetBytesForAssociationRequest();
        //}

        /// <summary>
        /// Generates bytes to send to device for a GetRequest
        /// </summary>
        /// <param name="dlmsfo"></param>
        /// <param name="attributeId"></param>
        /// <returns></returns>
        public virtual byte[] GetBytesForGetRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId)
        {
            return NameReference.GetBytesForGetRequest(dlmsFo, attributeId);
        }

        /// <summary>
        /// Generates bytes to send to device for a SetRequest
        /// </summary>
        /// <param name="dlmsFo"></param>
        /// <param name="attributeId"></param>
        /// <param name="objectValue"></param>
        /// <param name="sad"></param>
        /// <returns></returns>
        public virtual byte[] GetBytesForSetRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            return NameReference.GetBytesForSetRequest(dlmsFo, attributeId, setParameters);
        }

        public virtual byte[] GetBytesForActionRequest(DlmsFullObject dlmsFo, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            return NameReference.GetBytesForActionRequest(dlmsFo, methodId, methodParameters);
        }

        public virtual byte[] GetBytesForTimedSelectiveAccess(DlmsFullObject dlmsFo, DlmsAttributeId attributeId, DateTime selectionStart, DateTime selectionEnd)
        {
            return NameReference.GetBytesForTimedSelectiveAccessRequest(dlmsFo, attributeId, selectionStart, selectionEnd);
        }

        public virtual byte[] GetBytesForRangeSelectiveAccessGetRequest(DlmsFullObject dlmsProfileFo, DlmsAttributeId profAttrId, DlmsFullObject dlmsSelectorFo, DlmsAttributeId selectorAttrId, DlmsDataParameter start, DlmsDataParameter end)
        {
            return NameReference.GetBytesForRangeSelectiveAccessRequest(dlmsProfileFo, profAttrId, dlmsSelectorFo, selectorAttrId, start, end);
        }

        public virtual byte[] GetBytesForIndexedSelectiveAccessGetRequest(DlmsFullObject dlmsProfileFo, DlmsAttributeId attrId, /*DlmsFullObject dlmsSelectorFo, DlmsAttributeId selectorAttrId,*/ DlmsDataParameter start, DlmsDataParameter end)
        {
            return NameReference.GetBytesForIndexedSelectiveAccessRequest(dlmsProfileFo, attrId, /*dlmsSelectorFo, selectorAttrId,*/ start, end);
        }

        #endregion encoding

        #region decoding

        //Il metodo virtuale mi piace poco. C'è un modo migliore?

        /// <summary>
        /// Extract content of GetRequest responce from device
        /// </summary>
        /// <param name="receivedPacket"></param>
        /// <returns> DlmsReceivedData </returns>
        public virtual DlmsReceivedData decodeReceivedPacket(byte[] receivedPacket)
        {
            DlmsReceivedData dlmsReceivedData = NameReference.DlmsDecoder.DecodeReceivedPacket(receivedPacket, RemoteID);
            return dlmsReceivedData;
        }

        #endregion decoding
    }
}
