using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using WebLogic.Messaging;

namespace Terranova.EIP.Plugin.MDM.DAL.JmsEx
{
    //TODO [CR][TWOBEAT AXE]
    public class JmsQueuesManager
    {
        private IContext _context;
        private readonly ConcurrentDictionary<string, JmsConnection> _connections;

        public JmsQueuesManager(string providerUrl)
        {
            ProviderUrl = providerUrl;
            _connections = new ConcurrentDictionary<string, JmsConnection>();
        }

        public void Connect()
        {
            var paramMap = new Dictionary<string, Object>();

            paramMap[Constants.Context.PROVIDER_URL] = ProviderUrl;

            _context = ContextFactory.CreateContext(paramMap);
        }

        public string ProviderUrl { get; private set; }
    }
}
