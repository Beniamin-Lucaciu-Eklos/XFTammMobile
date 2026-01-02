using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    [ExcludeFromCodeCoverage]
    public class InternalHesPluginV1CustomParameters : ITrnDto
    {
        public MdmHesMeterKeyClientSecurityImplementationKind SecurityImplementationKind { get; set; }

        public string ConnectionFactory { get; set; }

        public InternalHesPluginV1TokenServiceInfo TokenServiceInfo { get; set; }

        public MdmHesMasterfilesTriggerAlignmentMode? MasterfilesTriggerAlignmentMode { get; set; }

        public string ClientCertificateDnsIdentity { get; set; }

        public string ServiceCertificateDnsIdentity { get; set; }

        public string WSUrl { get; set; }

        public string WSServerFeatures { get; set; }

        public string QueueSystemVirtualHost { get; set; }

        public string QueueSystemUsername { get; set; }

        public string QueueSystemPassword { get; set; }
    }
}
