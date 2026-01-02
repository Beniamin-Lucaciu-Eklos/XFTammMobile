using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters
{
    /// <summary>
    /// SupplyPointMeter filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointMeterV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Supply Point Meter Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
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
        /// Filter Supply Point Meter Serial Number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SerialNumber { get; set; }

        /// <summary>
        /// Filter Supply Point Meter Kind: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmMeterKind> Kind { get; set; }

        /// <summary>
        /// Filter Supply Point Meter Installation Date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter InstallationDate { get; set; }

        /// <summary>
        /// Filter Supply Point Meter Removal Date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter RemovalDate { get; set; }

        /// <summary>
        /// Filter Supply Point Meter Enrollment Date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter EnrollmentDate { get; set; }

        /// <summary>
        /// Filter Supply Point Code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SupplyPointCode { get; set; }

        /// <summary>
        /// Filter Supply Point Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SupplyPointId { get; set; }

        /// <summary>
        /// Filter Supply Point Meter Existence Date: GreaterOrEqual or LesserOrEqual or Between comparison is supported, default is Between. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter ExistenceDate { get; set; }
    }
}