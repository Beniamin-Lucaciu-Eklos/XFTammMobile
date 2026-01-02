using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConditions
{
    public interface ISupplyPointConditionV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SupplyPointConditionV1 Load(MdmServiceKind service, string id);
        List<SupplyPointConditionV1> Search(SupplyPointConditionV1Constraints constraints, SupplyPointConditionV1Filters filters, TrnSearchSettingsV1 settings);
        SupplyPointConditionV1 Create(MdmServiceKind service, SupplyPointConditionV1 dto, SupplyPointMainInfoV1 supplyPoint);
        SupplyPointConditionV1 Update(MdmServiceKind service, SupplyPointConditionV1 dto);
        int Delete(MdmServiceKind service, string id);
    }
}
