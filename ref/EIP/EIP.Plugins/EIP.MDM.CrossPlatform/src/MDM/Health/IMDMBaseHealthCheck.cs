using Terranova.EIP.Model.Health;

namespace Terranova.EIP.Plugin.MDM.Health
{
    public interface IMDMBaseHealthCheck : IHealthCheck
    {
        string HealthName { get; }
        string[] TagList { get; }

        string HealthServiceKey { get; }
    }
}
