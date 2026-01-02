using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.TerranovaHesIntegration
{
    public class TerranovaHesIntegrationV1UnitOfWork : MdmV1UnitOfWork, ITerranovaHesIntegrationV1UnitOfWork
    {
        protected Lazy<ITerranovaHesIntegrationV1Service> _svcTerranovaHesIntegrationV1;

        public TerranovaHesIntegrationV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
        }

        public TerranovaHesIntegrationV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            CreateTerranovaHesIntegrationService();
        }

        protected virtual void CreateTerranovaHesIntegrationService()
        {
            _svcTerranovaHesIntegrationV1 = new Lazy<ITerranovaHesIntegrationV1Service>(() =>
            {
                var repoComanySettings = new CompanySettingV1DbRepository() { UnitOfWork = this };
                var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };
                var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = this };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = this };
                var hesFactory = new HesDeviceFactoryV1();

                var service = new TerranovaHesIntegrationV1Service(repoTrigger, repoComanySettings, repoPlugins, repoCompanies, hesFactory)
                { UnitOfWork = this };
                return service;
            });
        }

        public virtual ITerranovaHesIntegrationV1Service TerranovaHesIntegrationV1Service => _svcTerranovaHesIntegrationV1.Value;
    }
}
