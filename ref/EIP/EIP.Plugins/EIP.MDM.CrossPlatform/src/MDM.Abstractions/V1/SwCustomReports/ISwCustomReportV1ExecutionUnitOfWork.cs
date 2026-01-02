using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports
{
    public interface ISwCustomReportV1ExecutionUnitOfWork : IReportV1UnitOfWork<ITrnConstraints, SwCustomReportV1ExecutionFilters>
    {
        ISwCustomReportV1Service SwCustomReportV1Service { get; }
    }
}
