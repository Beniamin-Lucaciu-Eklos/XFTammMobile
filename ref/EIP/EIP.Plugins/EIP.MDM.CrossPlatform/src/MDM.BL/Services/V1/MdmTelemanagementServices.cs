using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters.Massive;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaWorkForce;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public partial class MdmTelemanagementServices : IMdmTelemanagementServices
    {
        private Lazy<IWorkOrderV1Service> _svcWorkOrderV1;

        private Lazy<ICommandV1Service> _svcCommandV1;

        private Lazy<IDeviceSecurityKeysV1Service> _svcDeviceSecurityKeysV1;


        public IWorkOrderV1Service WorkOrder => _svcWorkOrderV1.Value;

        public ICommandV1Service Command => _svcCommandV1.Value;

        public IDeviceSecurityKeysV1Service DeviceSecurityKeys => _svcDeviceSecurityKeysV1.Value;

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
            var registeredMeterRepository = new Lazy<IRegisteredMeterV1Repository>(() => new RegisteredMeterV1DbRepository());
            var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
            var repoTerranovaWorkForce = new Lazy<ITerranovaWorkForceV1Repository>(() => new TerranovaWorkForceV1Repository(wacTerranovaWorkForce));
            var repoStandardHesIntegrationXml = new Lazy<IStandardHesIntegrationCommandV1Repository>(() => new StandardHesIntegrationV1XmlRepository());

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

            _svcDeviceSecurityKeysV1 = new Lazy<IDeviceSecurityKeysV1Service>(() =>
            {
                var service = new DeviceSecurityKeysV1Service
                (
                    registeredMeterRepository.Value,
                    repoEnelTwoBeatSecurity.Value,
                    repoCompanySettings.Value,
                    repoPlugins.Value,
                    dependency.Value.Context.Application.Services.GetRequiredService<IDeviceSecurityKeysRepositoryFactory>(),
                    dependency.Value.Context.Application.Services.GetRequiredService<IDeviceSecurityTokenRepositoryFactory>()
                )
                { UnitOfWork = dependency.Value };
                return service;
            });
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            Use(dependency.AsLazy());
        }

        public InternalSwMassiveOperationInfoImportItemV1 ImportDeviceSecurityKeys(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData)
        {
            return _svcDeviceSecurityKeysV1.Value.Import(massiveOperation, massiveOperationItem, preProcessData);
        }

        public InternalSwMassiveOperationInfoImportItemV1 CheckDeviceSecurityKeys(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData)
        {
            return _svcDeviceSecurityKeysV1.Value.Check(massiveOperation, massiveOperationItem, preProcessData);
        }

        public TrnDataOutcome<TrnDto> EnqueueDeviceSecurityKeysImportRequest(InternalSwMassiveOperationInfoV1 operation, SecurityKeysImportRequestV1 request)
        {
            return _svcDeviceSecurityKeysV1.Value.EnqueueImportRequest(operation, request);
        }

        public Task SendCommandsToTerranovaHesAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return _svcCommandV1.Value.SendCommandsToTerranovaHesAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        public Task UnmarkStandAloneAndGenericCommandsForCleanupAsync(CancellationToken cancellationToken)
        {
            return _svcCommandV1.Value.UnmarkStandAloneAndGenericCommandsForCleanupAsync(cancellationToken);
        }

        public int BulkUpdateForUndeliverableCommandsIfAllowed(List<InternalUndeliverableCommandInfoV1> commandInfo, bool cleanMarker = true)
        {
            return _svcCommandV1.Value.BulkUpdateForUndeliverableCommandsIfAllowed(commandInfo, cleanMarker);
        }

        public Task UnmarkAllWorkOrderDataForCleanupAsync(CancellationToken cancellationToken)
        {
            return _svcWorkOrderV1.Value.UnmarkAllWorkOrderDataForCleanupAsync(cancellationToken);
        }

        public bool EnqueueHesUnplannedWorkOrderResponse(string companyIdOrExternalCode, bool isCompanyExternalCode, MdmHesPluginKind hesPlugin, WorkOrderResponseV1 response)
        {
            return _svcWorkOrderV1.Value.EnqueueHesUnplannedWorkOrderResponse(companyIdOrExternalCode, isCompanyExternalCode, hesPlugin, response);
        }

        public bool EnqueueHesUnplannedWorkOrder(UnplannedWorkOrderRequestV1 request)
        {
            return _svcWorkOrderV1.Value.EnqueueHesUnplannedWorkOrder(request);
        }

        public bool UpdateForUndeliverableHesUnplannedWorkOrderResponse(InternalUndeliverableCommandInfoV1 commandInfo)
        {
            return _svcWorkOrderV1.Value.UpdateForUndeliverableHesUnplannedWorkOrderResponse(commandInfo);
        }
    }
}
