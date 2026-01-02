using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderExternalBaseContentV1
    {
        public TammMobileWorkOrderV1 WorkForceOrder { get; set; }

        public bool? WorkForceDataHasKeys { get; set; }
    }
}
