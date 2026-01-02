using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.General
{
    public class DLMSPM1ExecutionTime
    {
        private const byte NotSpecifiedValue = 0xFF;

        public static DLMSPM1ExecutionTime CreateForDisabledUsingLastJudgmentDate()
        {
            byte[] byDate = BuildLastJudgmentDate();
            byte[] byTime = new List<byte>() { DLMSDateTime.LastJudgmentValueForDmhMs, DLMSDateTime.LastJudgmentValueForDmhMs, DLMSDateTime.LastJudgmentValueForDmhMs, DLMSDateTime.MandatoryHundredths }.ToArray();
            DLMSPM1ExecutionTime executionTime = new DLMSPM1ExecutionTime(byDate, byTime);
            return executionTime;
        }

        public static DLMSPM1ExecutionTime CreateForDisabledUniTS()
        {
            byte[] byDate = BuildNotSpecifiedDate();
            byte[] byTime = BuildNotSpecifiedTime();
            DLMSPM1ExecutionTime executionTime = new DLMSPM1ExecutionTime(byDate, byTime);
            return executionTime;
        }

        public static DLMSPM1ExecutionTime CreateForEveryDay(TimeSpan ts)
        {
            return CreateForEveryDay(DateTime.Today.Add(ts));
        }

        public static DLMSPM1ExecutionTime CreateForEveryDay(DateTime dt)
        {
            byte[] byDate = BuildNotSpecifiedDate();
            byte[] byTime = new List<byte>() { (byte)dt.Hour, (byte)dt.Minute, (byte)dt.Second, DLMSDateTime.MandatoryHundredths }.ToArray();
            DLMSPM1ExecutionTime executionTime = new DLMSPM1ExecutionTime(byDate, byTime);
            return executionTime;
        }

        public DLMSPM1ExecutionTime(byte[] date, byte[] time)
        {
            BytesDate = date;
            BytesTime = time;

            DlmsTime dlmsTime = new DlmsTime(time);

            uint year = BytesDate.GetUInt16(0);
            if (year == DLMSDateTime.LastJudgmentYear || year == 0 || dlmsTime.Value.Hour == DlmsDateTimeConstants.Hour_NotSpecified || dlmsTime.Value.Minute == DlmsDateTimeConstants.Minute_NotSpecified)
            {
                this.Value = null;
            }
            else
            {
                this.Value = DateTime.Now.Date.Add(new TimeSpan(BytesTime[0], BytesTime[1], BytesTime[2]));
            }
        }

        public DlmsData GetTypedValue()
        {
            DlmsData typedDate = BytesDate.ToOctetString();
            DlmsData typedTime = BytesTime.ToOctetString();
            DlmsData typedStructure = new DlmsStruct(new DlmsData[] { typedTime, typedDate });
            return typedStructure;
        }

        public byte[] BytesDate { get; protected set; }
        public byte[] BytesTime { get; protected set; }

        public DateTime? Value { get; protected set; }

        private static byte[] BuildNotSpecifiedDate()
        {
            byte year_highbyte = NotSpecifiedValue;
            byte year_lowbyte = NotSpecifiedValue;
            byte month = NotSpecifiedValue;
            byte dayOfMonth = NotSpecifiedValue;
            byte dayOfWeek = NotSpecifiedValue;

            byte[] anyDate = new byte[] { year_highbyte, year_lowbyte, month, dayOfMonth, dayOfWeek };
            return anyDate;
        }

        private static byte[] BuildNotSpecifiedTime()
        {
            byte[] anyTime = new List<byte>() { NotSpecifiedValue, NotSpecifiedValue, NotSpecifiedValue, NotSpecifiedValue }.ToArray();
            return anyTime;
        }

        private static byte[] BuildLastJudgmentDate()
        {
            List<byte> bytesDate = new List<byte>();

            bytesDate.Append(DLMSDateTime.LastJudgmentYear);
            bytesDate.Add(DLMSDateTime.LastJudgmentValueForDmhMs);
            bytesDate.Add(DLMSDateTime.LastJudgmentValueForDmhMs);
            bytesDate.Add(NotSpecifiedValue);

            return bytesDate.ToArray();
        }

        public override string ToString()
        {
            return string.Format("Date:{0}, Time:{1}", BytesDate.ValueToString(), BytesTime.ValueToString());
        }
    }
}
