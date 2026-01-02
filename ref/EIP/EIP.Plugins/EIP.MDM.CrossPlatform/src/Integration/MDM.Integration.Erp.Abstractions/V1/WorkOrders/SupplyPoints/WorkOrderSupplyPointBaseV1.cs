using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.SupplyPoints
{
    /// <summary>
    /// Base class for Supply Point (common parameteres between Install, Update and Dismiss process)
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class WorkOrderSupplyPointBaseV1
    {
        /// <summary>
        /// Request Id
        /// </summary>
        public string RequestId { get; set; }

        /// <summary>
        /// Meter Serial Number
        /// </summary>
        public string MeterSerialNumber { get; set; }

        /// <summary>
        /// Supply Point Id
        /// </summary>
        public string SupplyPointId { get; set; }

        /// <summary>
        /// Timestamp of the execution
        /// </summary>
        public DateTime? ExecutionDate { get; set; }
    }
}
