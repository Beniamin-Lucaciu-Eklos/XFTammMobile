using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports
{
    public interface ISwCustomReportV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, SwCustomReportV1Filters>
    {
        ISwCustomReportV1Service SwCustomReportV1Service { get; }
    }
}
