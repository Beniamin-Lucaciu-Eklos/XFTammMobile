using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.PerformanceNotification
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderPerformanceV1 : ITrnDto
    {
        public string WorkOrderId { get; set; }
        public string SupplyPointCode { get; set; }
        public string DeviceSerialNumber { get; set; }
        public string ExternalActivityCode { get; set; }
        public MdmWorkOrderStatus Outcome { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? ExecutionDate { get; set; }
    }
}