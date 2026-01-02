using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    /// <summary>
    /// Filters of the supply Point
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Supply Point id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }
        /// <summary>
        /// Filter Supply Point Code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Code { get; set; }
        /// <summary>
        /// Filter Supply Point Master Code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter MasterCode { get; set; }
        /// <summary>
        /// Filter Supply Point is Master: only Equal comparison is supported. See <see cref="TrnBooleanFilter"/>.
        /// </summary>
        public TrnBooleanFilter IsMaster { get; set; }
        /// <summary>
        /// Filter Supply Point Existence date: GreaterOrEqual or LesserOrEqual or Between comparison is supported. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter ExistenceDate { get; set; }
        /// <summary>
        /// Filter Supply Point location: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Location { get; set; }
        /// <summary>
        /// Filter Supply Point accessibility: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmAccessibilityKind> Accessibility { get; set; }
        /// <summary>
        /// Filter Supply Point supply status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmSupplyPointStatusKind> SupplyStatus { get; set; }
        /// <summary>
        /// Filter Supply Point Company id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }
        /// <summary>
        /// Filter Supply Point Company Description: Equal or Like comparison is supported, default is Equal. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CompanyDescription { get; set; }
        /// <summary>
        /// Filter Supply Point contract activation date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter ContractActivationDate { get; set; }
        /// <summary>
        /// Filter Supply Point contract billing system: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmBillingSystemKind> ContractBillingSystem { get; set; }
        /// <summary>
        /// Filter Supply Point contract status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmSupplyContractStatusKind> ContractStatus { get; set; }
        /// <summary>
        /// Filter Supply Point contract condition physical quantity range: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> ContractConditionPhysicalQuantityRange { get; set; }
        /// <summary>
        /// Filter Supply Point customer description: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CustomerDescription { get; set; }
        /// <summary>
        /// Filter Supply Point customer code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>. 
        /// </summary>
        public TrnStringArrayFilter CustomerCode { get; set; }
        /// <summary>
        /// Filter Supply Point customer tax or vat code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CustomerTaxOrVatCode { get; set; }
        /// <summary>
        /// Filter Supply Point plant id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter PlantId { get; set; }
        /// <summary>
        /// Filter Supply Point plant description: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter PlantDescription { get; set; }
        /// <summary>
        /// Filter Supply Point position address: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter PositionAddress { get; set; }
        /// <summary>
        /// Filter Supply Point position state: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter PositionState { get; set; }
        /// <summary>
        /// Filter Supply Point position province: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter PositionProvince { get; set; }
        /// <summary>
        /// Filter Supply Point position city: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter PositionCity { get; set; }
        /// <summary>
        /// Filter Supply Point position postal code: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter PositionPostalCode { get; set; }
        /// <summary>
        /// Filter Supply Point position street: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter PositionStreet { get; set; }
        /// <summary>
        /// Filter Supply Point position block: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter PositionBlock { get; set; }
        /// <summary>
        /// Filter Supply Point position street number: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter PositionStreetNumber { get; set; }
        /// <summary>
        /// Filter Supply Point position suite: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter PositionSuite { get; set; }
        /// <summary>
        /// Filter Supply Point position room: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter PositionRoom { get; set; }

        ///// <summary>
        ///// Filter Supply Point meter measurement conversion: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter"/>.
        ///// </summary>
        //public TrnEnumArrayFilter<MdmMeasurementConversionKind> MeterMeasurementConversion { get; set; }

        /// <summary>
        /// Filter Supply Point meter serial number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter MeterSerialNumber { get; set; }
        /// <summary>
        /// Filter Supply Point meter description: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter MeterDescription { get; set; }
        /// <summary>
        /// Filter Supply Point meter size class: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmExternalSizeClassKind> MeterSizeClass { get; set; }
        /// <summary>
        /// Filter Supply Point meter installation date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter MeterInstallationDate { get; set; }
        /// <summary>
        /// Filter Supply Point meter removal date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter MeterRemovalDate { get; set; }
        /// <summary>
        /// Filter Supply Point meter enrollment date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter MeterEnrollmentDate { get; set; }
        /// <summary>
        /// Filter Supply Point note: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter MeterFirmwareVersion { get; set; }
        /// <summary>
        /// Filter Supply Point note: only Like comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Note { get; set; }
        /// <summary>
        /// Filter Supply Point reference date: only Equal comparison is supported. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter ReferenceDate { get; set; }
    }
}