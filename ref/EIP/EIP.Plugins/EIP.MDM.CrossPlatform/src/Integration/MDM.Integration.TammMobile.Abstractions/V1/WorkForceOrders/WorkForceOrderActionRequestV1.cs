using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    /// Updating request for Work force order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkForceOrderActionRequestV1 : ITrnDto
    {
        /// <summary>
        /// handheld information 
        /// </summary>
        public HandHeldInfoV1 HandHeldInfo { get; set; }

        /// <summary>
        ///  Id odl
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Action to execute
        /// </summary>
        public MdmWorkForceOrderActionKind? Action { get; set; }

        /// <summary>
        /// content
        /// </summary>
        public WorkOrderContentV1 Content { get; set; }
    }
}