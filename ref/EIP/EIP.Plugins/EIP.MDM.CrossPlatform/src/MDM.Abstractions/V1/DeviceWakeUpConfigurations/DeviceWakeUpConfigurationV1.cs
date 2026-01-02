using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceWakeUpConfigurations
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceWakeUpConfigurationV1
    {
        public MdmDeviceAutomaticWakeUpStrategyKind? AutomaticStrategyKind { get; set; }
        public List<DeviceAutomaticWakeUpStrategyConfigurationV1> AutomaticStrategyConfigurations { get; set; }
    }
}
