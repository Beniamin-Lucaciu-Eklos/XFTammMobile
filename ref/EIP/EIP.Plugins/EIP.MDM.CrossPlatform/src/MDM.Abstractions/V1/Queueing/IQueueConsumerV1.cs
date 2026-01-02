namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing
{
    public interface IQueueConsumerV1
    {
        void Receive(object message);
    }

    public interface IQueueConsumerV1<TMessage> : IQueueConsumerV1
    {
        void Receive(TMessage message);
    }

    public interface IQueueTextConsumerV1 : IQueueConsumerV1<IQueueMessageV1<string>>
    {
    }
}
