using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms.AlarmInfo
{
    [ExcludeFromCodeCoverage]
    public class DeviceCommunicationsStabilityAlarmInfoV1
    {
        public uint MissingCommunicationsCount { get; set; }

        public uint FailedCommunicationsCount { get; set; }
    }
}