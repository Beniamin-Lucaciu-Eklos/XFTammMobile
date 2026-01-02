using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class AlarmInProgressTimingInfoV1 : AlarmInProgressReferenceV1
    {
        public DateTime? ManualResolution { get; set; }

        public DateTime? LastOccurrence { get; set; }

        public int AlarmCounter { get; set; }

        public DateTime? CounterDate { get; set; }
    }
}
