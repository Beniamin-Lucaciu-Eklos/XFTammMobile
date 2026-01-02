using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class InternalSentWorkOrderNotificationOutcomeV1
    {
        public string Id { get; set; }
        public MdmWorkOrderStatus Status { get; set; }
        public MdmWorkOrderMacroPhaseStatus? CommunicationStatus { get; set; }
        public DateTime LastEditingDate { get; set; }
        public DateTime EndDate { get; set; }
        public FailureInfoV1 FailureInfo { get; set; }
        public bool Result { get; set; }
        public string OutcomeRawContent { get; set; }
        public DateTime? OutcomeDate { get; set; }
        public string SentRawContent { get; set; }
        public DateTime? SentDate { get; set; }
        public bool? HasReadings { get; set; }
    }
}
