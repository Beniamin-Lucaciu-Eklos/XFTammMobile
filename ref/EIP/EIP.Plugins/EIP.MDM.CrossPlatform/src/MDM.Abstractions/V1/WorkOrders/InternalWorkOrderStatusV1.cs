using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class InternalWorkOrderStatusInfoV1
    {
        public string Id { get; set; }

        public MdmWorkOrderStatus Status { get; set; }

        public MdmWorkOrderMacroPhaseStatus RequestStatus { get; set; }

        public MdmWorkOrderMacroPhaseStatus ExecutionStatus { get; set; }

        public MdmWorkOrderMacroPhaseStatus CommunicationStatus { get; set; }

        public WorkOrderFailureInfoV1 FailureInfo { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime? LastEditingDate { get; set; }

        public string LastEditingOperator { get; set; }
    }
}
