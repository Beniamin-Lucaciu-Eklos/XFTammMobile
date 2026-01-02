using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceWakeUpConfigurations
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceWakeUpSchedulerV1
    {
        public TimeSpan? WakeUpTime { get; set; }
        public MdmDeviceWakeUpSchedulerFrequency? Frequency { get; set; }
        public uint? DayOfTheMonth { get; set; }
        public DayOfWeek? DayOfTheWeek { get; set; }
        public uint? StartDay { get; set; }
        public uint? DaysInterval { get; set; }
    }
}
