using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFAckStruct : NBIoTSFStruct
    {
        public NBIoTSFAckStruct(byte[] completePacket) : base(completePacket) { }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }

        protected override void writeOnStream()
        {
        }
    }
}
