using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters
{
    public interface IRegisteredMeterV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        RegisteredMeterV1 Load(MdmServiceKind service, string id);
        List<RegisteredMeterV1> Search(MdmServiceKind service, RegisteredMeterV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
