using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms.AlarmInfo
{
    [ExcludeFromCodeCoverage]
    public class OverflowFromTraceAlarmInfoV1
    {
        public uint MaximumFlow { get; set; }

        public uint RecordedFlow { get; set; }
    }
}