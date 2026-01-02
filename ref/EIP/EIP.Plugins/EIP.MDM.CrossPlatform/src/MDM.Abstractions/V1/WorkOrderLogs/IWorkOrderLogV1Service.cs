using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public interface IWorkOrderLogV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForApi(WorkOrderLogV1Constraints constraints, WorkOrderLogV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(WorkOrderLogV1Constraints constraints, WorkOrderLogV1Filters filters, TrnReportSettingsV1 settings);

        void ValidateSearchConstraints(WorkOrderLogV1Constraints constraints);

        void ValidateSearchFilters(WorkOrderLogV1Filters filters);
    }
}
