using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations
{
    public class EnabledQueuesInfo<TQueueInfo> where TQueueInfo : QueueInfo
    {
        public List<TQueueInfo> EnabledQueues { get; set; } = new List<TQueueInfo>();
    }
}
