namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations
{
    public class RabbitMQQueueInfo : QueueInfo
    {
        public string VirtualHost { get; protected set; }
        public string QueueServiceUserName { get; protected set; }
        public string QueueServicePassword { get; protected set; }

        public RabbitMQQueueInfo(string companyInternalId, string name, string address, string virtualHost, string usr, string pwd)
        {
            CompanyInternalId = companyInternalId;
            QueueName = name;
            ServerAddress = address;
            VirtualHost = virtualHost;
            QueueServiceUserName = usr;
            QueueServicePassword = pwd;
        }
    }
}
