using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs
{
    public interface IWorkOrderLogV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalWorkOrderLogV1 Create(InternalWorkOrderLogV1 dto);

        List<InternalWorkOrderLogV1> Search(WorkOrderLogV1Constraints constraints, WorkOrderLogV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
