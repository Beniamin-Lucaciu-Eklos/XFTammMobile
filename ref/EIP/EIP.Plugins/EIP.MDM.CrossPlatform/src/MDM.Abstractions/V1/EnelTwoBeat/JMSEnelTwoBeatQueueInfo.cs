using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat
{
    public class JMSEnelTwoBeatQueueInfo
    {
        public string QueueName { get; private set; }

        public List<EnelTwoBeatQueueKind> ManagedMessageVersions { get; private set; }

        public EnelTwoBeatQueueKind DefaultMessageVersion { get; private set; }

        public JMSEnelTwoBeatQueueInfo(string queueName, List<EnelTwoBeatQueueKind> managedMessageVersions)
        {
            QueueName = queueName;
            ManagedMessageVersions = managedMessageVersions;
            DefaultMessageVersion = managedMessageVersions.Count > 0 ? managedMessageVersions[0] : EnelTwoBeatQueueKind.Unknown;
        }
    }
}
