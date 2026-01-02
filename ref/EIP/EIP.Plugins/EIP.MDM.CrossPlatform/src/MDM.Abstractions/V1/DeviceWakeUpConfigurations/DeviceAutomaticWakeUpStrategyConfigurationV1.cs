using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceWakeUpConfigurations
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceAutomaticWakeUpStrategyConfigurationV1
    {
        public uint? RandomisationInterval { get; set; }
        public MdmDeviceRecoveringDataKind? RecoveringDataKind { get; set; }
        public List<DeviceWakeUpSchedulerV1> Scheduling { get; set; }
    }
}
