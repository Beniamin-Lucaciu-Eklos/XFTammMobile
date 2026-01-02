using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebAlarmV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter CompanyId: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter DeviceSerialNumber: Equal or Like comparison is supported, default is Like
        /// </summary>
        public TrnStringArrayFilter DeviceSerialNumber { get; set; }

        /// <summary>
        /// Filter SupplyPointCode: Equal or Like comparison is supported, default is Like
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }

        /// <summary>
        /// Filter HesProtocolCode: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringArrayFilter HesProtocolCode { get; set; }

        /// <summary>
        /// Filter PhysicalDeliveryPointsCategory: only Equal comparison is supported
        /// </summary>
        ///
        public TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory> PhysicalDeliveryPointsCategory { get; set; }

        /// <summary>
        /// Filter ElectricMeterCategory: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmMeterCategoryForElectricServiceKind> ElectricMeterCategory { get; set; }

        /// <summary>
        /// Filter Source: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmAlarmSource> Source { get; set; }

        /// <summary>
        /// Filter Status: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmAlarmStatus> Status { get; set; }

        /// <summary>
        /// Filter Category: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmAlarmCategory> Category { get; set; }

        /// <summary>
        /// Filter Value: only Equal comparison is supported
        /// </summary>
        public TrnIntArrayFilter Value { get; set; }

        /// <summary>
        /// Filter StartDate: Equal, GreaterOrEqual, LesserOrEqual or Between comparison is supported, default is GreaterOrEqual
        /// </summary>
        public TrnDateTimeFilter StartDate { get; set; }

        /// <summary>
        /// Filter IncludeActiveAlarmsOnStartDate
        /// </summary>
        public TrnBooleanFilter IncludeActiveAlarmsOnStartDate { get; set; }
    }
}