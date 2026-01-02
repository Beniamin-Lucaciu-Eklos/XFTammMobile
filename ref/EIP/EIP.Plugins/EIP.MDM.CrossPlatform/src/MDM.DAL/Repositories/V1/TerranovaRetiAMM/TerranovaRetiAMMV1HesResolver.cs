using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaRetiAMM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaRetiAMM
{
    public static class TerranovaRetiAMMV1HesResolver
    {
        private static Dictionary<MdmHesPluginKind, Func<RetiAmmProxySettingsV1, IMdmUnitOfWork, ITerranovaRetiAMMV1Repository>> _terranovaRetiAMMV1HesRepositoryFactory = new()
        {
            { MdmHesPluginKind.Terranova, (RetiAmmProxySettingsV1 proxySettings, IMdmUnitOfWork uow) => new TerranovaRetiAMMV1Repository(proxySettings, uow) },
        };

        public static void SetRepository(MdmHesPluginKind plugin, Func<RetiAmmProxySettingsV1, ITrnUnitOfWork, ITerranovaRetiAMMV1Repository> factory)
        {
            _terranovaRetiAMMV1HesRepositoryFactory[plugin] = factory;
        }

        public static ITerranovaRetiAMMV1Repository LoadTerranovaRetiAMMV1Repository(MdmHesPluginKind plugin, RetiAmmProxySettingsV1 proxySettings, IMdmUnitOfWork uow)
        {
            if (proxySettings == null)
                throw new OperationCanceledException("RetiAMM Proxy Settings is null");

            if (proxySettings.Url.IsNullOrEmpty())
                throw new OperationCanceledException("RetiAMM Proxy Settings Url is null");

            if (!_terranovaRetiAMMV1HesRepositoryFactory.ContainsKey(plugin))
                throw new OperationCanceledException($"RetiAMM Proxy repository not available for Hes {plugin}");

            var repo = _terranovaRetiAMMV1HesRepositoryFactory[plugin](proxySettings, uow);
            return repo;
        }
    }
}