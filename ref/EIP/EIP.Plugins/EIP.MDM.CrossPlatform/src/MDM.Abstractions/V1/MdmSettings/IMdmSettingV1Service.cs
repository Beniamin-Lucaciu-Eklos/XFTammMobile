using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings
{
    public interface IMdmSettingV1Service : IMdmService<IMdmUnitOfWork>
    {
        List<MdmSettingV1> Search(string param);
        MdmSettingV1 Load(string param, string hostId);
        MdmSettingV1 Create(MdmSettingV1 item);

        Dictionary<string, string> GetConfigurationByHostIdOrDefault(string param, string hostId);
        T GetConfigurationByHostIdOrDefault<T>(string param, string hostId);

        List<HealthItemVirtualService> SearchActiveVirtualServiceConfiguration(string virtualServiceName);
        void SaveActiveVirtualServiceConfiguration(HealthItemVirtualService param);
        void RemoveTaskVirtualServiceConfiguration(string virtualServiceName);
        void RemoveTaskVirtualServiceConfiguration(string virtualServiceName, string taskName);
        List<string> GetCustomVirtualServiceConfigurationServers(string virtualServiceName);

        EipAuthenticationConfigurationV1 LoadEipAuthenticationParameters(bool decryptPassword);
        void SaveEipAuthenticationParameters(EipAuthenticationConfigurationV1 authConfiguration);

        MdmMetricsSettings LoadMetricsSettings(string hostId);
        void ReloadMetricsSettingsIfNeeded(string hostId);
        void SaveMetricsSettings(MdmMetricsSettings settings, string hostId);
        List<string> GetCustomMetricsConfigurationServers();
        void InvalidateMetricsSettings(string hostId);

        MdmTracesSettings LoadTracesSettings(string hostId = MdmConstants.AllHostsId);
        InternalMdmTracesSettingsOutcomeV1 TryLoadTracesSettings(string hostId = MdmConstants.AllHostsId);
        void ReloadTracesSettingsIfNeeded(string hostId = MdmConstants.AllHostsId);
        void SaveTracesSettings(MdmTracesSettings settings, string hostId, bool disableSavedConfiguration = false);

        MdmHealthSettings LoadHealthSettings(string hostId = MdmConstants.AllHostsId);
        InternalMdmHealthSettings TryLoadHealthSettings(string hostId = MdmConstants.AllHostsId);
        void ReloadHealthSettingsIfNeeded(string hostId = MdmConstants.AllHostsId);
    }
}