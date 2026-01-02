using System;
using System.Collections.Concurrent;
using WebLogic.Messaging;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.JMS
{
    //TODO [CR][TWOBEAT AXE]
    public class JmsConnectionInfoAx
    {
        public string ProviderUrl { get; set; }
        public string ConnectionFactory { get; set; }

        private Func<string, IContext> _getContext;

        public JmsConnectionInfoAx(Func<string, IContext> getContext, string providerUrl, string connectionFactory)
        {
            _getContext = getContext;
            ProviderUrl = providerUrl;
            ConnectionFactory = connectionFactory;
            Sessions = new ConcurrentDictionary<string, ISession>();
            Consumers = new ConcurrentDictionary<string, IMessageConsumer>();
        }

        public void AddSession(string queueName)
        {
            if (Connection == null)
                CreateConnection();

            if (!Sessions.ContainsKey(queueName))
                Sessions[queueName] = Connection.CreateSession(Constants.SessionMode.AUTO_ACKNOWLEDGE);
        }

        public void AddConsumer(string queueName)
        {
            IContext context = _getContext(ProviderUrl);

            if (Connection == null)
                CreateConnection(context);

            IQueue queue = (IQueue)context.LookupDestination(queueName);

            AddSession(queueName);

            if (!Consumers.ContainsKey(queueName))
                Consumers[queueName] = Sessions[queueName].CreateConsumer(queue);
        }

        public void CreateConnection()
        {
            IContext context = _getContext(ProviderUrl);
            CreateConnection(context);
        }

        private void CreateConnection(IContext context)
        {
            IConnectionFactory cf = context.LookupConnectionFactory(ConnectionFactory);
            Connection = cf.CreateConnection();
            Connection.Start();
        }

        public IConnection Connection { get; private set; }

        public ConcurrentDictionary<string, ISession> Sessions { get; private set; }

        public ConcurrentDictionary<string, IMessageConsumer> Consumers { get; private set; }
    }
}