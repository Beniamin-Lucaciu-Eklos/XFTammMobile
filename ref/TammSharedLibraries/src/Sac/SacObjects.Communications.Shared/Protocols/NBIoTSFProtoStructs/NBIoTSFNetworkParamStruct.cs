using SharedDataStore;
using System;
using System.Net;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFNetworkParamStruct : NBIoTSFStruct
    {
        public IPAddress ipAddr;
        public ushort port;

        #region per l'invio
        public NBIoTSFNetworkParamStruct(NBIoTSFObjId dataID) : base(dataID)
        {
        }

        protected override void writeOnStream()
        {
            byte[] tmpByteArray = ipAddr.GetAddressBytes();
            structMs.Write(tmpByteArray, 0, tmpByteArray.Length);

            //tmpByteArray = BitConverter.GetBytes(UintHelper.SwapUshort(port));
            tmpByteArray = BitConverter.GetBytes(port);
            structMs.Write(tmpByteArray, 0, tmpByteArray.Length);
        }

        #endregion

        public override bool ExtractData(IStrategyResult sr)
        {
            throw new NotImplementedException();
        }
    }
}
