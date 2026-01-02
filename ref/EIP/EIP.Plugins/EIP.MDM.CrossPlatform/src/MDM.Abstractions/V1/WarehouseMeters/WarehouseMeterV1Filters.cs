using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters
{
    /// <summary>
    /// WarehouseMeter filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WarehouseMeterV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Warehouse Meters Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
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
        /// Filter Warehouse Meters serial number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SerialNumber { get; set; }

        /// <summary>
        /// Filter Warehouse Meters description: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Description { get; set; }

        /// <summary>
        /// Filter Warehouse Meters Kind: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmMeterKind> Kind { get; set; }

        /// <summary>
        /// Filter Warehouse Meters Status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmDeviceStatusKind> Status { get; set; }

        /// <summary>
        /// Filter Warehouse Meters size class: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmExternalSizeClassKind> SizeClass { get; set; }

        /// <summary>
        /// Filter Warehouse Meters digits: GreaterOrEqual or LesserOrEqual or Between comparison is supported, default is GreaterOrEqual. See <see cref="TrnIntFilter"/>.
        /// </summary>
        public TrnIntFilter Digits { get; set; }

        ///// <summary>
        ///// Filter Warehouse Meters measurement conversion: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter"/>.
        ///// </summary>
        //public TrnEnumArrayFilter<MdmMeasurementConversionKind> MeasurementConversion { get; set; }

        /// <summary>
        /// Filter Warehouse Meters Hes Protocol code: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceHesProtocolCode { get; set; }

        /// <summary>
        /// Filter Warehouse Meters firmware version: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CommunicationParametersFirmwareVersion { get; set; }

        /// <summary>
        /// Filter Warehouse Meters remote reading id: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CommunicationParametersRemoteReadingId { get; set; }

        /// <summary>
        /// Filter Warehouse Meters sim voice number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SimVoiceNumber { get; set; }

        /// <summary>
        /// Filter Warehouse Meters Sim brand: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SimBrand { get; set; }
    }
}