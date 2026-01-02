using System.Collections.Generic;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.General.Metersit
{
    public class DLMSPushSchedulerExecutionTimeMetersit : DLMSPushSchedulerExecutionTime
    {
        private static readonly byte[] DateUnspecifiedNBIoT = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00 };
        private static readonly byte[] TimeUnspecifiedNBIoT = new byte[] { 0x00, 0x00, 0x00, 0x00 };

        protected override byte[] DateUnspecified => DateUnspecifiedNBIoT;

        protected override byte[] TimeUnspecified => TimeUnspecifiedNBIoT;

        public DLMSPushSchedulerExecutionTimeMetersit(PushSchedulerExecutionTime et)
            : base(et)
        {
        }

        public DLMSPushSchedulerExecutionTimeMetersit(byte[] date, byte[] time)
            : base(date, time)
        {
        }

        private static DlmsStruct GetUnspecifiedValue()
        {
            DlmsOctetString typedDate = new DlmsOctetString(DateUnspecifiedNBIoT);
            DlmsOctetString typedTime = new DlmsOctetString(TimeUnspecifiedNBIoT);
            DlmsStruct typedStructure = new DlmsStruct(typedTime, typedDate);

            return typedStructure;
        }

        public static List<DlmsData> EnsureFourElements(List<DlmsData> src)
        {
            int size = src.Count;
            if (size < 4)
            {
                for (int i = size + 1; i <= 4; i++)
                    src.Add(GetUnspecifiedValue());
            }

            return src;
        }
    }
}
