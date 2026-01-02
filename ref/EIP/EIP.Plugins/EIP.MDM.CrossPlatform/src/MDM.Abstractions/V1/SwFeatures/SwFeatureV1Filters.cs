using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures
{
    /// <summary>
    /// Filters of Sw Feature
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwFeatureV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Sw Feature id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }
        /// <summary>
        /// Filter Sw Feature description:Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter Description { get; set; }
        /// <summary>
        /// Filter Sw Feature Kind: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnSwFeatureKind> Kind { get; set; }
        /// <summary>
        /// Filter Sw Feature application: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnApplicationKind> Application { get; set; }
        /// <summary>
        /// Filter Company Id: only Equal comparison is supported
        /// </summary>
        public TrnStringFilter CompanyId { get; set; }
    }
}