using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    [ExcludeFromCodeCoverage]
    public class InternalWorkForceOrderStatusInfoV1
    {
        public string Id { get; set; }
        public MdmWorkForceOrderStatus Status { get; set; }
        public WorkOrderFailureInfoV1 FailureInfo { get; set; }
        public MdmWorkForceOrderPhaseResult? WorkForceResult { get; set; }
        public MdmWorkForceOrderPhaseResult? HesCommunicationResult { get; set; }
        public DateTime? HandheldDownloadDate { get; set; }
        public DateTime? WorkForceOutcomeDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string WorkForceOperatorNote { get; set; }
        public string OperatorDescription { get; set; }
        public DateTime? HesCommunicationRequestDate { get; set; }
        public DateTime? HesCommunicationOutcomeDate { get; set; }
    }
}
