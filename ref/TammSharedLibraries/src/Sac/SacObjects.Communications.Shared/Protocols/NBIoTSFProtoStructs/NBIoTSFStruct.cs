using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public abstract class NBIoTSFStruct
    {
        public ushort usStructID = 0;
        public NBIoTSFObjId structID = NBIoTSFObjId.NullStruct;
        public NBIoTSFControlCode controlCode = NBIoTSFControlCode.Null;
        public byte byteControlCode = 0;
        protected MemoryStream structMs;

        protected NBIoTSFStruct(NBIoTSFObjId structID)
        {
            this.structID = structID;
            usStructID = (ushort)structID; 
            structMs = new MemoryStream();
        }

        protected NBIoTSFStruct(byte[] completePacket)
        {
            usStructID = (ushort)Abstractions.SharedHelpers.UintHelper.ByteArrToUInt(completePacket, 11, 2);
            if (Enum.IsDefined(typeof(NBIoTSFObjId), usStructID))
            {
                structID = (NBIoTSFObjId)usStructID;
            }

            byteControlCode = completePacket[9];
            if (Enum.IsDefined(typeof(NBIoTSFControlCode), byteControlCode))
            {
                controlCode = (NBIoTSFControlCode)byteControlCode;
            }
        }

        public abstract bool ExtractData(IStrategyResult sr);

        protected abstract void writeOnStream();


        public virtual byte[] toByteArray()
        {
            //Non posso chiamarlo nel costruttore perchè la struct potrebbe non essere completa
            //ed il metodo potrebbe non essere implementato.
            writeOnStream();  
            return structMs.ToArray();
        }
    }
}
