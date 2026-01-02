using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    /// <summary>
    /// Filters of the Communications Trace Logged
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CommunicationsTraceLoggedV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Communications Trace Logged - CommunicationId: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>. 
        /// </summary>
        public TrnStringArrayFilter CommunicationId { get; set; }

        /// <summary>
        /// Filter Supply Point Existence date: GreaterOrEqual or LesserOrEqual or Between comparison is supported. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter CommunicationTimestamp { get; set; }

        /// <summary>
        /// Filter Communications Trace Logged - External System: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmCommunicationsTraceExternalSystem> ExternalSystem { get; set; }

        /// <summary>
        /// Filter Communications Trace Logged - Technology: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmCommunicationsTraceTechnology> Technology { get; set; }

        /// <summary>
        /// Filter Communications Trace Logged - Communication Type for Queue Technology: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmCommunicationsTraceCommunicationTypeForQueueTechnology> CommunicationTypeForQueueTechnology { get; set; }

        /// <summary>
        /// Filter Communications Trace Logged - Communication Raw Value: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CommunicationRawValue { get; set; }

        /// <summary>
        /// Filter Communications Trace Logged - Direction: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmCommunicationsTraceDirection> Direction { get; set; }

        /// <summary>
        /// Filter Communications Trace Logged - Communication Status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmCommunicationsTraceCommunicationStatus> CommunicationStatus { get; set; }

        /// <summary>
        /// Filter Communications Trace Logged - Communication Status Details: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        public TrnStringFilter CommunicationStatusDetails { get; set; }

        /// <summary>
        /// Filter Communications Trace Logged - Content Type: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmCommunicationsTraceContentType> ContentType { get; set; }

        /// <summary>
        /// Filter Communications Trace Logged - Url: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Url { get; set; }

        /// <summary>
        /// Filter Communications Trace Logged - Address: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Address { get; set; }

        /// <summary>
        /// Filter Communications Trace Logged - Additional Content: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter AdditionalInfo { get; set; }

        /// <summary>
        /// Filter Communications Trace Logged - Company id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }
    }
}