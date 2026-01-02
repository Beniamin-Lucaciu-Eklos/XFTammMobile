using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments
{
    public interface IWarehouseConnectedEquipmentV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        WarehouseConnectedEquipmentV1 Load(MdmServiceKind service, string id);
        List<WarehouseConnectedEquipmentV1> Search(WarehouseConnectedEquipmentV1Constraints constraints, WarehouseConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings);
        WarehouseConnectedEquipmentV1 CreateSim(MdmServiceKind service, WarehouseConnectedEquipmentV1 dto);
        WarehouseConnectedEquipmentV1 UpdateSim(MdmServiceKind service, WarehouseConnectedEquipmentV1 dto);
        bool AllowedToDelete(string id);
        int Delete(MdmServiceKind service, string id);
        int DeleteForDataSet(MdmServiceKind service, List<string> idItems);
    }
}
