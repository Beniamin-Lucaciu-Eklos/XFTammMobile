using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration
{
    public class StandardHesIntegrationQueueInfo
    {
        public string QueueName { get; private set; }

        public List<StandardHesIntegrationQueueKind> ManagedMessageVersions { get; private set; }

        public StandardHesIntegrationQueueKind DefaultMessageVersion { get; private set; }

        public StandardHesIntegrationQueueInfo(string queueName, List<StandardHesIntegrationQueueKind> managedMessageVersions)
        {
            QueueName = queueName;
            ManagedMessageVersions = managedMessageVersions;
            DefaultMessageVersion = managedMessageVersions.Count > 0 ? managedMessageVersions[0] : StandardHesIntegrationQueueKind.Unknown;
        }
    }
}
