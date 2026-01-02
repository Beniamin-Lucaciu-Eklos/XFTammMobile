using System.Collections.Generic;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.General.Samgas
{
    public class DLMSPushSchedulerExecutionTimeSamgas : DLMSPushSchedulerExecutionTime
    {
        public DLMSPushSchedulerExecutionTimeSamgas(PushSchedulerExecutionTime et)
            : base(et)
        {
        }

        public DLMSPushSchedulerExecutionTimeSamgas(byte[] date, byte[] time)
            : base(date, time)
        {
        }

        public DlmsStruct GetFiorentiniFwTypedValue()
        {
            if (Value is not null && Value.IsValid())
            {
                return base.GetTypedValue();
            }
            else
            {
                byte[] byDate = BuildNotSpecifiedDate();
                byte[] byTime = BuildNotSpecifiedTime();
                DlmsData typedDate = byDate.ToOctetString();
                DlmsData typedTime = byTime.ToOctetString();
                DlmsStruct typedStructure = new DlmsStruct(typedTime, typedDate);

                return typedStructure;
            }
        }

        private byte[] BuildNotSpecifiedDate()
        {
            byte year_highbyte = NotSpecifiedValue;
            byte year_lowbyte = NotSpecifiedValue;
            byte month = NotSpecifiedValue;
            byte dayOfMonth = NotSpecifiedValue;
            byte dayOfWeek = NotSpecifiedValue;

            byte[] anyDate = new byte[] { year_highbyte, year_lowbyte, month, dayOfMonth, dayOfWeek };
            return anyDate;
        }

        private byte[] BuildNotSpecifiedTime()
        {
            byte[] anyTime = new List<byte>() { NotSpecifiedValue, NotSpecifiedValue, NotSpecifiedValue, NotSpecifiedValue }.ToArray();
            return anyTime;
        }
    }
}