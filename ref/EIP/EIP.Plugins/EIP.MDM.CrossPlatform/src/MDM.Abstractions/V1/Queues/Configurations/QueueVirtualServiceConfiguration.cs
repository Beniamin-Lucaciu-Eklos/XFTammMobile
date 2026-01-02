using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues
{
    public class QueueVirtualServiceConfiguration : IVirtualServiceConfiguration
    {
        public const string ServiceName = "QUEUEVS";

        public static readonly uint DefaultMaxThresholdForMessagesDequeue = 1000;
        public static readonly uint DefaultDelayWithoutMessagesToDisconnectMSec = 600000;

        public const string QueueProcessingTaskBaseName = nameof(QueueProcessing);
        public const string MessageProcessingTaskBaseName = nameof(MessageProcessing);

        public IVirtualServiceConfiguration GetDefault()
        {
            var queueProcessingConfiguration = new TaskVirtualServiceConfiguration().SetDefault();
            queueProcessingConfiguration.MaxItemsPerIteration = 2000;
            queueProcessingConfiguration.MaxIterations = 1;
            queueProcessingConfiguration.Delay = 60;

            var messageProcessingConfiguration = new TaskVirtualServiceConfiguration().SetDefault();
            messageProcessingConfiguration.MaxItemsPerIteration = 500;
            messageProcessingConfiguration.MaxIterations = 1000;
            messageProcessingConfiguration.Delay = 60;

            return new QueueVirtualServiceConfiguration()
            {
                QueueProcessing = queueProcessingConfiguration,
                MaxThresholdForMessagesDequeue = DefaultMaxThresholdForMessagesDequeue,
                DelayWithoutMessagesToDisconnectMSec = DefaultDelayWithoutMessagesToDisconnectMSec,

                MessageProcessing = messageProcessingConfiguration
            };
        }
        public TaskVirtualServiceConfiguration QueueProcessing { get; set; }
        public uint? MaxThresholdForMessagesDequeue { get; set; }
        public uint? DelayWithoutMessagesToDisconnectMSec { get; set; }
        public TaskVirtualServiceConfiguration MessageProcessing { get; set; }
    }
}
