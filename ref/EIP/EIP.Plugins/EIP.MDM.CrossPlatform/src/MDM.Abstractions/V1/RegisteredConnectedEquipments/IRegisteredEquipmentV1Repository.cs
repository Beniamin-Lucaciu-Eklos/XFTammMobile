using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredConnectedEquipments
{
    public interface IRegisteredConnectedEquipmentV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        RegisteredConnectedEquipmentV1 Load(MdmServiceKind service, string id);
        List<RegisteredConnectedEquipmentV1> Search(RegisteredConnectedEquipmentV1Constraints constraints, RegisteredConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
