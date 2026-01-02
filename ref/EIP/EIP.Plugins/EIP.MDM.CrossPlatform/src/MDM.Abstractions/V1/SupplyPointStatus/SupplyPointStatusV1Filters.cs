using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointStatus
{
    /// <summary>
    /// SupplyPointStatus filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointStatusV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Supply Point Status Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Id { get; set; }

        /// <summary>
        /// Filter Company Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter Company Description: Equal or Like comparison is supported, default is Equal. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CompanyDescription { get; set; }

        /// <summary>
        /// Filter Supply Point Status Existence date: GreaterOrEqual or LesserOrEqual or Between comparison is supported. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter ExistenceDate { get; set; }

        /// <summary>
        /// Filter Supply Point Status Status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmSupplyPointStatusKind> Status { get; set; }

        /// <summary>
        /// Filter Supply Point Status Note: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Note { get; set; }

        /// <summary>
        /// Filter Supply Point Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SupplyPointId { get; set; }

        /// <summary>
        /// Filter Supply Point Code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SupplyPointCode { get; set; }
    }
}