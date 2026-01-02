using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication
{
    public class HesCommandFactoryV1 : IHesCommandFactoryV1
    {
        private Dictionary<string, ICommandV1HesRepository> repositoriesByPlugin = new();

        public ICommandV1HesRepository CreateHesCommandRepository(InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow)
        {
            if (plugin == null || plugin.Id.IsNullOrWhiteSpace())
                throw new TrnCriticalException($"{nameof(CreateHesCommandRepository)}: No plugin provided!");

            if (repositoriesByPlugin.ContainsKey(plugin.Id))
                return repositoriesByPlugin[plugin.Id];

            switch (plugin.Kind)
            {
                case MdmHesPluginKind.Terranova:
                    repositoriesByPlugin.Add(plugin.Id, new CommandV1HesTerranovaRepository(plugin, uow));
                    break;

                case MdmHesPluginKind.EnelTwoBeat:
                    repositoriesByPlugin.Add(plugin.Id, new CommandV1HesEnelTwoBeatRepository(plugin, uow));
                    break;

                default:
                    throw new TrnNotSupportedException($"{nameof(CreateHesCommandRepository)}: Device commands on Hes {plugin.Kind} not supported!");
            }

            if (!repositoriesByPlugin.ContainsKey(plugin.Id))
                throw new TrnCriticalException($"{nameof(CreateHesCommandRepository)}: plugin {plugin.Kind} not found!");

            return repositoriesByPlugin[plugin.Id];
        }
    }
}
