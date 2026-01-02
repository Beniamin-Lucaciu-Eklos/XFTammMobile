using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Device Communication id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }

        /// <summary>
        /// Filter Device Communication device id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceId { get; set; }

        /// <summary>
        /// Filter Device Communication serial number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceSerialNumber { get; set; }

        /// <summary>
        /// Filter Device Service: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> DeviceService { get; set; }

        /// <summary>
        /// Filter Device Communication brand: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceBrand { get; set; }

        /// <summary>
        /// Filter Device Communication model: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceModel { get; set; }

        /// <summary>
        /// Filter Device Communication size class: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmExternalSizeClassKind> DeviceSizeClass { get; set; }

        /// <summary>
        /// Filter Device Communication status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmDeviceStatusKind> DeviceStatus { get; set; }

        /// <summary>
        /// Filter supply point id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SupplyPointId { get; set; }

        /// <summary>
        /// Filter supply point code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }

        /// <summary>
        /// Filter customer id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringFilter CustomerId { get; set; }

        /// <summary>
        /// Filter customer description: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CustomerDescription { get; set; }

        /// <summary>
        /// Filter customer code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>. 
        /// </summary>
        public TrnStringArrayFilter CustomerCode { get; set; }

        /// <summary>
        /// Filter Device Communication source: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Source { get; set; }

        /// <summary>
        /// Filter Device Communication date: GreaterOrEqual or LesserOrEqual or Equal or Between comparison is supported, default is GreaterOr Equal. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter Date { get; set; }

        /// <summary>
        /// Filter Device Communication result: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmDeviceCommunicationResult> Result { get; set; }

        /// <summary>
        /// Filter Device Communication fail reason: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmDeviceCommunicationFailReason> FailReason { get; set; }

        /// <summary>
        /// Filter Device Communication mode: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmDeviceCommunicationMode> Mode { get; set; }

        /// <summary>
        /// Filter Device Communication last hes strategy step: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<HesStrategyStepKind> LastHesStrategyStep { get; set; }

        /// <summary>
        /// Filter Company id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter Company Description: Equal or Like comparison is supported, default is Equal. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CompanyDescription { get; set; }
    }
}