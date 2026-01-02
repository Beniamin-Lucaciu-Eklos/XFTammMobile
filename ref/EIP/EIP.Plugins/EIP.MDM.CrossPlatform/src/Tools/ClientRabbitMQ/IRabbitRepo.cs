using System.Threading.Tasks;

namespace RabbitMQClient
{
    public interface IRabbitRepo
    {
        Task<string> Connect(string serverAddress, string virtualHost, string userName, string password, string queueName);
        void Disconnect();
        string Receive(string queueName);
        bool IsConnected();
        void Send(string queueName, string message);
    }
}