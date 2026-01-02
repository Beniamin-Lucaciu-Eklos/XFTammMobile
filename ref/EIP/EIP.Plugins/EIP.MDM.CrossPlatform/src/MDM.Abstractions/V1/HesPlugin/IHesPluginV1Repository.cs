using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    public interface IHesPluginV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalHesPluginV1 Load(string warehouseDeviceId, string supplyPointMeterId);
        InternalHesPluginV1 Load(string id);
        List<InternalHesPluginV1> Search(InternalHesPluginV1Filters filters);
        InternalHesPluginV1 SearchPrimaryCompanyPlugin(string companyId);
        List<InternalHesPluginV1> SearchPrimaryCompanyPlugin(TrnStringArrayFilter companyIdItems);
        InternalHesPluginV1 Create(InternalHesPluginV1 dto);
        InternalHesPluginV1 Update(InternalHesPluginV1 dto);
        bool IsLinkedToDevices(string id);
        int Delete(string id);
        InternalHesPluginDeviceV1 CreateHesPluginDevice(InternalHesPluginDeviceV1 hesPluginDevice);
        int DeleteHesPluginForDevice(string deviceId);
        InternalHesPluginV1 LoadHesPluginForDevice(string deviceId);
    }
}
