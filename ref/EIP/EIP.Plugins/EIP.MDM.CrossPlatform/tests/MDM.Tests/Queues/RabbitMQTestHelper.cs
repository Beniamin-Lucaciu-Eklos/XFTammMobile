using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues
{
    public class RabbitMQTestHelper
    {
        public static async Task PublishMessages(RabbitMQQueueInfo queueInfo, int nMessages, int delayMs, List<string> messages = null)
        {
            var uri = new Uri(queueInfo.ServerAddress);

            var factory = new ConnectionFactory { HostName = uri.Host, Port = uri.Port, UserName = queueInfo.QueueServiceUserName, Password = queueInfo.QueueServicePassword };
            using (var connection = factory.CreateConnection())
            using (var channel = connection.CreateModel())
            {
                channel.QueueDeclare(queue: queueInfo.QueueName,
                                     durable: true,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);

                if (messages == null)
                {
                    var props = channel.CreateBasicProperties();
                    props.Persistent = true;

                    for (int idx = 1; idx <= nMessages; idx++)
                    {
                        var body = Encoding.UTF8.GetBytes($"{TestQueueRepository.MessagePrefix}{idx}");
                        channel.BasicPublish(exchange: string.Empty,
                                             routingKey: queueInfo.QueueName,
                                             basicProperties: props,
                                             body: body);

                        await Task.Delay(delayMs);
                    }
                }
                else
                {
                    var props = channel.CreateBasicProperties();
                    props.Persistent = true;

                    foreach (var message in messages)
                    {
                        var body = Encoding.UTF8.GetBytes(message);
                        channel.BasicPublish(exchange: string.Empty,
                                             routingKey: queueInfo.QueueName,
                                             basicProperties: props,
                                             body: body);

                        await Task.Delay(delayMs);
                    }
                }
            }
        }

        public static void ReceiveMessages(RabbitMQQueueInfo queueInfo, List<string> expectedMessages)
        {
            var receivedMsgs = new ConcurrentQueue<string>();
            var nExpectedMsgs = expectedMessages.Count;

            var uri = new Uri(queueInfo.ServerAddress);

            var factory = new ConnectionFactory { HostName = uri.Host, Port = uri.Port, UserName = queueInfo.QueueServiceUserName, Password = queueInfo.QueueServicePassword };
            using (var connection = factory.CreateConnection())
            using (var channel = connection.CreateModel())
            {
                channel.QueueDeclare(queue: queueInfo.QueueName,
                                     durable: true,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);

                var consumer = new EventingBasicConsumer(channel);

                consumer.Received += (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var receivedMessage = Encoding.UTF8.GetString(body);
                    receivedMsgs.Enqueue(receivedMessage);
                };

                channel.BasicConsume(queue: queueInfo.QueueName, autoAck: true, consumer: consumer);

                try
                {
                    while (receivedMsgs.Count < nExpectedMsgs)
                    {
                        Task.Delay(100);
                    }

                    Assert.Equal(nExpectedMsgs, receivedMsgs.Count);
                    foreach (var msg in expectedMessages)
                    {
                        Assert.Single(receivedMsgs.Where(x => x == msg));
                    }
                }
                finally
                {
                    foreach (var tag in consumer.ConsumerTags)
                        channel.BasicCancel(tag);

                    connection.Close();
                }
            }
        }
    }
}
