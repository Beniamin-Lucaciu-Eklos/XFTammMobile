using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles
{
    /// <summary>
    /// Sw Profile filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwProfileV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Sw profile id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }
        /// <summary>
        /// Filter Sw profile description: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter Description { get; set; }
        /// <summary>
        /// Filter Sw profile application: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnApplicationKind> Application { get; set; }
        /// <summary>
        /// Filter Sw profile company id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }
        /// <summary>
        /// Filter Sw profile company description: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter CompanyDescription { get; set; }
        /// <summary>
        /// Filter Sw profile company profile id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter CompanyProfileId { get; set; }
        /// <summary>
        /// Filter Sw profile company profile description: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter CompanyProfileDescription { get; set; }
    }
}