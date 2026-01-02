using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations
{
    public interface ISwModuleActivationInfoV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, SwModuleActivationInfoV1Filters>
    {
        ISwModuleActivationInfoV1Service SwModuleActivationInfoV1Service { get; }
    }
}
