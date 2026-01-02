using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks
{
    public class HesDeviceFactoryV1Mock : IHesFactoryV1
    {
        private bool _generateError;
        IHesDeviceV1Repository _hesDeviceV1TerranovaRepository;
        private const string FakeSACAddress = "http://fakeaddress";

        Dictionary<string, IHesDeviceV1Repository> repositoriesByPlugin = new();

        public HesDeviceFactoryV1Mock(IMdmUnitOfWork uow, IHesDeviceV1Repository hesDeviceV1TerranovaRepository=null, bool generateError=false)
        {
            _generateError = generateError;
            _hesDeviceV1TerranovaRepository = hesDeviceV1TerranovaRepository ?? new HesDeviceV1TerranovaRepositoryMock(FakeSACAddress, uow, generateError);
        }

        public IHesDeviceV1Repository CreateHesDeviceRepository(InternalHesPluginV1 plugin, IMdmUnitOfWork uow)
        {
            if (plugin == null || string.IsNullOrWhiteSpace(plugin?.Id))
                throw new TrnCriticalException($"{nameof(CreateHesDeviceRepository)}: No plugin provided!");

            if (plugin != null)
            {
                if (repositoriesByPlugin.ContainsKey(plugin.Id))
                    return repositoriesByPlugin[plugin.Id];

                switch (plugin.Kind)
                {
                    case MdmHesPluginKind.Terranova:
                        return _hesDeviceV1TerranovaRepository;

                    case MdmHesPluginKind.EnelTwoBeat:
                    default:
                        throw new TrnNotSupportedException($"{nameof(CreateHesDeviceRepository)}: Device saving on Hes {plugin.Kind} not supported!");
                }
            }

            throw new TrnCriticalException($"{nameof(CreateHesDeviceRepository)}: plugin {plugin.Kind} not found!");
        }
    }
}
