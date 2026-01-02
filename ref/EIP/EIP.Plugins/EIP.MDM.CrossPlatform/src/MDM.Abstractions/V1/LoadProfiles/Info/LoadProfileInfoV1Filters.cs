using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class LoadProfileInfoV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Versioned Load Profile Info - id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }

        /// <summary>
        /// Filter Company Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter Company Description: Equal or Like comparison is supported, default is Equal. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CompanyDescription { get; set; }

        /// <summary>
        /// Filter Supply Point Code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Timestamp: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter Timestamp { get; set; }
    }
}
