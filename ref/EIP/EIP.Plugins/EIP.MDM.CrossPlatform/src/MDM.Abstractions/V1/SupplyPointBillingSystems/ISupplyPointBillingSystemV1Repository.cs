using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointBillingSystems
{
    public interface ISupplyPointBillingSystemV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SupplyPointBillingSystemV1 Load(MdmServiceKind service, string id);
        List<SupplyPointBillingSystemV1> Search(SupplyPointBillingSystemV1Constraints constraints, SupplyPointBillingSystemV1Filters filters, TrnSearchSettingsV1 settings);
        SupplyPointBillingSystemV1 Create(MdmServiceKind service, SupplyPointBillingSystemV1 dto);
        SupplyPointBillingSystemV1 Update(MdmServiceKind service, SupplyPointBillingSystemV1 dto);
        int Delete(MdmServiceKind service, string id);
    }
}
