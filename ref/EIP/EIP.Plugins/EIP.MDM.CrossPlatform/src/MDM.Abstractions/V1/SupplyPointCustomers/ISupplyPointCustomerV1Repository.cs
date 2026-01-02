using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointCustomers
{
    public interface ISupplyPointCustomerV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SupplyPointCustomerV1 Load(MdmServiceKind service, string id);
        List<SupplyPointCustomerV1> Search(SupplyPointCustomerV1Constraints constraints, SupplyPointCustomerV1Filters filters, TrnSearchSettingsV1 settings);
        SupplyPointCustomerV1 Create(MdmServiceKind service, SupplyPointCustomerV1 dto);
        SupplyPointCustomerV1 Update(MdmServiceKind service, SupplyPointCustomerV1 dto);
        int Delete(MdmServiceKind service, string id);
    }
}
