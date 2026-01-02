using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Load Profile infos correlated to Work order
    /// </summary>
    [ExcludeFromCodeCoverage]
    public abstract class WorkOrderLoadProfileContentBaseV1
    {
        /// <summary>
        /// Reference Day (expect hour:minute:second set to 00:00:00)
        /// </summary>
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Device serial number
        /// </summary>
        public string DeviceSerialNumber { get; set; }
    }
}
