using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebDeviceCommunicationPeriodInfoV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter CompanyId: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter DeviceSerialNumber: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceSerialNumber { get; set; }

        /// <summary>
        /// Filter SupplyPointCode: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }

        /// <summary>
        /// Filter HesProtocolCode: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter HesProtocolCode { get; set; }

        /// <summary>
        /// Filter PhysicalDeliveryPointsCategory (<see cref="MdmPhysicalDeliveryPointsCategory"/>): only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory> PhysicalDeliveryPointsCategory { get; set; }

        /// <summary>
        /// Filter ElectricMeterCategory (<see cref="MdmMeterCategoryForElectricServiceKind"/>): only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmMeterCategoryForElectricServiceKind> ElectricMeterCategory { get; set; }

        /// <summary>
        /// Filter for Active supply only. See <see cref="TrnBooleanFilter"/>.
        /// </summary>
        public TrnBooleanFilter IsSupplyActive { get; set; }

        /// <summary>
        /// Filter DailyDeviceCommunicationDate: GreaterOrEqual, LesserOrEqual and Between comparison are supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter DailyDeviceCommunicationDate { get; set; }

        /// <summary>
        /// Filter DailyDeviceCommunicationResult (<see cref="MdmDailyDeviceCommunicationOutcome"/>): only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome> DailyDeviceCommunicationOutcome { get; set; }

        /// <summary>
        /// Filter DailyDeviceCommunicationIsExpected: only Equal comparison is supported/>.
        /// </summary>
        public TrnBooleanFilter DailyDeviceCommunicationIsExpected { get; set; }

        /// <summary>
        /// Filter DailyDeviceCommunicationOutcomeCriteria (<see cref="MdmDailyDeviceCommunicationOutcomeCriteriaFilter"/>): only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumFilter<MdmDailyDeviceCommunicationOutcomeCriteria> DailyDeviceCommunicationOutcomeCriteria { get; set; }
    }
}