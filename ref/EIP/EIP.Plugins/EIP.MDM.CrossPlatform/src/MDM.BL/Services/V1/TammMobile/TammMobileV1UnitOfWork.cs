using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.TerranovaHesIntegration
{
    public class TammMobileV1UnitOfWork : MdmV1UnitOfWork, ITammMobileV1UnitOfWork
    {
        private Lazy<ITammMobileLicenseV1Service> _svcTammMobileLicenseV1ServiceV1;
        private Lazy<IWorkOrderV1Service> _svcTammMobileWorkOrderV1ServiceV1;

        public TammMobileV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
        }

        public TammMobileV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _svcTammMobileLicenseV1ServiceV1 = new Lazy<ITammMobileLicenseV1Service>(() =>
            {
                var repoTammMobileLicense = new TammMobileLicenseV1DbRepository();

                var service = new TammMobileLicenseV1Service(repoTammMobileLicense)
                { UnitOfWork = this };

                return service;
            });

            _svcTammMobileWorkOrderV1ServiceV1 = new Lazy<IWorkOrderV1Service>(() =>
            {
                var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = this };
                var repoWorkOrderLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = this };
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = this };
                var repoMassiveWorkOrders = new MassiveWorkOrderV1DbRepository() { UnitOfWork = this };
                var repoReadingsRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = this };
                var repoReadings = new ReadingV1DbRepository() { UnitOfWork = this };
                var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = this };
                var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = this };
                var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                var repositoryMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = this };
                var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = this };
                var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = this };
                var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = this };
                var repoSupplyPoints = new SupplyPointV1DbRepository() { UnitOfWork = this };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = this };
                var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = this };
                var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = this };
                var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = this };
                var repoDeviceFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = this };
                var repoSwModuleActivationInfo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = this };
                var repoWorkForceOrders = new WorkForceOrdersV1DbRepository() { UnitOfWork = this };
                var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = this };
                var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = this };
                var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = this };

                var service = new WorkOrderV1Service(repoWorkOrders, repoWorkOrderLogs, repoCommands, repoMassiveWorkOrders, repoReadingsRawData, repoReadings, repoLoadProfiles, repoTammMobileWorkOrders, repositoryMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml)
                { UnitOfWork = this };

                return service;
            });
        }

        public ITammMobileLicenseV1Service TammMobileLicenseService => _svcTammMobileLicenseV1ServiceV1.Value;

        public IWorkOrderV1Service WorkOrderService => _svcTammMobileWorkOrderV1ServiceV1.Value;
    }
}
