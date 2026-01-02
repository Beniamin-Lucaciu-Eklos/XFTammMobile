using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwChangeLogs
{
    public interface ISwChangeLogV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, SwChangeLogV1Filters>
    {
        ISwChangeLogV1Service SwChangeLogV1Service { get; }
    }
}
