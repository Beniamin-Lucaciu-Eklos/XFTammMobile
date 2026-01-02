using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderRequestBaseInfoV1
    {
        public string SupplyPointCode { get; set; }

        public string DeviceSerialNumber { get; set; }

        public string ExternalId { get; set; }

        public string ExternalActivityCode { get; set; }

        public MdmWorkOrderExecutionMode? ExecutionMode { get; set; }

        public string Code { get; set; }

        public MdmServiceKind? Service { get; set; }

        public string ExternalCompanyCode { get; set; }

        public WorkOrderContentV1 Content { get; set; }
    }
}
