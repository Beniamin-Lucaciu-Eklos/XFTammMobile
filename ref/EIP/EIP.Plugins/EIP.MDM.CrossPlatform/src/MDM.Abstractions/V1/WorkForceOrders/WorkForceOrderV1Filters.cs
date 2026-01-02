using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkForceOrderV1Filters : ITrnFilters
    {
        /// <summary>
        /// See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Id { get; set; }

        /// <summary>
        /// See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter ExternalId { get; set; }

        /// <summary>
        /// See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceSerialNumber { get; set; }

        /// <summary>
        /// See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }

        /// <summary>
        /// See <see cref="TrnEnumFilter{T}"/>.
        /// </summary>
        public TrnEnumFilter<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// See <see cref="TrnEnumFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmWorkForceOrderStatus> Status { get; set; }

        /// <summary>
        /// See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Code { get; set; }

        /// <summary>
        /// See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter CreationDate { get; set; }

        /// <summary>
        /// See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter WorkForceOperatorId { get; set; }

        /// <summary>
        /// See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter LinkedExternalId { get; set; }

        /// <summary>
        /// See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmWorkForceOrderPhaseResult> WorkForceResult { get; set; }

        /// <summary>
        ///  See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmWorkForceOrderPhaseResult> HesCommunicationResult { get; set; }

        /// <summary>
        ///  See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter WorkForceExecutionDate { get; set; }

        /// <summary>
        /// Filter Company Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }
    }
}
