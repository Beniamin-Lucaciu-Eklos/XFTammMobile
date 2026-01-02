using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFSingleByteStruct : NBIoTSFStruct
    {
        public byte byteValue;

        #region per l'invio
        public NBIoTSFSingleByteStruct(NBIoTSFObjId dataID) : base(dataID)
        {
        }

        protected override void writeOnStream()
        {
            structMs.WriteByte(byteValue);
        }

        #endregion

        #region per la ricezione

        public NBIoTSFSingleByteStruct(byte[] completePacket) : base(completePacket)
        {
            byteValue = completePacket[NBIoTSFGeneralPacket.dataStartIndex];
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
        #endregion

    }
}
