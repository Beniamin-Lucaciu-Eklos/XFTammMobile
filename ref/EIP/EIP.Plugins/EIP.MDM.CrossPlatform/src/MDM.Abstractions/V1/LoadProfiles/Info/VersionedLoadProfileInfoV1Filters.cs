using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class VersionedLoadProfileInfoV1Filters : ITrnFilters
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
        /// Filter Cabin Code: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CabinCode { get; set; }

        /// <summary>
        /// Filter PhysicalQuantity Code: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter PhysicalQuantityCode { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Available Power: Equal, GreaterOrEqual and LesserOrEqual comparison are supported, default is Equal. See <see cref="TrnIntFilter"/>.  
        /// </summary>
        public TrnIntFilter AvailablePower { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Progress Percentage: Equal, GreaterOrEqual and LesserOrEqual comparison are supported, default is Equal. See <see cref="TrnIntFilter"/>.  
        /// </summary>
        public TrnIntFilter ProgressPercentage { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Prevalidation: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmLoadProfilePrevalidationResult> PrevalidationResult { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Physical Delivery Points Category: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory> PhysicalDeliveryPointsCategory { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Reading Interval: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmReadingInterval> ReadingInterval { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Supply active only: only Equal comparison is supported. See <see cref="TrnBooleanFilter"/>.
        /// </summary>
        public TrnBooleanFilter IsSupplyActive { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Timestamp: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter Timestamp { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - TAMM Acquisition Date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter TAMMAcquisitionDate { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - DC Acquisition Date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter DCAcquisitionDate { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Programming 2G Date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter Programming2GDate { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Commissioning 2G Date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter Commissioning2GDate { get; set; }

        /// <summary>
        /// Meter category See <see cref="MdmMeterCategoryForElectricServiceKind"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmMeterCategoryForElectricServiceKind> MeterCategory { get; set; }

        /*  (TODO) 25/06/2020
            (NOTE): will they be implemented in the future?
                
        /// <summary>
        /// Filter Versioned Load Profile Info - Last Validation Result: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmExternalValidationType> LastValidationResult { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - SII Validation Outcome: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmExternalValidationType> SIIValidationOutcome { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Last Version Type: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmVersionType> LastVersionType { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Last Version Typing: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmVersionTyping> LastVersionTyping { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - Last Validation Date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter LastValidationDate { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - SII Validation Date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter SIIValidationDate { get; set; }

        /// <summary>
        /// Filter Versioned Load Profile Info - SII Sent Date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter SIISentDate { get; set; }


        */
    }
}
