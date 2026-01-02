using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms.AlarmInfo
{
    [ExcludeFromCodeCoverage]
    public class NegativeConsumptionAlarmInfoV1
    {
        public DateTime PreviousTotalizerTimestamp { get; set; }

        public double PreviousTotalizerValue { get; set; }

        public DateTime NextTotalizerTimestamp { get; set; }

        public double NextTotalizerValue { get; set; }
    }
}