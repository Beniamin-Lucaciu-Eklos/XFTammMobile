using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks
{
    public class TerranovaHesIntegrationV1UnitOfWorkMock : TerranovaHesIntegrationV1UnitOfWork
    {
        private HesDeviceV1TerranovaRepositoryMock _hesDeviceV1TerranovaRepository;


        public TerranovaHesIntegrationV1UnitOfWorkMock(IMdmUnitOfWork parent, HesDeviceV1TerranovaRepositoryMock hesDeviceV1TerranovaRepository)
            : base(parent)
        {
            _hesDeviceV1TerranovaRepository = hesDeviceV1TerranovaRepository;
        }

        public TerranovaHesIntegrationV1UnitOfWorkMock(IMdmContext context)
            : base(context)
        {
        }

        protected override void CreateTerranovaHesIntegrationService()
        {
            _svcTerranovaHesIntegrationV1 = new Lazy<ITerranovaHesIntegrationV1Service>(() =>
            {
                var repoComanySettings = new CompanySettingV1DbRepository() { UnitOfWork = this };
                var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };
                var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = this };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = this };
                var hesFactory = new HesDeviceFactoryV1Mock(this, _hesDeviceV1TerranovaRepository, false);

                var service = new TerranovaHesIntegrationV1Service(repoTrigger, repoComanySettings, repoPlugins, repoCompanies, hesFactory)
                { UnitOfWork = this };
                return service;
            });
        }

        public override ITerranovaHesIntegrationV1Service TerranovaHesIntegrationV1Service => _svcTerranovaHesIntegrationV1.Value;
    }
}
