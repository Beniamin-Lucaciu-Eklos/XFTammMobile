using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Updating's request for Work order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    [KnownType(typeof(WorkOrderUpdateStatusActionContentV1))]
    [KnownType(typeof(WorkOrderFinalizeActionContentV1))]
    public class WorkOrderActionRequestV1 : ITrnDto
    {
        /// <summary>
        /// Work order Id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Request Id, chosen by caller, should be unique
        /// </summary>
        public string RequestId { get; set; }

        /// <summary>
        /// Action to be performed in the Work order
        /// </summary>
        public MdmWorkOrderActionKind? Action { get; set; }

        /// <summary>
        /// Work order specific content
        /// When Action is <see cref="MdmWorkOrderActionKind.Finalize"/> raw content need to be <see cref="WorkOrderFinalizeActionContentV1"/>, 
        /// when Action is <see cref="MdmWorkOrderActionKind.UpdateStatus"/> raw content need to be <see cref="WorkOrderUpdateStatusActionContentV1"/>.
        /// </summary>
        public WorkOrderContentV1 Content { get; set; }

        /// <summary>
        /// Software code that perfomed the request (ERP, WFM, etc.)
        /// </summary>
        public string ErpCode { get; set; }
    }
}
