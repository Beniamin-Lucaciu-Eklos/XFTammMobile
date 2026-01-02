using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointStatus
{
    public interface ISupplyPointStatusV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SupplyPointStatusV1 Load(MdmServiceKind service, string id);
        List<SupplyPointStatusV1> Search(SupplyPointStatusV1Constraints constraints, SupplyPointStatusV1Filters filters, TrnSearchSettingsV1 settings);
        SupplyPointStatusV1 Create(MdmServiceKind service, SupplyPointStatusV1 dto);
        SupplyPointStatusV1 Update(MdmServiceKind service, SupplyPointStatusV1 dto);
        int Delete(MdmServiceKind service, string id);
    }
}
