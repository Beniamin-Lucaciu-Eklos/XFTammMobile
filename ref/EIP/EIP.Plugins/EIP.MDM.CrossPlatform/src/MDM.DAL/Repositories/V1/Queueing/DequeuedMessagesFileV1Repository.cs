using System;
using System.IO;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Queueing
{
    public class DequeuedMessagesFileV1Repository : MdmV1Repository<IMdmUnitOfWork>, IDequeuedMessagesV1Repository
    {
        public const string DequeuedMessagesSubdirectory = "dequeuedMessages";

        public string GetNormalizedQueuePath(string workingPath, QueueInfo queueInfo)
        {
            if (queueInfo == null)
                return null;

            var queueSubPath = $"{queueInfo.QueueName}-{queueInfo.ServerAddress}";
            if (queueInfo is RabbitMQQueueInfo rabbitQueueInfo && !rabbitQueueInfo.VirtualHost.IsNullOrEmpty())
            {
                queueSubPath += $"-{rabbitQueueInfo.VirtualHost}";
            }

            string basePath = Path.Combine(workingPath, DequeuedMessagesSubdirectory);
            string result = Path.Combine(basePath, queueSubPath.NormalizeFileName());

            return result;
        }

        public int CountMessages(string queuePath)
        {
            int result = 0;
            try
            {
                var queue = PersistentQueuesV1Repository.Instance.GetQueue(queuePath);
                if (queue == null)
                    throw new Exception($"Null queue for path: {queuePath}");

                result = queue.EstimatedCountOfItemsInQueue;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error counting files in queue path {queuePath}");
            }

            return result;
        }

        public void StoreMessage(string queuePath, string content)
        {
            try
            {
                var queue = PersistentQueuesV1Repository.Instance.GetQueue(queuePath);
                if (queue == null)
                    throw new Exception($"Null queue for path: {queuePath}");

                using (var session = queue.OpenSession())
                {
                    var bytesArr = Encoding.UTF8.GetBytes(content);
                    session.Enqueue(bytesArr);
                    session.Flush();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error writing content to DiskQueue {queuePath}: {ex.Message}");
                throw;
            }
        }

        public int? ReadAndProcessMessageItems(QueueInfo queueInfo, Func<QueueInfo, string, int> processMessageItems)
        {
            string queuePath = null;
            var nProcessedItems = 0;
            try
            {
                queuePath = GetNormalizedQueuePath(UnitOfWork.Context.Settings.StorageInfo.PersistentPath.FullPath, queueInfo);

                if (queuePath == null)
                {
                    throw new Exception($"Cannot get repository queue path in {nameof(ReadAndProcessMessageItems)} for queue name: {queueInfo?.QueueName} on server {queueInfo?.ServerAddress}");
                }

                var queue = PersistentQueuesV1Repository.Instance.GetQueue(queuePath);
                if (queue == null)
                    throw new Exception($"Null queue for path: {queuePath}");

                using (var session = queue.OpenSession())
                {
                    var data = session.Dequeue();
                    
                    if (data == null)
                        return null;

                    string content = Encoding.UTF8.GetString(data);

                    nProcessedItems = processMessageItems(queueInfo, content);
                    
                    // remove it from the queue only after it has been processed
                    session.Flush();
                }

                if (UnitOfWork.ConnectionState != TrnConnectionState.Open && UnitOfWork.ConnectionState != TrnConnectionState.NotCreated)
                {
                    throw new Exception($"DB connection status: {UnitOfWork.ConnectionState} while processing message from: {queueInfo?.QueueName}");
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error reading and processing message from {queuePath}: {ex.Message}");
                throw;
            }

            return nProcessedItems;
        }
    }
}
