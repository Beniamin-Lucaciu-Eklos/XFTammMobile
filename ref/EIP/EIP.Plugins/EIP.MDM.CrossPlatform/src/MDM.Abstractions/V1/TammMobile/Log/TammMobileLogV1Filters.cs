using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log
{
    /// <summary>
    /// Filters of the user
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammMobileLogV1Filters
    {
        /// <summary>
        /// Filter HandHeldId: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter HandHeldId { get; set; }
        /// <summary>
        /// Filter Timestamp: GreaterOrEqual, Between or LesserOrEqual comparison is supported. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter Timestamp { get; set; }
        /// <summary>
        /// Filter Description: only Like comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Description { get; set; }
        /// <summary>
        /// Filter Tamm mobile LogKind: only Equal comparison is supported.
        /// </summary>
        public TrnEnumArrayFilter<TammMobileLogKind> LogKind { get; set; }
        /// <summary>
        /// Filter Tamm mobile Activity: only Equal comparison is supported.
        /// </summary>
        public TrnEnumArrayFilter<TammMobileActivityKind> Activity { get; set; }
        /// <summary>
        /// Filter Result: only Equal comparison is supported.
        /// </summary>
        public TrnEnumArrayFilter<TammMobileLogResult> Result { get; set; }
        /// <summary>
        /// Filter TargetExternalId: Equal or Like comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter TargetExternalId { get; set; }
        /// <summary>
        /// Filter SourceCode: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SourceCode { get; set; }
        /// <summary>
        /// Filter Service: only Equal comparison is supported.
        /// </summary>
        public TrnEnumFilter<MdmServiceKind> Service { get; set; }
        /// <summary>
        /// Filter OperatorId: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter OperatorId { get; set; }
        /// <summary>
        /// Filter Operator: only Like comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Operator { get; set; }
        /// <summary>
        /// Filter SupplyPointCode: Equal or Like comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }
        /// <summary>
        /// Filter Company id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }
    }
}
