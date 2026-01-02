using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Filters for Work order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Work order Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Id { get; set; }

        /// <summary>
        /// Filter Work order request Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter RequestId { get; set; }

        /// <summary>
        /// Filter Work order massive work order Id: Equal, Null, NotNull comparison are supported, default is Equal. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter MassiveWorkOrderId { get; set; }

        /// <summary>
        /// Filter Work order external Id: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter ExternalId { get; set; }

        /*
        /// <summary>
        /// Filter Work order external code: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        //public TrnStringFilter ExternalCode { get; set; }
        */

        /// <summary>
        /// Filter Work order device serial number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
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
        /// Filter Work order supply point code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }

        /// <summary>
        /// Filter Work order service: only Equal comparison is supported. See <see cref="TrnEnumFilter{T}"/>.
        /// </summary>
        public TrnEnumFilter<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// Filter Work order status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmWorkOrderStatus> Status { get; set; }

        /// <summary>
        /// Filter Work order Code: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Code { get; set; }

        /// <summary>
        /// Filter Work order Start Date:  GreaterOrEqual, LesserOrEqual and Between comparison are supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter StartDate { get; set; }

        /// <summary>
        /// Filter Work order execution mode: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmWorkOrderExecutionMode> ExecutionMode { get; set; }

        /// <summary>
        /// Filter Work order Erp code: Equal or NotEqual comparison are supported, default is Equal. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter ErpCode { get; set; }

        /// <summary>
        /// Filter Work order request macro phase status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> RequestMacroPhaseStatus { get; set; }

        /// <summary>
        /// Filter Work order execution macro phase status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> ExecutionMacroPhaseStatus { get; set; }

        /// <summary>
        /// Filter Work order communication macro phase status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> CommunicationMacroPhaseStatus { get; set; }

        /// <summary>
        /// Filter Work order Due Date: GreaterOrEqual, LesserOrEqual and Between comparison are supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter DueDate { get; set; }

        /// <summary>
        /// Filter Company Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }
    }
}