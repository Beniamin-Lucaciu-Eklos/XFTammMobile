using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class InternalWorkOrderBaseInfoV1
    {
        public string Id { get; set; }

        public string CleanId { get; set; }

        public MdmWorkOrderExecutionMode ExecutionMode { get; set; }

        public string Code { get; set; }

        public string SupplyPointCode { get; set; }

        public string DeviceSerialNumber { get; set; }

        public MdmServiceKind Service { get; set; }

        public WorkOrderContentV1 RequestContent { get; set; }

        public CompanyMainInfoV1 Company { get; set; }

        public MdmWorkOrderFlow Flow { get; set; }
    }
}
