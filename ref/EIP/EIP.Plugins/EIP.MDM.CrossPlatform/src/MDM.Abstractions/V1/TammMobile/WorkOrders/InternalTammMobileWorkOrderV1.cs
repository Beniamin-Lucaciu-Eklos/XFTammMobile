using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class InternalTammMobileWorkOrderV1
    {
        public TammMobileWorkOrderV1 WorkOrder { get; set; }
        public bool? HasKeys { get; set; }

        public DeviceSecurityKeysSearchOutcomeV1 KeysSearchOutcome { get; set; }
    }
}