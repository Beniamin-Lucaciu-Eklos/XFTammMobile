using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing
{
    [ExcludeFromCodeCoverage]
    public abstract class QueueMessageV1<T> : IQueueMessageV1<T>
    {
        public string CompanyInternalId { get; set; }

        public string QueueName { get; set; }

        object IQueueMessageV1.Value { get { return Value; } set { Value = (T)value; } }

        public T Value { get; set; }

        public DateTime Timestamp { get; set; }
    }

    public class QueueTextMessageV1 : QueueMessageV1<string>, IQueueTextMessageV1
    {
        public string Address { get; set; }
    }
}