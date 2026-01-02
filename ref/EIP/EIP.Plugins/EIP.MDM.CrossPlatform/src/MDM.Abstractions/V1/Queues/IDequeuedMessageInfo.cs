namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues
{
    public interface IDequeuedMessageInfo
    {
        string QueueMessagePath { get; set; }
        string MessageContent { get; set; }
    }
}
