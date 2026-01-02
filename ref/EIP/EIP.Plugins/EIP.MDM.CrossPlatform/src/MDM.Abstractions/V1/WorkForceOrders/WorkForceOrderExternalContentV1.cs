using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkForceOrderExternalContentV1 : WorkOrderExternalBaseContentV1
    {
        public WorkForceOrderRequestV1 Request { get; set; }

        public WorkForceOrderFinalizeActionContentV1 Finalize { get; set; }
    }
}
