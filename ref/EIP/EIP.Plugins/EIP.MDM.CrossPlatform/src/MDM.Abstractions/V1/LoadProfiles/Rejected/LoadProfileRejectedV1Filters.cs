using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class LoadProfileRejectedV1Filters : ITrnFilters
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
        /// Filter flag is installed device: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnBooleanFilter IsInstalledDevice { get; set; }

        /// <summary>
        /// Filter Device Serial Number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceSerialNumber { get; set; }

        /// <summary>
        /// Filter Device Brand: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceBrand { get; set; }

        /// <summary>
        /// Filter Device Model: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceModel { get; set; }

        /// <summary>
        /// Filter Device Hes Protocol Code: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceHesProtocolCode { get; set; }

        /// <summary>
        /// Filter Supply Point Customer: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SupplyPointCustomer { get; set; }

        /// <summary>
        /// Filter Supply Point contract condition physical quantity range: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> ContractConditionPhysicalQuantityRange { get; set; }

        /// <summary>
        /// Filter daily load profile data source: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmExternalDataSource> Source { get; set; }

        /// <summary>
        /// Filter Supply Point meter size class: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmExternalSizeClassKind> MeterSizeClass { get; set; }

        /// <summary>
        /// Filter device status. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmDeviceStatusKind> DeviceStatus { get; set; }
    }
}
