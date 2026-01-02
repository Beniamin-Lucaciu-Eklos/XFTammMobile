using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Hes
{
    public class HesDeviceFactoryV1 : IHesFactoryV1
    {
        Dictionary<string, IHesDeviceV1Repository> repositoriesByPlugin = new();

        public IHesDeviceV1Repository CreateHesDeviceRepository(InternalHesPluginV1 plugin, IMdmUnitOfWork uow)
        {
            if (plugin == null || string.IsNullOrWhiteSpace(plugin?.Id))
                throw new TrnCriticalException($"{nameof(CreateHesDeviceRepository)}: No plugin provided!");

            if (plugin != null)
            {
                if (repositoriesByPlugin.ContainsKey(plugin.Id))
                    return repositoriesByPlugin[plugin.Id];

                var settings = new MdmWCFHesMeterKeyClientSettings()
                {
                    Address = plugin.PrimaryAddress,
                };

                switch (plugin.Kind)
                {
                    case MdmHesPluginKind.Terranova:
                        repositoriesByPlugin.Add(plugin.Id, new HesDeviceV1TerranovaRepository(settings.Address, uow));
                        break;

                    case MdmHesPluginKind.EnelTwoBeat:
                    default:
                        throw new TrnNotSupportedException($"{nameof(CreateHesDeviceRepository)}: Device saving on Hes {plugin.Kind} not supported!");
                }
            }

            if (!repositoriesByPlugin.ContainsKey(plugin.Id))
                throw new TrnCriticalException($"{nameof(CreateHesDeviceRepository)}: plugin {plugin.Kind} not found!");

            return repositoriesByPlugin[plugin.Id];
        }
    }
}
