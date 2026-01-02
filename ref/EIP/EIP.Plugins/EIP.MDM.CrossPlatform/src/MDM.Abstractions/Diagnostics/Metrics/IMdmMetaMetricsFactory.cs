using Terranova.CrossPlatform.Core.Abstractions.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmMetaMetricsFactory : ITrnMetaMetricsFactory
    {
        new IMdmMetaMetrics Build();
    }
}