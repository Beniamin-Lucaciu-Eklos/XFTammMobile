using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebAlarmV1ReportFilters : WebAlarmV1Filters
    {
        /// <summary>
        /// Includes alarm occurrences
        /// </summary>
        public bool IncludeOccurrences { get; set; }
    }
}