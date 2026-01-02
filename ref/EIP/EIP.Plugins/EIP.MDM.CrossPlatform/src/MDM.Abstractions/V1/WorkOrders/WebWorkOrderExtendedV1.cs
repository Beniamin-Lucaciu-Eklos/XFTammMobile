using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// A Work order Extended (web interface)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebWorkOrderExtendedV1 : WebWorkOrderV1
    {
        /// <summary>
        /// Specific content of work force order
        /// </summary>
        [TrnMap(MdmProperty.WorkForceOrderContent)]
        public WorkOrderContentV1 WorkForceOrderContent { get; set; }

        /// <summary>
        /// Specific content of request
        /// </summary>
        [TrnMap(MdmProperty.Content)]
        public WorkOrderContentV1 Content { get; set; }

        /// <summary>
        /// Differences on the main parameters, for example between mobile data outcome and erp data outcome 
        /// </summary>
        [TrnMap(MdmProperty.Difference)]
        public string Difference { get; set; }

        /// <summary>
        /// Supply Point Group 
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointGroup)]
        public string SupplyPointGroup { get; set; }

        /// <summary>
        /// Work Force Info 
        /// </summary>
        [TrnMap(MdmProperty.WorkForceInfo)]
        public WorkForceOrderInfoV1 WorkForceInfo { get; set; }
    }
}
