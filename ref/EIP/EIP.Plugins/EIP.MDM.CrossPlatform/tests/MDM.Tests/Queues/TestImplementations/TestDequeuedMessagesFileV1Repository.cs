using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues.TestImplementations
{
    public class TestDequeuedMessagesFileV1Repository : MdmV1Repository<IMdmUnitOfWork>, IDequeuedMessagesV1Repository
    {
        public const string MessageFileExtension = ".dqm";
        public const string DequeuedMessagesSubdirectory = "dequeuedMessages";

        private const int MaxRetriesOnCreateMessageFile = 3;

        private Dictionary<string, List<TestMessage>> _repoContent = new();

        private class TestMessage
        {
            public string Name { get; set; }
            public string Content { get; set; }
        }

        public string GetNormalizedQueuePath(string workingPath, QueueInfo queueInfo)
        {
            workingPath = string.Empty;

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
            if (_repoContent.ContainsKey(queuePath))
                return _repoContent[queuePath].Count;
            else 
                return 0;
        }

        public void StoreMessage(string queuePath, string content)
        {
            var msgName = BuildUniqueMessageFileName();

            if (!_repoContent.ContainsKey(queuePath))
                _repoContent.Add(queuePath, new List<TestMessage>());

            _repoContent[queuePath].Add(new TestMessage()
            {
                Name = msgName,
                Content = content
            });
        }

        public int? ReadAndProcessMessageItems(QueueInfo queueInfo, Func<QueueInfo, string, int> processMessageItems)
        {
            var queuePath = GetNormalizedQueuePath(string.Empty, queueInfo);
            if (queuePath == null)
            {
                throw new Exception($"Cannot get repository queue path in {nameof(ReadAndProcessMessageItems)} for queue name: {queueInfo?.QueueName} on server {queueInfo?.ServerAddress}");
            }

            if (!_repoContent.ContainsKey(queuePath))
                return null;

            var message = _repoContent[queuePath].FirstOrDefault();
            if (message == null)
                return null;

            var content = message.Content;
            var nItems = processMessageItems(queueInfo, content);

            _repoContent[queuePath].RemoveAt(0);

            return nItems;
        }

        public void Delete(string messagePath)
        {
            try
            {
                var queuePath = _repoContent.Keys.Where(p => messagePath.StartsWith(p)).FirstOrDefault();
                if (queuePath == null)
                    throw new Exception("Message not found");
                var msgList = _repoContent[queuePath];

                var name = Path.GetFileName(messagePath);
                var msg = msgList.Where(x => x.Name == name).FirstOrDefault();
                if (msg != null)
                    msgList.Remove(msg);
                else
                    throw new Exception("Message not found in path");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error deleting message file {messagePath}: {ex.Message}");
                throw;
            }
        }

        private string BuildUniqueMessageFileName()
        {
            return MessageFileExtension.BuildUniqueFileName();
        }
    }
}
