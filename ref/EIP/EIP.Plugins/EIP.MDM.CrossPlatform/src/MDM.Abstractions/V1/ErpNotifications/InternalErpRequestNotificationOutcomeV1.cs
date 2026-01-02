using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class InternalErpRequestNotificationOutcomeV1
    {
        public InternalErpRequestNotificationOutcomeV1()
        {
            FailureInfo = new FailureInfoV1();
        }

        public MdmErpRequestNotificationResult Result { get; set; }
        public FailureInfoV1 FailureInfo { get; set; }
        public string SentRawContent { get; set; }
        public string ReceivedRawContent { get; set; }
        public DateTime? SentDate { get; set; }
    }
}
