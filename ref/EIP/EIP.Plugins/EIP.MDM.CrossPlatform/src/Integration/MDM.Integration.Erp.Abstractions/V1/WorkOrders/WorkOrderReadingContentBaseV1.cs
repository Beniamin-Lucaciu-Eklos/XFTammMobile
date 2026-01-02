using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Readings infos correlated to Work order
    /// </summary>
    [ExcludeFromCodeCoverage]
    public abstract class WorkOrderReadingContentBaseV1
    {
        /// <summary>
        /// Sampling timestamp
        /// </summary>
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Sampling kind: instantaneous, billing period, daily
        /// </summary>
        public MdmReadingSamplingKind? SamplingKind { get; set; }

        /// <summary>
        /// Origin: Spontaneous or command kind (SupplyActivation, Installation, etc..)
        /// </summary>
        public MdmReadingOrigin? Origin { get; set; }

        /// <summary>
        /// Device serial number
        /// </summary>
        public string DeviceSerialNumber { get; set; }
    }
}
