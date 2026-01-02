using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointContracts
{
    public interface ISupplyPointContractV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SupplyPointContractV1 Load(MdmServiceKind service, string id);
        List<SupplyPointContractV1> Search(SupplyPointContractV1Constraints constraints, SupplyPointContractV1Filters filters, TrnSearchSettingsV1 settings);
        SupplyPointContractV1 Create(MdmServiceKind service, SupplyPointContractV1 dto);
        SupplyPointContractV1 Update(MdmServiceKind service, SupplyPointContractV1 dto);
        int Delete(MdmServiceKind service, string id);
        bool AllowedToDelete(SupplyPointContractV1 dto);
    }
}
