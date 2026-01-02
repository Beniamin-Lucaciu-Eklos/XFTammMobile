using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive
{
    /// <summary>
    /// Filters for Work order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MassiveWorkOrderV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Massive Work order Company id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter Massive Work orderCompany Description: Equal or Like comparison is supported, default is Equal. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CompanyDescription { get; set; }

        /// <summary>
        /// Filter Massive Work order Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Id { get; set; }

        /// <summary>
        /// Filter Massive Work order External Id: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter ExternalId { get; set; }

        /// <summary>
        /// Filter Massive Work order Linked id: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter LinkedId { get; set; }

        /// <summary>
        /// Filter Massive Work order service: only Equal comparison is supported. See <see cref="TrnEnumFilter{T}"/>.
        /// </summary>
        public TrnEnumFilter<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// Filter Massive Work order execution mode: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmWorkOrderExecutionMode> ExecutionMode { get; set; }

        /// <summary>
        /// Filter Massive Work order activity code: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Code { get; set; }

        /// <summary>
        /// Filter Massive Work order operator description: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnStringFilter OperatorDescription { get; set; }

        /// <summary>
        /// Filter Massive Work order start Date: GreaterOrEqual, LesserOrEqual and Between comparison are supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter StartDate { get; set; }

        /// <summary>
        /// Filter Massive Work order End Date: GreaterOrEqual, LesserOrEqual and Between comparison are supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter EndDate { get; set; }

        /// <summary>
        /// Filter Massive Work order percentage of processes completed: Equal, GreaterOrEqual and LesserOrEqual comparison are supported, default is Equal. See <see cref="TrnIntFilter"/>. 
        /// </summary>
        public TrnIntFilter EndedWorkOrdersPercentage { get; set; }

        /// <summary>
        /// Filter Massive Work order percentage of processes completed successfully: Equal, GreaterOrEqual and LesserOrEqual comparison are supported, default is Equal. See <see cref="TrnIntFilter"/>.  
        /// </summary>
        public TrnIntFilter CompletedWorkOrdersPercentage { get; set; }

        /// <summary>
        /// Filter Massive Work order percentage of processes failed: Equal, GreaterOrEqual and LesserOrEqual comparison are supported, default is Equal. See <see cref="TrnIntFilter"/>.  
        /// </summary>
        public TrnIntFilter FailedWorkOrdersPercentage { get; set; }

        /// <summary>
        /// Filter Massive Work order - device serial number of Work Order involved: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter WorkOrderDeviceSerialNumber { get; set; }

        /// <summary>
        /// Filter Massive Work order - supply point code of Work Order involved: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter WorkOrderSupplyPointCode { get; set; }

        /// <summary>
        /// Filter External - external id of Work Order involved: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter WorkOrderExternalId { get; set; }

        /// <summary>
        /// Filter Massive Work order - external code of Work Order involved: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter WorkOrderExternalActivityCode { get; set; }

        /// <summary>
        /// Filter Massive Work order - request id of Work Order involved: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter WorkOrderRequestId { get; set; }

        /// <summary>
        /// Filter Massive Work order status: Equal or NotEqual comparison are supported, default is Equal. See <see cref="TrnEnumFilter{T}"/>.
        /// </summary>
        public TrnEnumFilter<MdmMassiveWorkOrderStatus> Status { get; set; }
    }
}
