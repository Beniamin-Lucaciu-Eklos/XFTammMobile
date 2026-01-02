using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures
{
    public interface ISwFeatureV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, SwFeatureV1Filters>
    {
        ISwFeatureV1Service SwFeatureV1Service { get; }
    }
}
