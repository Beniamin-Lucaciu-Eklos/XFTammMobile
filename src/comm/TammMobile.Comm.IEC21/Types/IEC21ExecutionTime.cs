using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Types
{
    public class IEC21ExecutionTime
    {
        public TimeSpan? ExecutionTime { get; private set; }

        public IEC21ExecutionTime(string shortTime)
        {
            if (!shortTime.IsNullOrEmpty() && shortTime.Length >= 4)
                Initialize(shortTime.Substring(0, 2), shortTime.Substring(2, 2));
            else
                Initialize(null, null);
        }

        public IEC21ExecutionTime(TimeSpan? executionTime)
        {
            ExecutionTime = executionTime;
        }

        public IEC21ExecutionTime()
        {
        }

        public void Initialize(String hh, String mm)
        {
            var hours = hh.TryParseAsInt();

            var minutes = mm.TryParseAsInt();

            if (hours is not null && minutes is not null)
                ExecutionTime = new TimeSpan(hours.Value, minutes.Value, 0);
        }

        public void InitializeValidExecutionTime(String pushFormat)
        {

            String v1 = null;
            String v2 = null;

            if (pushFormat != null && pushFormat.Length == 16 && "FFFFFFFF".Equals(pushFormat.Substring(0, 8)))
            {
                v1 = pushFormat.Substring(10, 2);
                v2 = pushFormat.Substring(12, 2);
            }

            Initialize(v1, v2);

        }

        public bool IsValid()
        {
            return ExecutionTime is not null;
        }

        public String GetFormatedExecutionTime()
        {
            return IsValid() ? "FFFFFFFFFF" + ExecutionTime.TryPackTimeHHmm() + "00" : "0000000000000000";
        }
    }
}
