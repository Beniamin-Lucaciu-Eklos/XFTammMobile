using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues
{
    public class TestQueueRepository : MdmV1Repository<IMdmUnitOfWork>, IQueueV1Repository
    {
        public static readonly string MessagePrefix = "This is the test message number ";

        public List<string> SentMessages = new();
        public string QueueName { get; private set; }

        private int MessageAvailableIntervalMsec { get; set; }
        private int NMessagesToPublish { get; set; }

        private bool IsConnected { get; set; } = false;

        private object _lockSubscribed = new object();
        private bool _isSubscribed = false;
        private bool _sendFail = false;

        private Task _subscriptionTask = null;

        public TestQueueRepository(int messageAvailableIntervalMsec, int nMessagesToPublish, bool sendFail = false)
        {
            MessageAvailableIntervalMsec = messageAvailableIntervalMsec;
            NMessagesToPublish = nMessagesToPublish;
            _sendFail = sendFail;
        }

        public void Connect(QueueInfo queueInfo)
        {
            IsConnected = true;
            QueueName = queueInfo.QueueName;
            SentMessages.Clear();
        }

        public void Subscribe(string queueName, Action<string> messageProcessor)
        {
            try
            {
                if (!IsConnected)
                    throw new Exception("Missing Test connection");

                if (IsSubscribed())
                    throw new Exception("Test queue consumer already set");

                SetSubscribed(true);

                _subscriptionTask = Task.Run(() =>
                {
                    var lastMsgDate = DateTime.Now;
                    var nMessage = 1;

                    while (IsSubscribed())
                    {
                        Task.Delay(10);

                        if (nMessage > NMessagesToPublish)
                            continue;

                        var now = DateTime.Now;
                        if (now - lastMsgDate >= TimeSpan.FromMilliseconds(MessageAvailableIntervalMsec))
                        {
                            lastMsgDate = now;
                            messageProcessor($"{MessagePrefix}{nMessage}");
                            nMessage++;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot Subscribe to Test queue: {ex.Message}");
                throw ex;
            }
        }

        public void Unsubscribe()
        {
            if (IsConnected && IsSubscribed())
            {
                SetSubscribed(false);
                _subscriptionTask.Wait();
            }
             _subscriptionTask = null;
        }

        public void Send(string message)
        {
            if (_sendFail)
                throw new Exception($"Test exception during {nameof(Send)} in {nameof(TestQueueRepository)}");

            SentMessages.Add(message);
        }

        public void Disconnect()
        {
            try
            {
                if (IsConnected && IsSubscribed())
                {
                    Unsubscribe();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteWarning(ex, $"Error while unsubscribing before Test queue disconnection: {ex.Message}");

                // disconnect anyway
            }

            IsConnected = false;
        }

        private bool IsSubscribed()
        {
            bool result;
            lock (_lockSubscribed)
            {
                result = _isSubscribed;
            }
            return result;
        }

        private void SetSubscribed(bool isSubscribed)
        {
            lock (_lockSubscribed)
            {
                _isSubscribed = isSubscribed;
            }
        }
    }
}
