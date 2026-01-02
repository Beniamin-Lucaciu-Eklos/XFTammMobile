using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters
{
    public interface IWarehouseMeterV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        WarehouseMeterV1 Load(MdmServiceKind service, string id);
        List<WarehouseMeterV1> Search(WarehouseMeterV1Constraints constraints, WarehouseMeterV1Filters filters, TrnSearchSettingsV1 settings);
        WarehouseMeterV1 Create(MdmServiceKind service, WarehouseMeterV1 dto);
        WarehouseMeterV1 Update(MdmServiceKind service, WarehouseMeterV1 dto);
        WarehouseMeterV1 UpdateForErpReti(MdmServiceKind service, WarehouseMeterV1 dto);
        int Delete(MdmServiceKind service, string id);
        int DeleteForDataSet(MdmServiceKind service, List<string> idItems);
        bool AllowedToDelete(string id);
        List<MeterMainInfoV1> Search(string serialNumber, string remoteReadingId);
    }
}
