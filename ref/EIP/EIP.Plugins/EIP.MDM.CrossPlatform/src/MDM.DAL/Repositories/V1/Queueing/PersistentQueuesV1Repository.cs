using DiskQueue;
using System;
using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Queueing
{
    public class PersistentQueuesV1Repository : IPersistentQueuesV1Repository
    {
        private static readonly Lazy<IPersistentQueuesV1Repository> _instance = new Lazy<IPersistentQueuesV1Repository>(() => new PersistentQueuesV1Repository());
        public static IPersistentQueuesV1Repository Instance => _instance.Value;

        protected PersistentQueuesV1Repository()
        {
        }

        private readonly object _dictionaryLock = new object();
        private Dictionary<string, IPersistentQueue> _queues = new Dictionary<string, IPersistentQueue>();

        public IPersistentQueue GetQueue(string queuePath)
        {
            IPersistentQueue result;

            lock (_dictionaryLock)
            {
                if (_queues.ContainsKey(queuePath))
                {
                    result = _queues[queuePath];
                }
                else
                {
                    result = new PersistentQueue(queuePath);
                    _queues.Add(queuePath, result);
                }
            }

            return result;
        }

        public void DisposeAll()
        {
            lock (_dictionaryLock)
            {
                foreach (var path in _queues.Keys)
                {
                    _queues[path].Dispose();
                }
                _queues.Clear();
            }
        }
    }
}
