using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFHistoryStruct : NBIoTSFStruct
    {
        protected NBIoTSFRecords records;

        public byte start;
        public byte end;

        #region per l'invio

        public NBIoTSFHistoryStruct(byte[] completePacket) : base(completePacket)
        {
            records = new NBIoTSFRecords(completePacket, 0);
        }

        protected override void writeOnStream()
        {
            structMs.WriteByte(start);
            structMs.WriteByte(end);
        }
        #endregion

        public NBIoTSFHistoryStruct(NBIoTSFObjId dataID) : base(dataID)
        {
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            throw new NotImplementedException();
        }
    }
}
