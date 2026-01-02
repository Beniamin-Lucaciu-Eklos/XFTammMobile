using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    [ExcludeFromCodeCoverage]
    public class InternalCommunicationsTraceBufferedV1
    {
        /// <summary>
        /// Communication identifier
        /// </summary>
        public string CommunicationId { get; set; }

        /// <summary>
        /// Communication timestamp
        /// </summary>
        public DateTime CommunicationTimestamp { get; set; }

        /// <summary>
        /// External system
        /// </summary>
        public MdmCommunicationsTraceExternalSystem ExternalSystem { get; set; }

        /// <summary>
        /// Technology
        /// </summary>
        public MdmCommunicationsTraceTechnology Technology { get; set; }

        /// <summary>
        /// Communication type for queue technology
        /// </summary>
        public MdmCommunicationsTraceCommunicationTypeForQueueTechnology? CommunicationType { get; set; }

        /// <summary>
        /// Direction
        /// </summary>
        public MdmCommunicationsTraceDirection Direction { get; set; }

        /// <summary>
        /// Content type
        /// </summary>
        public MdmCommunicationsTraceContentType ContentType { get; set; }

        /// <summary>
        /// Communication status
        /// </summary>
        public MdmCommunicationsTraceCommunicationStatus CommunicationStatus { get; set; }

        /// <summary>
        /// Communication status details: http status code for web communication
        /// </summary>
        public string CommunicationStatusDetails { get; set; }

        /// <summary>
        /// Company id
        /// </summary>
        public string CompanyId { get; set; }

        /// <summary>
        /// Address
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Raw value
        /// </summary>
        public string RawValue { get; set; }

        /// <summary>
        /// Additional content
        /// </summary>
        public IInternalCommunicationsTraceBufferedAdditionalContentV1 AdditionalContent { get; set; }

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreationTimestamp { get; set; }

        /// <summary>
        /// Dat value
        /// </summary>
        public string Dat { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(CommunicationId), CommunicationId)
                .Add(nameof(CommunicationTimestamp), CommunicationTimestamp)
                .Add(nameof(ExternalSystem), ExternalSystem)
                .Add(nameof(Technology), Technology)
                .Add(nameof(Address), Address)
                .Add(nameof(Url), Url)
                .Add(nameof(RawValue), RawValue)
                .AddIf(() => nameof(CommunicationType), CommunicationType)
                .Add(nameof(Direction), Direction)
                .Add(nameof(ContentType), ContentType)
                .Add(nameof(CommunicationStatus), CommunicationStatus)
                .Add(nameof(CommunicationStatusDetails), CommunicationStatusDetails)
                .Add(nameof(AdditionalContent), AdditionalContent)
                .Add(nameof(CompanyId), CompanyId)
                .Add(nameof(CreationTimestamp), CreationTimestamp);
        }
    }
}
