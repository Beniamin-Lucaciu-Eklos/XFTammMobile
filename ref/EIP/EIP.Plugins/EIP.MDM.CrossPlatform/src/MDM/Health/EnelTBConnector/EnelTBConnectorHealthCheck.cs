using DBEnum;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;

namespace Terranova.EIP.Plugin.MDM.Health
{
    public class EnelTBConnectorHealthCheck : MDMBaseHealthCheck
    {
        public override string HealthName => this.GetType().Name;
        public override string[] TagList => new string[] { MDMHealthParameters.HealthTag.EnelTBConnector.GetDBDescription() };

        public override string HealthServiceKey => MdmHealthServiceKeys.EnelTBConnectorServiceName;
    }
}
