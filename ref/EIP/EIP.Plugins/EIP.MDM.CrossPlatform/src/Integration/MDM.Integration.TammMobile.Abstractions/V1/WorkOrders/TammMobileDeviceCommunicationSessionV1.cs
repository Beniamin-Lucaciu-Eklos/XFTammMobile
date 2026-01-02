using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileDeviceCommunicationSessionV1
    {
        public List<TammMobileDeviceCommunicationV1> DeviceCommunications { get; set; }
        public TammMobileDeviceProtocolKind Protocol { get; set; }
    }
}
