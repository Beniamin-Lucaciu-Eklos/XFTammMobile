using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.WebApi;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations
{
    /// <summary>
    /// Sw Massive Operations filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwMassiveOperationV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Sw massive operations id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }
        /// <summary>
        /// Filter Sw massive operations kind: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnOperationKind> Kind { get; set; }
        /// <summary>
        /// Filter Sw massive operations request timestamp: GreaterOrEqual or LesserOrEqual or Between comparison is supported, default is GreaterOrEqual
        /// </summary>
        public TrnDateTimeFilter RequestTimestamp { get; set; }
        /// <summary>
        /// Filter Sw massive operations data code: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter DataCode { get; set; }
        /// <summary>
        /// Filter Sw massive operations target: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnOperationTarget> Target { get; set; }
        /// <summary>
        /// Filter Sw massive operations status: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnOperationStatus> Status { get; set; }
        /// <summary>
        /// Filter Sw massive operations elapsed: GreaterOrEqual or LesserOrEqual or Between comparison is supported, default is GreaterOrEqual
        /// </summary>
        public TrnTimeSpanFilter Elapsed { get; set; }
        /// <summary>
        /// Filter Sw massive operations has attachment: only Equal comparison is supported
        /// </summary>
        public TrnBooleanFilter HasAttachment { get; set; }
    }
}