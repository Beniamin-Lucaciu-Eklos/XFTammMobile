using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    public interface IWorkForceOrdersV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalWorkForceOrderV1 Load(string id);
        InternalWorkForceOrderExtendedV1 LoadForExtended(string id);
        List<InternalWorkForceOrderV1> Search(WorkForceOrderV1Filters filters, TrnSearchSettingsV1 settings);
        List<InternalWorkForceOrderExtendedV1> SearchForExtended(WorkForceOrderV1Filters filters, TrnSearchSettingsV1 settings);
        InternalWorkForceOrderV1 Update(InternalWorkForceOrderV1 dto);
        List<InternalWorkForceOrderV1> Mark(string tag, TrnEnumArrayFilter<MdmWorkForceOrderStatus> status, TrnSearchSettingsV1 settings);
        int Unmark(List<string> tags);
        int UnmarkForCleanup(string cleanupTag);
        InternalWorkForceOrderMainV1 BuildNewWorkForceOrderMainInfo(string companyId);
        InternalWorkForceOrderV1 Create(InternalWorkForceOrderV1 dto);
        int Delete(string id);
        int UpdateStatusInfo(InternalWorkForceOrderStatusInfoV1 statusInfo);

        int UpdateExternalContent(string id, WorkForceOrderExternalContentV1 externalContent);
    }
}
