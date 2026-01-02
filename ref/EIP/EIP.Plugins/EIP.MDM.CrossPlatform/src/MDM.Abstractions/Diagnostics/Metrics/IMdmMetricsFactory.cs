using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmMetricsFactory : ITrnMetricsFactory
    {
        new IMdmMetrics Build();
    }
}