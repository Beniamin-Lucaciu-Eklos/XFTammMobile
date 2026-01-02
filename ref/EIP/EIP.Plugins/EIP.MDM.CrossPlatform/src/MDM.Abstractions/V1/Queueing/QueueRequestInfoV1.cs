using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing
{
    [ExcludeFromCodeCoverage]
    public class QueueRequestInfoV1
    {
        public string QueueName { get; set; }

        public string RequestId { get; set; }

        public DateTime? RequestTimestamp { get; set; }

        public bool? RequestResult { get; set; }

        public bool? ValidationResult { get; set; }

        public FailureInfoV1 RequestErrorInfo { get; set; }

        public FailureInfoV1 ValidationErrorInfo { get; set; }

        public string CompanyCode { get; set; }

        public string ActionCode { get; set; }

        public CommandRequestContentV1 RequestContent { get; set; }
    }
}
