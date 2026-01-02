using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointPlants
{
    public interface ISupplyPointPlantV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SupplyPointPlantV1 Load(MdmServiceKind service, string id);
        List<SupplyPointPlantV1> Search(SupplyPointPlantV1Constraints constraints, SupplyPointPlantV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
