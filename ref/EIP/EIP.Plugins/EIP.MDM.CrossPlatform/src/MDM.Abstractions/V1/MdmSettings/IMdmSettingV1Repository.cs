using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings
{
    public interface IMdmSettingV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        MdmSettingV1 Load(string param, string hostId);
        List<MdmSettingV1> Search(string param);
        MdmSettingV1 Create(MdmSettingV1 item);
        List<string> LoadCustomConfigurationServers(string param);
        void InvalidateConfiguration(string param, string hostId);

        List<HealthItemVirtualService> SearchActiveVirtualServiceConfiguration(string virtualServiceName);
        void SaveActiveVirtualServiceConfiguration(HealthItemVirtualService param);
        void RemoveTaskVirtualServiceConfiguration(string virtualServiceName, string taskName);
    }
}
