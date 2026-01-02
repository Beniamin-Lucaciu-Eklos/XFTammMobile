using System;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.General.MeterItalia
{
    public class DLMSPushSchedulerExecutionTimeForMeterItalia169
    {
        protected static readonly byte[] ActiveDate = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xDB };

        protected static readonly byte[] InactiveDate = new byte[] { 0x0, 0x0, 0x0, 0x0, 0x0 };

        protected static readonly byte[] InactiveTime = new byte[] { 0x00, 0x00, 0x00, 0x00 };

        public PushSchedulerExecutionTime Value { get; protected set; }

        public DLMSPushSchedulerExecutionTimeForMeterItalia169(TimeSpan? awakeningTime)
        {
            Value = new PushSchedulerExecutionTime
            {
                AwakeningTime = awakeningTime
            };
        }

        public DlmsStruct GetTypedValue()
        {
            DlmsData typedTime = GetTsmTime();

            DlmsData typedDate = GetTsmDate();

            DlmsStruct typedStructure = new DlmsStruct(typedTime, typedDate);

            return typedStructure;
        }

        private DlmsOctetString GetTsmTime()
        {
            if (Value.AwakeningTime is null)
                return new DlmsOctetString(InactiveTime);

            else
                return new DlmsOctetString((byte)Value.AwakeningTime.Value.Hours, (byte)Value.AwakeningTime.Value.Minutes, 0, 0);
        }

        private DlmsOctetString GetTsmDate()
        {
            if (Value.AwakeningTime is null)
                return new DlmsOctetString(InactiveDate);
            else
                return new DlmsOctetString(ActiveDate);
        }
    }
}
