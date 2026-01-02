using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Filters for Work order (Internal)
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class InternalWorkOrderV1Filters : WorkOrderV1Filters
    {
        /// <summary>
        /// Filter Work order Marker For Processing: for MDM internal use only.
        /// </summary>
        public TrnStringFilter ProcessingMarker { get; set; }
    }
}