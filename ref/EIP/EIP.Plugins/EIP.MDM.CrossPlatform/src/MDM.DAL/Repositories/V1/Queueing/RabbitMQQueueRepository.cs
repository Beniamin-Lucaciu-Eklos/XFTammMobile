using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Queueing
{
    public class RabbitMQQueueRepository : MdmV1Repository<IMdmUnitOfWork>, IQueueV1Repository
    {
        private const bool ConnectionAutomaticRecoveryEnabled = true;
        private const int ConnectionNetworkRecoveryIntervalSeconds = 15;
        private const int DisconnectionTimeoutSeconds = 10;

        private IConnection _connection = null;
        private IModel _channel = null;
        private EventingBasicConsumer _consumer = null;
        private string _queueName = null;

        public void Connect(QueueInfo queueInfo)
        {
            if (_connection != null)
                throw new Exception("Connection to RabbitMQ repository not allowed with a connection already set");

            if (queueInfo != null && queueInfo is RabbitMQQueueInfo rabbitQueueInfo)
            {
                try
                {
                    _queueName = queueInfo.QueueName;

                    Uri baseUri = new Uri(queueInfo.ServerAddress);
                    int port = baseUri.Port;
                    if (port < 0)
                        port = AmqpTcpEndpoint.UseDefaultPort;

                    string virtualHost = rabbitQueueInfo.VirtualHost;
                    if (virtualHost != null)
                    {
                        virtualHost = virtualHost.Trim();
                        if (virtualHost.Length == 0)
                            virtualHost = null;
                    }

                    ConnectionFactory factory;

                    if (virtualHost == null)
                    {
                        factory = new ConnectionFactory
                        {
                            HostName = baseUri.Host,
                            Port = port,
                            UserName = rabbitQueueInfo.QueueServiceUserName,
                            Password = rabbitQueueInfo.QueueServicePassword,
                            AutomaticRecoveryEnabled = ConnectionAutomaticRecoveryEnabled,
                            NetworkRecoveryInterval = TimeSpan.FromSeconds(ConnectionNetworkRecoveryIntervalSeconds)
                        };
                    }
                    else
                    {
                        factory = new ConnectionFactory
                        {
                            HostName = baseUri.Host,
                            Port = port,
                            VirtualHost = virtualHost,
                            UserName = rabbitQueueInfo.QueueServiceUserName,
                            Password = rabbitQueueInfo.QueueServicePassword,
                            AutomaticRecoveryEnabled = ConnectionAutomaticRecoveryEnabled,
                            NetworkRecoveryInterval = TimeSpan.FromSeconds(ConnectionNetworkRecoveryIntervalSeconds)
                        };
                    }

                    _connection = factory.CreateConnection();

                    CreateChannel(queueInfo.QueueName);

                    var message = $"Connected to Rabbit MQ queue: {queueInfo.QueueName} at server {queueInfo.ServerAddress} (VirtualHost: ${rabbitQueueInfo.VirtualHost})";
                    UnitOfWork.Logger.WriteInfo(message);
                }
                catch (Exception ex)
                {
                    _connection = null;
                    _channel = null;

                    var message = $"Error connecting to Rabbit MQ queue: {queueInfo.QueueName} at server {queueInfo.ServerAddress} (VirtualHost: ${rabbitQueueInfo.VirtualHost}): {ex.Message}";
                    UnitOfWork.Logger.WriteError(ex, message);
                    throw new Exception(message);
                }
            }
            else
            {
                throw new Exception($"Unexpected queue info while connecting to Rabbit MQ server: {queueInfo?.ServerAddress} for queue: {queueInfo?.QueueName}");
            }
        }

        public void Subscribe(string queueName, Action<string> messageProcessor)
        {
            try
            {
                if (_connection == null)
                    throw new Exception("Missing Rabbit MQ connection");

                if (_channel == null)
                    throw new Exception("Missing Rabbit MQ channel");

                if (_consumer != null)
                    throw new Exception("Rabbit MQ consumer already set");

                _consumer = new EventingBasicConsumer(_channel);

                _consumer.Received += (model, ea) =>
                {
                    try
                    {
                        var body = ea.Body.ToArray();
                        var receivedMessage = Encoding.UTF8.GetString(body);

                        messageProcessor(receivedMessage);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError($"Error processing received message: {ex.Message}");
                    }
                };

                _channel.BasicConsume(queue: queueName, autoAck: true, consumer: _consumer);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot Subscribe to Rabbit MQ: {ex.Message}");
                throw ex;
            }
        }

        public void Unsubscribe()
        {
            if (_connection != null && _channel != null && _consumer != null)
            {
                var errors = 0;
                var lastErrorDescription = string.Empty;
                foreach (var consumerTag in _consumer.ConsumerTags)
                {
                    try
                    {
                        _channel.BasicCancel(consumerTag);
                    }
                    catch (Exception ex)
                    {
                        errors++;
                        lastErrorDescription = ex.Message;
                        // try all tags
                    }
                }

                _consumer = null;

                if (errors > 0)
                {
                    var msg = $"Cannot Unsubscribe from Rabbit MQ ({errors} consumer tags). Last error: {lastErrorDescription}";
                    UnitOfWork.Logger.WriteError(msg);
                    throw new Exception(msg);
                }
            }
        }

        public void Send(string message)
        {
            var props = _channel.CreateBasicProperties();
            props.Persistent = true;

            var body = Encoding.UTF8.GetBytes(message);
            _channel.BasicPublish(exchange: string.Empty,
                                  routingKey: _queueName,
                                  basicProperties: props,
                                  body: body);
        }

        public void Disconnect()
        {
            try
            {
                if (_connection != null && _consumer != null)
                {
                    Unsubscribe();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteWarning(ex, $"Error while unsubscribing before Rabbit MQ disconnection: {ex.Message}");

                // disconnect anyway
            }

            try
            {
                if (_connection != null)
                {
                    _connection.Close(TimeSpan.FromSeconds(DisconnectionTimeoutSeconds));
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error while disconnecting from Rabbit MQ: {ex.Message}");
                throw;
            }
            finally
            {
                _consumer = null;
                _channel = null;
                _connection = null;
                _queueName = null;
            }
        }

        private void CreateChannel(string queueName)
        {
            if (_connection == null)
                throw new Exception("Cannot create a Rabbit MQ channel without connection");

            if (queueName.IsNullOrWhiteSpace())
                throw new Exception("Cannot create a channel with empty name");

            if (_channel != null)
                throw new Exception($"Cannot create a Rabbit MQ channel as it was already created for queue {queueName}");

            _channel = _connection.CreateModel();
            _channel.QueueDeclarePassive(queue: queueName);

            //_channel.QueueDeclare(queue: queueName,
            //                      durable: true,
            //                      exclusive: false,
            //                      autoDelete: false,
            //                      arguments: null);
        }
    }
}
