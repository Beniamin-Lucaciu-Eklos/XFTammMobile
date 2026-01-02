using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// Filters for stand-alone commands
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class StandAloneCommandV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Company Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter command request Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter RequestId { get; set; }

        /// <summary>
        /// Filter external id of command target: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter TargetExternalId { get; set; }

        /// <summary>
        /// Filter Work order supply point code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }

        /// <summary>
        /// Filter command Code: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Code { get; set; }

        /// <summary>
        /// Filter command Start Date:  GreaterOrEqual, LesserOrEqual and Between comparison are supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter StartDate { get; set; }

        /// <summary>
        /// Filter command status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmStandAloneCommandStatus> Status { get; set; }

        /// <summary>
        /// Filter command external Id: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter ExternalId { get; set; }

        /// <summary>
        /// Filter service: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// Filter Erp code: Equal or NotEqual comparison are supported, default is Equal. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter ErpCode { get; set; }
    }
}