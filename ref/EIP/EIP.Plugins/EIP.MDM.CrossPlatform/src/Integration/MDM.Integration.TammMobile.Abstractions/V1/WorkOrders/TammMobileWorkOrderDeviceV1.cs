using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileWorkOrderDeviceV1 : TammMobileDeviceV1
    {
        public TammMobileDeviceSecurityKeysV1 SecurityKeys { get; set; }
    }
}