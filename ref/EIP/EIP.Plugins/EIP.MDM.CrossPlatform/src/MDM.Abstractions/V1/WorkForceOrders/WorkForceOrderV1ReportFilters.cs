using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkForceOrderV1ReportFilters : WorkForceOrderV1Filters
    {
        /// <summary>
        /// Includes work force readings
        /// </summary>
        public bool IncludeReadings { get; set; }
    }
}
