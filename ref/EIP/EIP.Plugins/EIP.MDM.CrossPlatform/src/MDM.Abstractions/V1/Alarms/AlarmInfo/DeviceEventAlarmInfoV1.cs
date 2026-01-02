using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms.AlarmInfo
{
    [ExcludeFromCodeCoverage]
    public class DeviceEventAlarmInfoV1
    {
        public string RawCode { get; set; }

        public string RawDescription { get; set; }

        public TrnEnum<MdmDeviceEventTiming> Timing { get; set; }

        public TrnEnum<MdmDeviceEventQueue> Queue { get; set; }

        public ulong? ProgressiveValue { get; set; }

        public string DeviceEventId { get; set; }
    }
}