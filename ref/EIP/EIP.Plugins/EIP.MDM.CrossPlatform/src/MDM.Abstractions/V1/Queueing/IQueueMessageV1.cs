using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing
{
    public interface IQueueMessageV1 : ITrnDto
    {
        string CompanyInternalId { get; set; }
        string QueueName { get; set; }
        object Value { get; set; }
        DateTime Timestamp { get; set; }
    }

    public interface IQueueMessageV1<T> : IQueueMessageV1
    {
        new T Value { get; set; }
    }

    public interface IQueueTextMessageV1 : IQueueMessageV1<string>
    {
        string Address { get; set; }
    }
}
