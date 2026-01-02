using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules
{
    public interface ISwModuleV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, SwModuleV1Filters>
    {
        ISwModuleV1Service SwModuleV1Service { get; }
    }
}
