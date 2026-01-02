using Terranova.EIP.Plugin.MDM.Abstractions.V1.JmsEx;

namespace Terranova.EIP.Plugin.MDM.DAL.JmsEx
{
    //TODO [CR][TWOBEAT AXE]
    public class JmsConnection : IJmsConnection
    {
        public JmsConnection(string connectionFactory)
        {
            ConnectionFactory = connectionFactory;
        }

        public string ConnectionFactory { get; private set; }
    }
}
