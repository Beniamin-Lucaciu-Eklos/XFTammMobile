using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class InternalWorkOrderNotificationOutcome
    {
        public InternalWorkOrderNotificationOutcome()
        {
            FailureInfo = new WorkOrderFailureInfoV1();
        }

        public MdmWorkOrderNotificationResult Result { get; set; }
        public WorkOrderFailureInfoV1 FailureInfo { get; set; }
        public bool? WorkOrderResult { get; set; }
        public string OutcomeRawContent { get; set; }
        public DateTime? OutcomeDate { get; set; }
        public string SentRawContent { get; set; }
        public DateTime? SentDate { get; set; }
    }
}
