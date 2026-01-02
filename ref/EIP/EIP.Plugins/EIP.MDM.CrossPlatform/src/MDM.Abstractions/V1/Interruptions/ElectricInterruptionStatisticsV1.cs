using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions
{
    [ExcludeFromCodeCoverage]
    public class ElectricInterruptionStatisticsV1
    {
        public long? TransientVoltageInterruptionsSecs { get; set; }
        public long? ShortVoltageInterruptionsSecs { get; set; }
        public long? LongVoltageInterruptionsSecs { get; set; }
        public int? TransientVoltageInterruptionsCount { get; set; }
        public int? ShortVoltageInterruptionsCount { get; set; }
        public int? LongVoltageInterruptionsCount { get; set; }
    }
}
