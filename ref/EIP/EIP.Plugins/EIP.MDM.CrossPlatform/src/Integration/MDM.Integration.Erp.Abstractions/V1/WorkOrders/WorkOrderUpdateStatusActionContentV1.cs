using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Content of an updating request on Work order status
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderUpdateStatusActionContentV1 : ITrnDto
    {
        /// <summary>
        /// New status about requested Work order
        /// </summary>
        public MdmWorkOrderRequestedStatus? Status { get; set; }

        /// <summary>
        /// Delivered date (for Status == Delivered)
        /// </summary>
        public DateTime? DeliveredDate { get; set; }

        /// <summary>
        /// Note
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Description of operator asking for Work order
        /// </summary>
        public string OperatorDescription { get; set; }
    }
}