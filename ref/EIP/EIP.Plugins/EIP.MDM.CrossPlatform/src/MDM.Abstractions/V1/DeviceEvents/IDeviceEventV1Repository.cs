using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    public interface IDeviceEventV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<DeviceEventV1> Search(DeviceEventV1Constraints constraints, DeviceEventV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
