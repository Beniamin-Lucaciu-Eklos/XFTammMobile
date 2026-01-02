using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CommunicationsTraceLoggedV1 : ITrnDto
    {
        /// <summary>
        /// Communication identifier
        /// </summary>
        [TrnMap(MdmProperty.CommunicationId)]
        public string CommunicationId { get; set; }

        /// <summary>
        /// Communication timestamp
        /// </summary>
        [TrnMap(MdmProperty.CommunicationTimestamp)]
        public DateTime CommunicationTimestamp { get; set; }

        /// <summary>
        /// External system
        /// </summary>
        [TrnMap(MdmProperty.ExternalSystem)]
        public TrnEnum<MdmCommunicationsTraceExternalSystem> ExternalSystem { get; set; }

        /// <summary>
        /// Technology
        /// </summary>
        [TrnMap(MdmProperty.Technology)]
        public TrnEnum<MdmCommunicationsTraceTechnology> Technology { get; set; }

        /// <summary>
        /// Communication type for queue technology
        /// </summary>
        [TrnMap(MdmProperty.CommunicationType)]
        public TrnEnum<MdmCommunicationsTraceCommunicationTypeForQueueTechnology> CommunicationType { get; set; }

        /// <summary>
        /// Direction
        /// </summary>
        [TrnMap(MdmProperty.Direction)]
        public TrnEnum<MdmCommunicationsTraceDirection> Direction { get; set; }

        /// <summary>
        /// Content type
        /// </summary>
        [TrnMap(MdmProperty.ContentType)]
        public TrnEnum<MdmCommunicationsTraceContentType> ContentType { get; set; }

        /// <summary>
        /// Communication status
        /// </summary>
        [TrnMap(MdmProperty.CommunicationStatus)]
        public TrnEnum<MdmCommunicationsTraceCommunicationStatus> CommunicationStatus { get; set; }

        /// <summary>
        /// Communication status details: http status code for web communication
        /// </summary>
        [TrnMap(MdmProperty.CommunicationStatusDetails)]
        public string CommunicationStatusDetails { get; set; }

        /// <summary>
        /// Address
        /// </summary>
        [TrnMap(MdmProperty.Address)]
        public string Address { get; set; }

        /// <summary>
        /// Url
        /// </summary>
        [TrnMap(MdmProperty.Url)]
        public string Url { get; set; }

        /// <summary>
        /// Raw value
        /// </summary>
        [TrnMap(MdmProperty.RawValue)]
        public string RawValue { get; set; }

        /// <summary>
        /// Raw value
        /// </summary>
        [TrnMap(MdmProperty.RawValueIsPreview)]
        public bool RawValueIsPreview { get; set; }

        /// <summary>
        /// DAT
        /// </summary>
        [TrnMap(MdmProperty.Dat)]
        public string Dat { get; set; }

        /// <summary>
        /// Additional content
        /// </summary>
        [TrnMap(MdmProperty.AdditionalInfo)]
        public CommunicationsTraceLoggedAdditionalInfoV1 AdditionalInfo { get; set; }
    }
}