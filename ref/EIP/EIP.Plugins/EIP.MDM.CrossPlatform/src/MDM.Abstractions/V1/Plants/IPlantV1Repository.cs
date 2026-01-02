using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants
{
    public interface IPlantV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        PlantV1 Load(MdmServiceKind service, string id);
        List<PlantV1> Search(PlantV1Constraints constraints, PlantV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
