using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EndDeviceConfiguration;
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
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;
using WebLogic.Messaging.Transport;

namespace Terranova.EIP.Plugin.MDM.Tests.UnitsOfWork.Mocks
{
    public class EnelTwoBeatWSUnitOfWorkMock : EnelTwoBeatWSV1UnitOfWork
    {
        private bool _failWS;
        private bool _failToken;
        private bool _failWriteRegister;

        private object _lockWriteMeterRegistersPerformed = new object();
        private bool _writeMeterRegistersPerformed = false;
        private object _lockUnsuccessLogged = new object();
        private bool _unsuccessLogged = false;

        public EnelTwoBeatWSUnitOfWorkMock(IMdmContext context, ConcurrentQueue<QueueCommandV1> sendQueue, bool failWS, bool failToken, bool failWriteRegister)
        : base(context, sendQueue)
        {
            _failWS = failWS;
            _failToken = failToken;
            _failWriteRegister = failWriteRegister;
        }

        protected override void Initialize(ConcurrentQueue<QueueCommandV1> sendQueue)
        {
            _svcWorkOrder = new Lazy<WorkOrderV1Service>(() =>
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

            _svcWorkOrderWSSender.Add(MdmInternalWorkOrderCode.EndDeviceConfiguration, new Lazy<IDeviceWSSenderService>(() =>
            {
                var registeredMeterRepository = new RegisteredMeterV1DbRepository() { UnitOfWork = this };
                var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = this };
                var endDeviceConfigurationRepositoryFactory = new EndDeviceConfigurationRepositoryFactory();
                var securityTokenRepositoryFactory = new DeviceSecurityTokenRepositoryFactory();

                var service = new EndDeviceConfigurationV1ServiceMock(registeredMeterRepository, repoPlugins, endDeviceConfigurationRepositoryFactory, securityTokenRepositoryFactory, _failWS, _failToken, _failWriteRegister) { UnitOfWork = this };

                return service;
            }));

            _sendQueue = sendQueue;
        }

        public void OnWriteMeterRegisterPerformed()
        {
            lock (_lockWriteMeterRegistersPerformed)
            {
                _writeMeterRegistersPerformed = true;
            }
        }

        public bool IsWriteMeterRegistersPerformed()
        {
            bool result;
            lock (_lockWriteMeterRegistersPerformed)
            {
                result = _writeMeterRegistersPerformed;
            }
            return result;
        }

        protected override void LogUnsuccessfulCommandToSendIfNeeded(QueueCommandV1 queueCommand, string message)
        {
            base.LogUnsuccessfulCommandToSendIfNeeded(queueCommand, message);
            lock (_lockUnsuccessLogged)
            {
                _unsuccessLogged = true;
            }
        }

        public bool IsUnsuccessLogged()
        {
            bool result;
            lock (_lockUnsuccessLogged)
            {
                result = _unsuccessLogged;
            }
            return result;
        }

        public async Task RunWorkorderWorkflow()
        {
            await WorkOrderService.WorkFlowManagerAsync(100, 1, CancellationToken.None).ConfigureAwait(false);
        }

        public async Task RunTelemanagementForRetryCommandTest()
        {
            await WorkOrderService.WorkFlowManagerAsync(100, 1, CancellationToken.None).ConfigureAwait(false);

            await WorkOrderService.ApplyStrategyForExpiredWorkOrdersAsync(100, 1, CancellationToken.None).ConfigureAwait(false);

            await WorkOrderService.ApplyMassiveWorkOrdersUpdateProceduresAsync(100, 1, CancellationToken.None).ConfigureAwait(false);
        }
    }

}
