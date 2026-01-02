using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Diagnostics.Metrics
{
    public interface IMetricsV1Service : IMdmService<IMdmUnitOfWork>
    {
        void UpdateMetaMetricsCounters();
        void RecreateExporters();
        void AddZeroToMetricsCounters();
    }
}
