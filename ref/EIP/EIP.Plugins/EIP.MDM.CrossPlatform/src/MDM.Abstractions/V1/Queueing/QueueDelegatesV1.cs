namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing
{
    public enum QueueMessageConsumeResult
    {
        Rejected,
        Rescheduled,
        Consumed,
    }

    public delegate QueueMessageConsumeResult ConsumeTextMessageV1(IQueueTextMessageV1 message);
}