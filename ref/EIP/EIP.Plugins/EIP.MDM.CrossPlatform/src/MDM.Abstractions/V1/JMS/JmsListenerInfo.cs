using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.JMS
{
    public class JmsListenerInfo
    {
        public string ConnectionKey { get; set; }
        public string QueueName { get; set; }

        public string ProviderUrl { get; set; }
        public string ConnectionFactory { get; set; }
        public ConsumeTextMessageV1 ConsumeTextMessage { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(ConnectionKey), ConnectionKey).Add(nameof(QueueName), QueueName);
        }
    }
}