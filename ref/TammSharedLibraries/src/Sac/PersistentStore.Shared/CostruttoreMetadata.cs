using SharedDataStore;

namespace PersistentStore
{
    public class CostruttoreMetadata
    {
        public Classe ClasseDevice { get; protected set; }
        public Protocollo ProtocolloDevice { get; protected set; }
        public OutboundPolicyMode OutboundPolicyDevice { get; protected set; }
        public InboundCommunicationMode InboundCommunicationDevice { get; protected set; }
        public bool NeedIDTLT { get; protected set; }
        public ServiceType? Service { get; protected set; }

        public CostruttoreMetadata(Classe cla, Protocollo pro, OutboundPolicyMode mode, InboundCommunicationMode inboundMode, bool needIDTLT, ServiceType? service)
        {
            ClasseDevice = cla;
            ProtocolloDevice = pro;
            OutboundPolicyDevice = mode;
            InboundCommunicationDevice = inboundMode;
            NeedIDTLT = needIDTLT;
            Service = service;
        }
    }
}
