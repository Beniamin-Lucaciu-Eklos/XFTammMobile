using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeter2GEnabling;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeterCommissioning;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeterNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.PerformanceNotification;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeterNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrderNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeter2GEnabling;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeterCommissioning;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.PerformanceNotification;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaWorkForce;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public class RetiEnergiaServices : IRetiEnergiaServices
    {
        private Lazy<IWorkOrderV1Service> _svcWorkOrderV1;

        private Lazy<ICommandV1Service> _svcCommandV1;

        private Lazy<ISupplyPointMeterNotificationsV1Service> _svcSupplyPointMeterNotificationsV1;

        private Lazy<IQuarterHourLoadProfileV1Service> _svcQuarterHourLoadProfileV1;

        private Lazy<IWorkOrderNotificationsV1Service> _svcWorkOrderNotificationsV1;

        private Lazy<IErpNotificationsV1Service> _svcErpNotificationsV1;

        private Lazy<IDeviceDataV1Service> _svcDeviceDataV1;

        public void Use(Lazy<IMdmUnitOfWork> dependency)
        {
            var repoWorkOrders = new Lazy<IWorkOrderV1Repository>(() => new WorkOrderV1DbRepository());
            var repoWorkOrderLog = new Lazy<IWorkOrderLogV1Repository>(() => new WorkOrderLogV1DbRepository());
            var repoCommands = new Lazy<ICommandV1Repository>(() => new CommandV1DbRepository());
            var repoMassiveWorkOrders = new Lazy<IMassiveWorkOrderV1Repository>(() => new MassiveWorkOrderV1DbRepository());
            var repoBufferedReadings = new Lazy<IReadingRawDataV1Repository>(() => new ReadingRawDataV1DBRepository());
            var repoReadings = new Lazy<IReadingV1Repository>(() => new ReadingV1DbRepository());
            var repoLoadProfiles = new Lazy<ILoadProfileV1Repository>(() => new LoadProfileV1DbRepository());
            var repoTammMobileWorkOrders = new Lazy<ITammMobileWorkOrderV1Repository>(() => new TammMobileWorkOrderV1Repository());
            var repoMdmM = new Lazy<IQuarterHourLoadProfileV1MdmMRepository>(() => { var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient(); return new MdmMMeasuresV1Repository(wacTerranovaReadings); });
            var repoCompanySettings = new Lazy<ICompanySettingV1Repository>(() => new CompanySettingV1DbRepository());
            var repoWarehouseMeters = new Lazy<IWarehouseMeterV1Repository>(() => new WarehouseMeterV1DbRepository());
            var repoSupplyPointMeters = new Lazy<ISupplyPointMeterV1Repository>(() => new SupplyPointMeterV1DbRepository());
            var repoSupplyPoints = new Lazy<ISupplyPointV1Repository>(() => new SupplyPointV1DbRepository());
            var repoCompanies = new Lazy<ICompanyV1Repository>(() => new CompanyV1DbRepository());
            var repoEnelTwoBeatXml = new Lazy<IEnelTwoBeatCommandV1Repository>(() => new EnelTwoBeatV1XmlRepository());
            var repoPlugins = new Lazy<IHesPluginV1Repository>(() => new HesPluginV1DbRepository());
            var repoBufferedCommands = new Lazy<ICommandRawDataV1Repository>(() => new CommandRawDataV1DbRepository());
            var repoDeviceFirmware = new Lazy<IDeviceFirmwareV1Repository>(() => new DeviceFirmwareV1DbRepository());
            var repoSwModuleActivationInfo = new Lazy<ISwModuleActivationInfoV1Repository>(() => new SwModuleActivationInfoV1DbRepository());
            var repoWorkForceOrders = new Lazy<IWorkForceOrdersV1Repository>(() => new WorkForceOrdersV1DbRepository());
            var repoSwSettings = new Lazy<ISwSettingV1Repository>(() => new SwSettingV1DbRepository());
            var repoEnelTwoBeatSecurity = new Lazy<IEnelTwoBeatSecurityMaterialV1Repository>(() => new EnelTwoBeatV1SecurityMaterialRepository());
            var repoStandardHesIntegrationXml = new Lazy<IStandardHesIntegrationCommandV1Repository>(() => new StandardHesIntegrationV1XmlRepository());

            var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
            var repoTerranovaWorkForce = new Lazy<ITerranovaWorkForceV1Repository>(() => new TerranovaWorkForceV1Repository(wacTerranovaWorkForce));

            var repoErpNotifications = new Lazy<IErpNotificationV1Repository>(() => new ErpNotificationV1DbRepository());
            var repoSupplyPointMeterCommissioningMdmm = new Lazy<ISupplyPointMeterCommissioningV1Repository>(() => new SupplyPointMeterCommissioningV1MdmMRepository());
            var repoSupplyPointMeter2GEnablingMdmW = new Lazy<ISupplyPointMeter2GEnablingV1Repository>(() => new SupplyPointMeter2GEnablingV1MdmWRepository());

            var repository = new Lazy<IQuarterHourLoadProfileV1Repository>(() => new QuarterHourLoadProfileV1DbRepository());
            var repositoryBuf = new Lazy<IQuarterHourLoadProfileRawDataV1Repository>(() => new QuarterHourLoadProfileRawDataV1DbRepository());
            var repositoryExp = new Lazy<IQuarterHourLoadProfileExportV1Repository>(() => new QuarterHourLoadProfileExportV1DbRepository());

            var repoWorkOrderPerformanceNotifcationsReti = new Lazy<IWorkOrdersPerfomanceNotificationV1Repository>(() => new WorkOrdersPerfomanceNotificationV1RetiRepository());

            var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
            var repoTerranovaReadings = new Lazy<ITerranovaReadingsV1Repository>(() => new TerranovaReadingsV1Repository(wacTerranovaReadings));

            _svcWorkOrderV1 = new Lazy<IWorkOrderV1Service>(() =>
            {
                var service = new WorkOrderV1Service(repoWorkOrders.Value, repoWorkOrderLog.Value, repoCommands.Value, repoMassiveWorkOrders.Value, repoBufferedReadings.Value, repoReadings.Value, repoLoadProfiles.Value, repoTammMobileWorkOrders.Value, repoMdmM.Value, repoCompanySettings.Value, repoWarehouseMeters.Value, repoSupplyPointMeters.Value, repoSupplyPoints.Value, repoCompanies.Value, repoEnelTwoBeatXml.Value, repoPlugins.Value, repoBufferedCommands.Value, repoDeviceFirmware.Value, repoSwModuleActivationInfo.Value, repoWorkForceOrders.Value, repoSwSettings.Value, repoEnelTwoBeatSecurity.Value, repoStandardHesIntegrationXml.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcCommandV1 = new Lazy<ICommandV1Service>(() =>
            {
                var service = new CommandV1Service(repoCommands.Value, repoBufferedCommands.Value, repoTammMobileWorkOrders.Value, repoSwSettings.Value, repoReadings.Value, repoEnelTwoBeatXml.Value, repoStandardHesIntegrationXml.Value, repoTerranovaWorkForce.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcSupplyPointMeterNotificationsV1 = new Lazy<ISupplyPointMeterNotificationsV1Service>(() =>
            {
                var service = new SupplyPointMeterNotificationsV1Service(repoErpNotifications.Value, repoSupplyPointMeterCommissioningMdmm.Value, repoCompanySettings.Value, repoSupplyPointMeter2GEnablingMdmW.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcQuarterHourLoadProfileV1 = new Lazy<IQuarterHourLoadProfileV1Service>(() =>
            {
                var service = new QuarterHourLoadProfileV1Service(repository.Value, repositoryBuf.Value, repoMdmM.Value, repositoryExp.Value, repoCompanySettings.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcWorkOrderNotificationsV1 = new Lazy<IWorkOrderNotificationsV1Service>(() =>
            {
                var service = new WorkOrderNotificationsV1Service(repoErpNotifications.Value, repoCompanySettings.Value, repoWorkOrderPerformanceNotifcationsReti.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcErpNotificationsV1 = new Lazy<IErpNotificationsV1Service>(() =>
            {
                var service = new ErpNotificationsV1Service(repoErpNotifications.Value, repoTerranovaReadings.Value) { UnitOfWork = dependency.Value };
                return service;
            });

            _svcDeviceDataV1 = new Lazy<IDeviceDataV1Service>(() =>
            {
                var repositoryRaw = new DeviceRawDataV1DbRepository() { UnitOfWork = dependency.Value };
                var repository = new DeviceDataV1DbRepository() { UnitOfWork = dependency.Value };
                var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                var service = new DeviceDataV1Service(repository, repositoryRaw, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = dependency.Value };

                return service;
            });
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            Use(dependency.AsLazy());
        }

        public Task Apply2GEnablingAlghorithmAndNotifyToErpAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return _svcSupplyPointMeterNotificationsV1.Value.Apply2GEnablingAlghorithmAndNotifyToErpAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        public Task ApplyCommissioningAlghorithmAndNotifyToErpAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return _svcSupplyPointMeterNotificationsV1.Value.ApplyCommissioningAlghorithmAndNotifyToErpAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        public Task ComputeWorkOrderPerformanceAndNotifyForRetiEnergiaAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return _svcWorkOrderNotificationsV1.Value.ComputePerformanceAndNotifyForRetiEnergiaAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        public Task NotifyWorkOrdersOutcomeToRetiEnergiaAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return _svcWorkOrderV1.Value.NotifyOutcomeToRetiEnergiaAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        public Task NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return _svcCommandV1.Value.NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        public Task SendQuarterHourLoadProfileToErpAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return _svcQuarterHourLoadProfileV1.Value.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        public Task SendDeviceDataToRetiEnergiaV1Async(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return _svcDeviceDataV1.Value.SendDeviceDataToRetiEnergiaV1Async(maxItemsPerIteration, maxIterations, cancellationToken);
        }
    }
}
