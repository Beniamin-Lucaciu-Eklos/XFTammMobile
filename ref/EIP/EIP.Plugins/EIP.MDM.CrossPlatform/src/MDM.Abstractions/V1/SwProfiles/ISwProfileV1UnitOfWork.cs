using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles
{
    public interface ISwProfileV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, SwProfileV1Filters>
    {
        ISwProfileV1Service SwProfileV1Service { get; }
    }
}
