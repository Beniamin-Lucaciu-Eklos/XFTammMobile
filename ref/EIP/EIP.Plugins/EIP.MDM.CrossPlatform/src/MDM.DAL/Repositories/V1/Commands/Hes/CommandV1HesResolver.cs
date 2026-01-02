using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes
{
    public static class CommandV1HesResolver
    {
        private static Dictionary<MdmHesPluginKind, Func<InternalHesPluginMainInfoV1, IMdmUnitOfWork, ICommandV1HesRepository>> _commandV1HesRepositoryFactory = new()
        {
            { MdmHesPluginKind.Terranova, (InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow) => new CommandV1HesTerranovaRepository(plugin, uow) },
            { MdmHesPluginKind.EnelTwoBeat, (InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow) => new CommandV1HesEnelTwoBeatRepository(plugin, uow) },
            { MdmHesPluginKind.Atlantica, (InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow) => new CommandV1HesStandardIntegrationRepository(plugin, uow) },
            { MdmHesPluginKind.Zecca, (InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow) => new CommandV1HesStandardIntegrationRepository(plugin, uow) },
            { MdmHesPluginKind.IBM, (InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow) => new CommandV1HesStandardIntegrationRepository(plugin, uow) }
        };

        public static void SetRepository(MdmHesPluginKind plugin, Func<InternalHesPluginMainInfoV1, ITrnUnitOfWork, ICommandV1HesRepository> factory)
        {
            _commandV1HesRepositoryFactory[plugin] = factory;
        }

        public static ICommandV1HesRepository LoadHesCommandV1Repository(InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow)
        {
            if (plugin == null)
                throw new Exception($"{nameof(LoadHesCommandV1Repository)}: No plugin provided!");

            if (!_commandV1HesRepositoryFactory.ContainsKey(plugin.Kind))
                throw new TrnNotSupportedException($"{nameof(LoadHesCommandV1Repository)}: No Hes repository found for plugin kind {plugin.Kind}");

            var repo = _commandV1HesRepositoryFactory[plugin.Kind](plugin, uow);
            return repo;
        }
    }
}
