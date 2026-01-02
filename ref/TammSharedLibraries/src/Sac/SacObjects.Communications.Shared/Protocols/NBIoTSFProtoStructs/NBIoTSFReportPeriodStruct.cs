using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFReportPeriodStruct : NBIoTSFStruct
    {
        public DateTime dataStart;
        private uint dataStartSeconds;
        public ushort period;
        public ushort timeout;
        public byte retries;


        #region per l'invio

        public NBIoTSFReportPeriodStruct() : base(NBIoTSFObjId.ReportPeriod)
        {
        }

        protected override void writeOnStream()
        {
            dataStartSeconds = EpochLibrary.Unix.FromDateTime(dataStart);
            byte[] tmpByteArray = BitConverter.GetBytes(dataStartSeconds);
            structMs.Write(tmpByteArray, 0, tmpByteArray.Length);

            tmpByteArray = BitConverter.GetBytes(period);
            structMs.Write(tmpByteArray, 0, tmpByteArray.Length);

            tmpByteArray = BitConverter.GetBytes(timeout);
            structMs.Write(tmpByteArray, 0, tmpByteArray.Length);

            structMs.WriteByte(retries);
        }

        #endregion


        #region per la ricezione

        public NBIoTSFReportPeriodStruct(byte[] completePacket) : base(completePacket)
        {
            int index = (int)NBIoTSFGeneralPacket.dataStartIndex;
            dataStartSeconds = BitConverter.ToUInt32(completePacket, index);

            dataStart = EpochLibrary.Unix.ToDateTime(dataStartSeconds);
            index += 4;

            period = BitConverter.ToUInt16(completePacket, index);
            index += 2;

            timeout = BitConverter.ToUInt16(completePacket, index);
            index += 2;

            retries = completePacket[index++];
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
        #endregion
    }
}
