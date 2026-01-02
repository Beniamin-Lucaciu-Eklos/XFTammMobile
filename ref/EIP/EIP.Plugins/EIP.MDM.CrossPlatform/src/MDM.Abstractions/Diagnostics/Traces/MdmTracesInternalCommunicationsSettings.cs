using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmTracesInternalCommunicationsSettings
    {
#if DEBUG_TEST_FEATURES
        public const uint DefaultMaxBufferSize = 5;
#else
        public const uint DefaultMaxBufferSize = 15000;
#endif
        public MdmTracesInternalCommunicationsSettings()
        {
            ExternalSystemSettings = new List<MdmCommunicationsTraceExternalSystem>();
            TechnologySettings = new List<MdmCommunicationsTraceTechnology>();
            DirectionSettings = new List<MdmCommunicationsTraceDirection>();
            CommunicationStatusSettings = new List<MdmCommunicationsTraceCommunicationStatus>();
            ContentTypeSettings = new List<MdmCommunicationsTraceContentType>();
            CommunicationTypeForQueueTechnologySettings = new List<MdmCommunicationsTraceCommunicationTypeForQueueTechnology>();

            MaxBufferSize = DefaultMaxBufferSize;
        }

        public List<MdmCommunicationsTraceExternalSystem> ExternalSystemSettings { get; }
        public List<MdmCommunicationsTraceTechnology> TechnologySettings { get; }
        public List<MdmCommunicationsTraceDirection> DirectionSettings { get; }
        public List<MdmCommunicationsTraceCommunicationStatus> CommunicationStatusSettings { get; }
        public List<MdmCommunicationsTraceContentType> ContentTypeSettings { get; }
        public List<MdmCommunicationsTraceCommunicationTypeForQueueTechnology> CommunicationTypeForQueueTechnologySettings { get; }

        public uint MaxBufferSize { get; set; }
    }
}
