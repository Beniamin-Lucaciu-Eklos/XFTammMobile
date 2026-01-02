using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class VersionedLoadProfileChartV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Company Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter PhysicalQuantity Code: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter PhysicalQuantityCode { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Chart - Timestamp: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter Timestamp { get; set; }
    }
}
