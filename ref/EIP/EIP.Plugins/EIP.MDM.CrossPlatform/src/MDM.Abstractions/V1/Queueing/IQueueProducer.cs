namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing
{
    public interface IQueueProducerV1
    {
        void Send(object message);
    }

    public interface IQueueProducerV1<TMessage> : IQueueProducerV1
    {
        void Send(TMessage message);
    }

    public interface IQueueTextProducerV1 : IQueueProducerV1<IQueueMessageV1<string>>
    {
    }
}
