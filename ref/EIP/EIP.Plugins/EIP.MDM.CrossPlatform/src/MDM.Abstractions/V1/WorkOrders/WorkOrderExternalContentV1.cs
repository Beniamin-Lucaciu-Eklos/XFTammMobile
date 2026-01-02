using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderExternalContentV1 : WorkOrderExternalBaseContentV1
    {
        public DateTime? FinalizeReceivedDate { get; set; }

        public WorkOrderFinalizeActionContentV1 Finalize { get; set; }

        public WorkOrderRequestV1 Request { get; set; }

        public UnplannedWorkOrderRequestV1 UnplannedRequest { get; set; }

        public WorkOrderUpdateStatusActionContentV1 Cancellation { get; set; }
    }
}
