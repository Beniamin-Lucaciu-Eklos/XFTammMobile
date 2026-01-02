using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceWakeUpConfigurations;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [ExcludeFromCodeCoverage]
    public class InternalDailyDeviceCommunicationsComputationInfoV1
    {
        public bool? IsDefaultConfiguration { get; set; }
        public DeviceWakeUpConfigurationV1 Configuration { get; set; }
        public List<List<ExpectedDeviceCommunicationInfoV1>> ExpectedCommunicationInfos { get; set; }
        public bool? IsValveOpened { get; set; }
        public bool? IsOrphanStatus { get; set; }
        public bool? IsDeviceInstalled { get; set; } 
    }
}
