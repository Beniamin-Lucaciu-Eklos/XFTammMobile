using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderResponseV1
    {
        public string RequestId { get; set; }

        public string WorkOrderId { get; set; }

        public string CommandId { get; set; }

        public string ResponseId { get; set; }

        public bool Result { get; set; }

        public FailureInfoV1 FailureInfo { get; set; }

        public string CompanyCode { get; set; }
    }
}
