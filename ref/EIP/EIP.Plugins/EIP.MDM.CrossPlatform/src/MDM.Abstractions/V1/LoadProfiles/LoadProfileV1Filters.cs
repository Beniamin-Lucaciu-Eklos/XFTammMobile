using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class LoadProfileV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Registered Meter Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Id { get; set; }

        /// <summary>
        /// Filter Company Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter Supply Point Code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SupplyPointCode { get; set; }

        /// <summary>
        /// Filter Device Serial Number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter DeviceSerialNumber { get; set; }

        /// <summary>
        /// Filter Supply Point Customer: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SupplyPointCustomer { get; set; }

        /// <summary>
        /// Filter Reading Physical Quantity: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmQuarterHourLoadProfileMeasureType> PhysicalQuantity { get; set; }

        /// <summary>
        /// Filter Reading Timestamp: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter Timestamp { get; set; }

        /// <summary>
        /// Filter Reading Type: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmReadingType> ReadingType { get; set; }

        /// <summary>
        /// Filter Reading Source: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmExternalDataSource> Source { get; set; }

        /// <summary>
        /// Filter Reading Prevalidation status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmReadingValidity> ValidationStatus { get; set; }
    }
}
