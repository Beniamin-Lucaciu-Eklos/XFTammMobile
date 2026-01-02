using DBEnum;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;

namespace Terranova.EIP.Plugin.MDM.Health
{
    public class IBMConnectorHealthCheck : MDMBaseHealthCheck
    {
        public override string HealthName => this.GetType().Name;
        public override string[] TagList => new string[] { MDMHealthParameters.HealthTag.IBMConnector.GetDBDescription() };

        public override string HealthServiceKey => MdmHealthServiceKeys.IBMConnectorServiceName;
    }
}
