using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters
{
    /// <summary>
    /// RegisteredMeter filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class RegisteredMeterV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Registered Meter Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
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
        /// Filter Registered Meter serial number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SerialNumber { get; set; }

        /// <summary>
        /// Filter Registered Meter description: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Description { get; set; }

        /// <summary>
        /// Filter Registered Meters Kind: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmMeterKind> Kind { get; set; }

        /// <summary>
        /// Filter Registered Meters Status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmDeviceStatusKind> Status { get; set; }

        /// <summary>
        /// Filter Registered Meter size class: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmExternalSizeClassKind> SizeClass { get; set; }

        /// <summary>
        /// Filter Registered Meter installation date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter InstallationDate { get; set; }

        /// <summary>
        /// Filter Registered Meter digits: GreaterOrEqual or LesserOrEqual or Between comparison is supported, default is GreaterOrEqual. See <see cref="TrnIntFilter"/>.
        /// </summary>
        public TrnIntFilter Digits { get; set; }

        ///// <summary>
        ///// Filter Registered Meter measurement conversion: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter"/>.
        ///// </summary>
        //public TrnEnumArrayFilter<MdmMeasurementConversionKind> MeasurementConversion { get; set; }

        /// <summary>
        /// Filter Registered Meter Hes Protocol code: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceHesProtocolCode { get; set; }

        /// <summary>
        /// Filter Registered Meter firmware version: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CommunicationParametersFirmwareVersion { get; set; }

        /// <summary>
        /// Filter Registered Meter remote reading id: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CommunicationParametersRemoteReadingId { get; set; }

        /// <summary>
        /// Filter Registered Meter sim voice number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SimVoiceNumber { get; set; }

        /// <summary>
        /// Filter Registered Meter Sim brand: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SimBrand { get; set; }

        /// <summary>
        /// Filter Registered Meter, connected equipment serial number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter ConnectedEquipmentSerialNumber { get; set; }

        /// <summary>
        /// Filter Registered Meter, connected equipment kind: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmConnectedEquipmentKind> ConnectedEquipmentKind { get; set; }

        /// <summary>
        /// Filter Registered Meter, flag is installed meter: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnBooleanFilter IsInstalledMeter { get; set; }

        /// <summary>
        /// Filter Supply Point Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SupplyPointId { get; set; }

        /// <summary>
        /// Filter Supply Point Code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }
    }
}