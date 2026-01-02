using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.JMS;
using WebLogic.Messaging;

namespace Terranova.EIP.Plugin.MDM.DAL.JMS
{
    //TODO [CR][TWOBEAT AXE]
    public class JmsConnectionManagerAx
    {
        private readonly ITrnLogger _logger;
        private readonly ConcurrentDictionary<string, IContext> _contexts;
        private readonly ConcurrentDictionary<string, JmsConnectionInfoAx> _connections;
        private readonly IMdmCommunicationsTracesServices _communicationsTraces;
        private readonly MdmCommunicationsTraceExternalSystem _externalSystem;

        public JmsConnectionManagerAx(ITrnLogger logger, IMdmCommunicationsTracesServices communicationsTraces, MdmCommunicationsTraceExternalSystem externalSystem)
        {
            _logger = logger;
            _communicationsTraces = communicationsTraces;
            _externalSystem = externalSystem;
            _contexts = new ConcurrentDictionary<string, IContext>();
            _connections = new ConcurrentDictionary<string, JmsConnectionInfoAx>();
        }

        public IContext CreateOrGetContext(string providerUrl)
        {
            IContext context = _contexts.GetOrAdd(providerUrl, key =>
            {
                IDictionary<string, Object> paramMap = new Dictionary<string, Object>();
                paramMap[Constants.Context.PROVIDER_URL] = providerUrl;
                return ContextFactory.CreateContext(paramMap);
            });

            return context;
        }

        public void AddConnection(string connectionKey, JmsConnectionInfoAx jmsConnection)
        {
            if (jmsConnection.Connection == null)
                jmsConnection.CreateConnection();

            _connections.TryAdd(connectionKey, jmsConnection);
        }

        public IMessage Receive(string connectionKey, string queueName, long? timeout)
        {
            try
            {
                JmsConnectionInfoAx jmsConnection = _connections[connectionKey];

                jmsConnection.AddConsumer(queueName);

                IMessage message = jmsConnection.Consumers[queueName].Receive(timeout ?? 0);
                return message;
            }
            catch (Exception ex)
            {
                throw new TrnCommunicationException(ex.Message, ex);
            }
        }

        public string GetProviderUrl(string connectionKey, string queueName)
        {
            try
            {
                return _connections[connectionKey].ProviderUrl;
            }
            catch
            {
                return string.Empty;
            }
        }

        public string GetConnectionKeyOrDefault(string connectionKey)
        {
            return _connections.ContainsKey(connectionKey) ? connectionKey : _connections.First().Key;
        }

        //MDM Two Beat Send 
        public void Send(string connectionKey, string queueName, string xmlMessage)
        {
            var outcome = true;
            var errorMessage = string.Empty;
            var address = string.Empty;
            DateTime? timestamp = null;

            try
            {
                IMessageProducer producer = null;
                try
                {
                    JmsConnectionInfoAx jmsConnection = _connections[connectionKey];

                    address = jmsConnection.ProviderUrl;
                    var context = CreateOrGetContext(jmsConnection.ProviderUrl);

                    IQueue queue = (IQueue)context.LookupDestination(queueName);

                    jmsConnection.AddSession(queueName);

                    producer = jmsConnection.Sessions[queueName].CreateProducer(queue);
                    producer.DeliveryMode = Constants.DeliveryMode.PERSISTENT;

                    ITextMessage sendMessage = jmsConnection.Sessions[queueName].CreateTextMessage(xmlMessage);
                    sendMessage.JMSCorrelationID = Guid.NewGuid().ToString();

                    producer.Send(sendMessage);
                    timestamp = DateTime.Now;
                }
                finally
                {
                    producer?.Close();
                }
            }
            catch (Exception ex)
            {
                outcome = false;
                errorMessage = ex.Message;
                throw new TrnCommunicationException(ex.Message, ex);
            }
            finally
            {
                _communicationsTraces.TraceQueueSentMessage(outcome, errorMessage, _externalSystem, timestamp, connectionKey, queueName, address, xmlMessage);
            }
        }

        public async Task CloseAllAsync(CancellationToken cancellationToken)
        {
            foreach (var connection in _connections)
            {
                try
                {
                    _connections[connection.Key].Connection?.Close();
                    await Task.Delay(100, cancellationToken).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    _logger.WriteError(ex, $"Error on closing connection {connection.Key}");
                }
            }

            foreach (var context in _contexts)
            {
                try
                {
                    context.Value.CloseAll();
                    await Task.Delay(100, cancellationToken).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    _logger.WriteError(ex);
                }
            }
        }
    }
}