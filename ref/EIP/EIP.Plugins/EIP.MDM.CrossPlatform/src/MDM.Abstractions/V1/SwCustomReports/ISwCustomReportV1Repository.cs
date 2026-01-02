using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports
{
    public interface ISwCustomReportV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SwCustomReportV1 Load(string id);

        List<SwCustomReportV1> Search(SwCustomReportV1Filters filters, TrnSearchSettingsV1 settings);

        IEnumerable<dynamic> SearchForCustomReport(SwCustomReportV1ExecutionFilters filters, TrnSearchSettingsV1 settings);
    }
}
