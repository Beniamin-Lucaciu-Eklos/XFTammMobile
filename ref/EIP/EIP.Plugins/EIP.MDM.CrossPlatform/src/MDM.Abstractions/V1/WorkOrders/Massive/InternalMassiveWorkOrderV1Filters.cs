using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive
{
    [ExcludeFromCodeCoverage]
    public class InternalMassiveWorkOrderV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Massive Work order Company id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter Massive Work order Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Id { get; set; }

        /// <summary>
        /// Filter Massive Work order external Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter ExternalId { get; set; }

        /// <summary>
        /// Filter Massive Work order linked Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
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
        /// Filter Work order Erp code: Equal or NotEqual comparison are supported, default is Equal. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter ErpCode { get; set; }

        /// <summary>
        /// Filter Massive Work order start Date: GreaterOrEqual, LesserOrEqual and Between comparison are supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter StartDate { get; set; }

        /// <summary>
        /// Filter Massive Work order End Date: GreaterOrEqual, LesserOrEqual and Between comparison are supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter EndDate { get; set; }

        /// <summary>
        /// Filter Massive Work order status: Equal or NotEqual comparison are supported, default is Equal. See <see cref="TrnEnumFilter{T}"/>.
        /// </summary>
        public TrnEnumFilter<MdmMassiveWorkOrderStatus> Status { get; set; }
    }
}
