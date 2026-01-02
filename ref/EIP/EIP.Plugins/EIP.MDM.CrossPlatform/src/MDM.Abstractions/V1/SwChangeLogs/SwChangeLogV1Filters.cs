using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwChangeLogs
{
    /// <summary>
    /// Sw ChangeLog filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwChangeLogV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Sw ChangeLog application: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnApplicationKind> Application { get; set; }
        /// <summary>
        /// Filter Sw ChangeLog date: GreaterOrEqual or LesserOrEqual or Between comparison is supported, default is GreaterOrEqual
        /// </summary>
        public TrnDateTimeFilter Date { get; set; }
        /// <summary>
        /// Filter Sw ChangeLog deployment date: GreaterOrEqual or LesserOrEqual or Between comparison is supported, default is GreaterOrEqual
        /// </summary>
        public TrnDateTimeFilter DeploymentDate { get; set; }
    }
}