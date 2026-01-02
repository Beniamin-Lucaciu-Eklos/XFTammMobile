using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConnectedEquipments
{
    public interface ISupplyPointConnectedEquipmentV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SupplyPointConnectedEquipmentV1 Load(MdmServiceKind service, string id);
        List<SupplyPointConnectedEquipmentV1> Search(SupplyPointConnectedEquipmentV1Constraints constraints, SupplyPointConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings);
        SupplyPointConnectedEquipmentV1 Create(MdmServiceKind service, SupplyPointConnectedEquipmentV1 dto);
        SupplyPointConnectedEquipmentV1 Update(MdmServiceKind service, SupplyPointConnectedEquipmentV1 dto);
        int Delete(MdmServiceKind service, string id);
    }
}
