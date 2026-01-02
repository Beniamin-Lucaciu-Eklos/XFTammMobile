using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Main info of Work order request
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderRequestMainInfoV1
    {
        /// <summary>
        /// Request Id, chosen by caller, should be unique
        /// </summary>
        public string RequestId { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Device serial number
        /// </summary>
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Supply Point Group 
        /// </summary>
        public string SupplyPointGroup { get; set; }

        /// <summary>
        /// Work Force Info 
        /// </summary>
        public WorkForceOrderInfoV1 WorkForceInfo { get; set; }
    }
}
