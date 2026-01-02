using RabbitMQ.Client;
using System;
using System.Text;
using System.Threading.Tasks;

namespace RabbitMQClient
{
    public class RabbitRepo : IRabbitRepo
    {
        private const bool ConnectionAutomaticRecoveryEnabled = true;
        private const int ConnectionNetworkRecoveryIntervalSeconds = 15;
        private const int DisconnectionTimeoutSeconds = 10;

        private IConnection _connection = null;

        public bool IsConnected() => _connection != null;

        public async Task<string> Connect(string serverAddress, string virtualHost, string userName, string password, string queueName)
        {
            if (_connection != null)
                throw new Exception("Already connected");

            Uri baseUri = null;
            int port = AmqpTcpEndpoint.UseDefaultPort;
            try
            {
                baseUri = new Uri(serverAddress);
                port = baseUri.Port;
                if (port < 0)
                    port = AmqpTcpEndpoint.UseDefaultPort;
            }
            catch (Exception ex)
            {
                throw new Exception($"Invalid URL/port in server address: {ex.Message}");
            }

            if (virtualHost != null)
            {
                virtualHost = virtualHost.Trim();
                if (virtualHost.Length == 0)
                    virtualHost = null;
            }

            try
            {
                ConnectionFactory factory;

                if (virtualHost == null)
                {
                    factory = new ConnectionFactory
                    {
                        HostName = baseUri.Host,
                        Port = port,
                        UserName = userName,
                        Password = password,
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
                        UserName = userName,
                        Password = password,
                        AutomaticRecoveryEnabled = ConnectionAutomaticRecoveryEnabled,
                        NetworkRecoveryInterval = TimeSpan.FromSeconds(ConnectionNetworkRecoveryIntervalSeconds)
                    };
                }

                var errMsg = await Task.Run(() =>
                {
                    try
                    {
                        _connection = factory.CreateConnection();
                    }
                    catch (Exception ex)
                    {
                        return ex.Message;
                    }
                    return null;
                }).ConfigureAwait(true);

                if (errMsg != null)
                    return errMsg;

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Cannot connect to queue {queueName}: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            try
            {
                if (_connection != null)
                {
                    _connection.Close(TimeSpan.FromSeconds(DisconnectionTimeoutSeconds));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while disconnecting from Rabbit MQ: {ex.Message}");
            }
            finally
            {
                _connection = null;
            }
        }

        public string Receive(string queueName)
        {
            if (_connection == null)
                return null;

            byte[] body = null;
            using (var channel = CreateChannel(queueName))
            {
                var data = channel.BasicGet(queueName, true);
                if (data == null)
                    return null;

                body = data.Body.ToArray();
            }

            var message = System.Text.Encoding.UTF8.GetString(body);

            return message;
        }

        public void Send(string queueName, string message)
        {
            if (_connection == null)
                return;

            using (var channel = CreateChannel(queueName))
            {
                var body = Encoding.UTF8.GetBytes(message);

                var props = channel.CreateBasicProperties();
                props.Persistent = true;

                channel.BasicPublish(exchange: string.Empty,
                     routingKey: queueName,
                     basicProperties: props,
                     body: body);
            }
        }

        private IModel CreateChannel(string queueName)
        {
            if (_connection == null)
                throw new Exception("Cannot create a Rabbit MQ channel without connection");

            if (queueName == null || queueName == string.Empty)
                throw new Exception("Cannot create a channel with empty name");

            IModel channel = _connection.CreateModel();
            channel.QueueDeclarePassive(queue: queueName);
            //channel.QueueDeclare(queue: queueName,
            //                      durable: true,
            //                      exclusive: false,
            //                      autoDelete: false,
            //                      arguments: null);

            return channel;
        }
    }
}
