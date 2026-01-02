namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues
{
    public class DequeuedMessageInfo : IDequeuedMessageInfo
    {
        public string QueueMessagePath { get; set; }
        public string MessageContent { get; set; }
    }
}
