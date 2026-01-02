using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFSingleUshortStruct : NBIoTSFStruct
    {
        public ushort ushortValue;

        #region per l'invio
        public NBIoTSFSingleUshortStruct(NBIoTSFObjId dataID) : base(dataID)
        {
        }

        protected override void writeOnStream()
        {
            byte[] tmpBytes = BitConverter.GetBytes(ushortValue);
            structMs.Write(tmpBytes, 0, tmpBytes.Length);
        }

        #endregion

        #region per la ricezione

        public NBIoTSFSingleUshortStruct(byte[] completePacket) : base(completePacket)
        {
            ushortValue = BitConverter.ToUInt16(completePacket, (int)NBIoTSFGeneralPacket.dataStartIndex);
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
        #endregion

    }
}
