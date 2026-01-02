using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;


namespace Terranova.EIP.Plugin.MDM.Tests
{
    public abstract partial class MdmTester
    {
        protected ICommandV1Service BuildCommandService(IMdmUnitOfWork uow, ICommandV1Repository commandRepository = null, IEnelTwoBeatCommandV1Repository enelTwoBeatRepository = null, ITerranovaWorkForceV1Repository terranovaWorkForceRepository = null, ITerranovaWorkForceV1WebApiClient wacTerranovaWorkForce = null, IStandardHesIntegrationCommandV1Repository standardHesIntegrationRepository = null)
        {
            var repoBufferedCommand = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
            var repoCommand = commandRepository == null ? new CommandV1DbRepository() { UnitOfWork = uow } : commandRepository;
            var repoTammMobile = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
            var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
            var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatXml = enelTwoBeatRepository == null ? new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow } : enelTwoBeatRepository;
            var repoStandardHesIntegrationXml = standardHesIntegrationRepository == null ? new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow } : standardHesIntegrationRepository;
            var repoTerranovaWorkForce = terranovaWorkForceRepository == null ? new TerranovaWorkForceV1Repository(wacTerranovaWorkForce) { UnitOfWork = uow } : terranovaWorkForceRepository;

            ICommandV1Service svcCommand = new CommandV1Service(repoCommand, repoBufferedCommand, repoTammMobile, repoSwSettings, repoReadings, repoEnelTwoBeatXml, repoStandardHesIntegrationXml, repoTerranovaWorkForce)
            { UnitOfWork = uow };

            return svcCommand;
        }

        protected ICommandV1Service BuildCommandServiceWithFakeEipAuthToken(IMdmUnitOfWork uow, ICommandV1Repository commandRepository = null, IEnelTwoBeatCommandV1Repository enelTwoBeatRepository = null, ITerranovaWorkForceV1Repository terranovaWorkForceRepository = null, ITerranovaWorkForceV1WebApiClient wacTerranovaWorkForce = null, IStandardHesIntegrationCommandV1Repository standardHesIntegrationRepository = null)
        {
            var repoBufferedCommand = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
            var repoCommand = commandRepository == null ? new CommandV1DbRepository() { UnitOfWork = uow } : commandRepository;
            var repoTammMobile = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
            var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
            var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatXml = enelTwoBeatRepository == null ? new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow } : enelTwoBeatRepository;
            var repoStandardHesIntegrationXml = standardHesIntegrationRepository == null ? new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow } : standardHesIntegrationRepository;
            var repoTerranovaWorkForce = terranovaWorkForceRepository == null ? new TerranovaWorkForceV1Repository(wacTerranovaWorkForce) { UnitOfWork = uow } : terranovaWorkForceRepository;

            ICommandV1Service svcCommand = new CommandV1ServiceWithFakeEipAuthToken(repoCommand, repoBufferedCommand, repoTammMobile, repoSwSettings, repoReadings, repoEnelTwoBeatXml, repoStandardHesIntegrationXml, repoTerranovaWorkForce)
            { UnitOfWork = uow };

            return svcCommand;
        }

        protected IWorkOrderV1Service BuildWorkOrderService(IMdmUnitOfWork uow, WorkOrderV1DbRepository workOrderRepository = null, CommandV1DbRepository commandRepository = null, EnelTwoBeatV1XmlRepository enelRepository = null, ReadingV1DbRepository readingsRepository = null, StandardHesIntegrationV1XmlRepository standardHesIntegrationRepository = null, WorkOrderLogV1DbRepository workOrderLogRepository = null)
        {
            var repoWorkOrders = workOrderRepository == null ? new WorkOrderV1DbRepository() { UnitOfWork = uow } : workOrderRepository;
            var repoWorkOrderLogs = workOrderLogRepository == null ? new WorkOrderLogV1DbRepository() { UnitOfWork = uow } : workOrderLogRepository;
            var repoCommands = commandRepository == null ? new CommandV1DbRepository() { UnitOfWork = uow } : commandRepository;
            var repoMassiveWorkOrders = new MassiveWorkOrderV1DbRepository() { UnitOfWork = uow };
            var repoBufferedReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
            var repoReadings = readingsRepository == null ? new ReadingV1DbRepository() { UnitOfWork = uow } : readingsRepository;
            var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = uow };
            var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
            var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
            var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
            var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
            var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
            var repoSupplyPoints = new SupplyPointV1DbRepository() { UnitOfWork = uow };
            var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatXml = enelRepository == null ? new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow } : enelRepository;
            var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
            var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
            var repoDeviceFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
            var repoSwModuleActivationInfo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = uow };
            var repoWorkForceOrders = new WorkForceOrdersV1DbRepository() { UnitOfWork = uow };
            var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = uow };
            var repoStandardHesIntegrationXml = standardHesIntegrationRepository == null ? new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow } : standardHesIntegrationRepository;

            IWorkOrderV1Service workOrderService = new WorkOrderV1Service(repoWorkOrders, repoWorkOrderLogs, repoCommands, repoMassiveWorkOrders, repoBufferedReadings, repoReadings, repoLoadProfiles, repoTammMobileWorkOrders, repoMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml)
            { UnitOfWork = uow };

            return workOrderService;
        }

        protected IWorkOrderLogV1Service BuildWorkOrderLogService(IMdmUnitOfWork uow)
        {
            var repository = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
            var service = new WorkOrderLogV1Service(repository) { UnitOfWork = uow };

            return service;
        }

        public IEnelTwoBeatV1Service BuildIEnelTwoBeatV1Service(EnelTwoBeatQueuesV1UnitOfWork uow)
        {
            return BuildEnelTwoBeatV1Service(uow);
        }

        public static EnelTwoBeatV1Service BuildEnelTwoBeatV1Service(EnelTwoBeatQueuesV1UnitOfWork uow)
        {
            EnelTwoBeatV1XmlRepository repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
            WorkOrderV1DbRepository repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
            CompanyV1DbRepository repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
            CompanySettingV1DbRepository repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            ReadingRawDataV1DBRepository repoBufferedReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
            QuarterHourLoadProfileRawDataV1DbRepository repoBufferedQuarterHourLoadProfiles = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = uow };
            CommandV1DbRepository repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            CommandRawDataV1DbRepository repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
            DeviceRawDataV1DbRepository repoDeviceRawData = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
            HesPluginV1DbRepository repoHesPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };

            var svcEnelTwoBeat = new EnelTwoBeatV1Service(repoEnelTwoBeatXml, repoWorkOrders, repoCompanies, repoCompanySettings, repoBufferedReadings, repoBufferedQuarterHourLoadProfiles, repoCommands, repoBufferedCommands, repoDeviceRawData, repoHesPlugin)
            { UnitOfWork = uow };

            return svcEnelTwoBeat;
        }

        public IAtlanticaV1Service BuildAtlanticaV1ServiceInterface(AtlanticaQueuesV1UnitOfWork uow)
        {
            return BuildAtlanticaV1Service(uow);
        }

        public static AtlanticaV1Service BuildAtlanticaV1Service(AtlanticaQueuesV1UnitOfWork uow)
        {
            StandardHesIntegrationV1XmlRepository repoXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };
            WorkOrderV1DbRepository repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
            CompanyV1DbRepository repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
            CompanySettingV1DbRepository repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            ReadingRawDataV1DBRepository repoBufferedReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
            QuarterHourLoadProfileRawDataV1DbRepository repoBufferedQuarterHourLoadProfiles = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = uow };
            CommandV1DbRepository repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            CommandRawDataV1DbRepository repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
            DeviceRawDataV1DbRepository repoDeviceRawData = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
            HesPluginV1DbRepository repoHesPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };

            var svcAtlantica = new AtlanticaV1Service(repoXml, repoWorkOrders, repoCompanies, repoCompanySettings, repoBufferedReadings, repoBufferedQuarterHourLoadProfiles, repoCommands, repoBufferedCommands, repoDeviceRawData, repoHesPlugin)
            { UnitOfWork = uow };

            return svcAtlantica;
        }

        protected IErpNotificationsV1Service BuildErpNotificationsService(IMdmUnitOfWork uow, ITerranovaReadingsV1Repository terranovaReadingsRepository = null, ITerranovaReadingsV1WebApiClient wacTerranovaReadings = null)
        {
            var iwacTerranovaReadings = wacTerranovaReadings == null ? new TerranovaReadingsV1WebApiClient() : wacTerranovaReadings;
            var repoTerranovaReadings = terranovaReadingsRepository == null ? new TerranovaReadingsV1Repository(iwacTerranovaReadings) { UnitOfWork = uow } : terranovaReadingsRepository;
            var repoErpNotifications = new ErpNotificationV1DbRepository() { UnitOfWork = uow };

            var service = new ErpNotificationsV1Service(repoErpNotifications, repoTerranovaReadings) { UnitOfWork = uow };
            return service;
        }

        protected ReadingV1Service BuildReadingService(IMdmUnitOfWork uow)
        {
            var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
            var repoBufReading = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
            var repoExportReading = new ReadingExportV1DbRepository() { UnitOfWork = uow };
            var repoUnknownExportReading = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

            ReadingV1Service svcReading = new ReadingV1Service(repoReading, repoBufReading, repoExportReading, repoUnknownExportReading) { UnitOfWork = uow };

            return svcReading;
        }

        protected IDeviceDataV1Service BuildDeviceDataService(IMdmUnitOfWork uow, ITerranovaReadingsV1WebApiClient wacTerranovaReadings = null, ITerranovaWorkForceV1WebApiClient wacTerranovaWorkForce = null)
        {
            var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
            var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };

            if (wacTerranovaReadings == null)
            {
                wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
            }
            var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);

            if (wacTerranovaWorkForce == null)
            {
                wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
            }

            var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

            var deviceDataService = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

            return deviceDataService;
        }

        protected ISupplyPointMeterV1Service BuildSupplyPointMeterService(IMdmUnitOfWork uow)
        {
            var repoSupplyPointMeter = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
            var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = uow };
            var repoEventTrigger = new EventTriggerV1DBRepository();
            var service = new SupplyPointMeterV1Service(repoSupplyPointMeter, repoFileStorage, repoEventTrigger)
            { UnitOfWork = uow };
            return service;
        }

        protected IDeviceSecurityKeysV1Service BuildDeviceSecurityKeysV1Service(IMdmUnitOfWork uow)
        {
            var registeredMeterRepository = new RegisteredMeterV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = uow };
            var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
            var deviceSecurityKeyFactory = uow.Context.Application.Container.Resolve<IDeviceSecurityKeysRepositoryFactory>();
            var deviceSecurityTokenFactory = uow.Context.Application.Container.Resolve<IDeviceSecurityTokenRepositoryFactory>();

            var service = new DeviceSecurityKeysV1Service(registeredMeterRepository, repoEnelTwoBeatSecurity, repoCompanySettings, repoPlugin, deviceSecurityKeyFactory, deviceSecurityTokenFactory)
            { UnitOfWork = uow };
            return service;
        }

        protected IWarehouseDeviceV1Service BuildWarehouseDeviceV1Service(IMdmUnitOfWork uow)
        {
            var repoWarehouseDevices = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
            var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = uow };
            var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
            var repoHesPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };

            var service = new WarehouseDeviceV1Service(repoWarehouseDevices, repoFileStorage, repoEventTrigger, repoHesPlugin) { UnitOfWork = uow };
            return service;
        }

        protected async Task<List<string>> BuildStandAloneCommandsAsync(IMdmUnitOfWork uow, MdmHesPluginKind hesPlugin, int countToBuild, bool includeHesCommandCreation, CancellationToken cancellationToken, string idn = SampleORM.SampleIDN)
        {
            var createdItems = new List<string>();

            var cmdSetup = new StandAloneCommandEnvironmentSetup();
            cmdSetup.Create(uow, MdmServiceKind.Electric, idn, idn, null, null, null, null, hesPlugin);

            uow.Context.User.CompanyIdItems.Add(cmdSetup.Company.Id);

            switch(hesPlugin)
            {
                case MdmHesPluginKind.EnelTwoBeat:
            if (uow.Framework.SearchForEnabledModuleCodes(cmdSetup.Company.Id, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatLVNRemoteManagementSystem).IsNullOrEmpty())
                ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatLVNRemoteManagementSystem);
                    break;

                case MdmHesPluginKind.Atlantica:
                    if (uow.Framework.SearchForEnabledModuleCodes(cmdSetup.Company.Id, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem).IsNullOrEmpty())
                        ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);
                    break;
            }  

            var commandService = BuildCommandService(uow);

            for (int i = 0; i < countToBuild; i++)
            {
                var request = SampleDto.BuildSampleAddSubstationToHesWebStandAloneCommandRequest(cmdSetup.Company.Id, uow.Context.Data.Settings.Dto);
                var enqueuedItem = commandService.EnqueueForWebApi(request).Data;

                createdItems.Add(enqueuedItem.Id);
            }

            if (includeHesCommandCreation)
                await commandService.ProcessStandAloneCommandsV1Async(1000, countToBuild / 1000 + countToBuild % 1000, cancellationToken).ConfigureAwait(false);

            return createdItems;
        }

        protected List<string> BuildWorkForceOrderCommands(IMdmUnitOfWork uow, MdmHesPluginKind hesPlugin, int countToBuild)
        {
            var createdItems = new List<string>();

            string setupIdn = SampleORM.SampleIDN;
            string setupIdnex = SampleORM.SampleIDN;
            MdmServiceKind setupService = MdmServiceKind.Electric;

            var serialNumberPrefix = "MWFOD";
            var supplyPointCodePrefix = "MWFOU";


            SINFO sinfo = null;
            M_PLG mplg = null;

            for (int i = 0; i < countToBuild; i++)
            {
                var woSetup = new WorkOrderEnvironmentSetup();
                woSetup.Create(uow, setupService, setupIdn, setupIdnex, $"{serialNumberPrefix}{i}", $"{supplyPointCodePrefix}{i}", DateTime.Today.AddMonths(-6), null, hesPlugin, sinfo, mplg);

                if (i == 0)
                {
                    sinfo = woSetup.Sinfo;
                    mplg = woSetup.Mplg;
                }

                ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                string kwfo = qb.NewId(x => x.Idn(setupIdn).Sequence("M_WFO").Size(6));

                M_WFO m_wfo = SampleORM.BuildSampleM_WFO(new M_WFO()
                {
                    IDN = setupIdn,
                    KWFO = kwfo,
                    FST = MdmWorkForceOrderStatus.HesCommandToBeSent,
                    CODUTE = woSetup.SupplyPoint.Code,
                    CODMSE = woSetup.Device.SerialNumber
                });
                m_wfo = M_WFODB.Create(m_wfo, uow);

                var addDevHes = new AddDeviceToHesElectricCommandContentExtendedV1()
                {
                    DeviceSerialNumber = woSetup.Device.SerialNumber,
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "1111",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = DateTime.Now.AddMinutes(-10),
                    DeviceStatusKind = MdmDeviceStatusKind.Available,
                };

                M_CMD m_cmd = SampleORM.BuildSampleM_CMD(new M_CMD()
                {
                    IDN = m_wfo.IDN,
                    KCMD = m_wfo.KWFO,
                    TSRC = MdmCommandSource.WorkForceOrder,
                    DKEY = CommandV1MappingHelper.MapInternalCodeToMdmCommandCode(MdmCommandCode.AddDeviceToHes),
                    FST = MdmCommandStatus.New,
                    HESTKT = Guid.NewGuid(),
                    FPY = true,
                    DAT = addDevHes.SerializeAsJson(uow.Context)
                });
                m_cmd = M_CMDDB.Create(m_cmd, uow);

                createdItems.Add(m_wfo.GetId(uow.Encryptor));
            }

            return createdItems;
        }

        protected async Task<List<string>> BuildStandardWorkOrderAsync(IMdmUnitOfWork uow, MdmHesPluginKind hesPlugin, int countToBuild, bool includeHesCommandCreation, CancellationToken cancellationToken, string idn = SampleORM.SampleIDN, MdmWorkOrderExecutionMode executionMode = MdmWorkOrderExecutionMode.Remote)
        {
            var createdItems = new List<string>();

            var serviceWo = BuildWorkOrderService(uow);

            DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
            DateTime? setupDmof = null;
            string codutePrefix = "IT017E9000";
            string codmsePrefix = "08T4E5A741401";
            var service = MdmServiceKind.Electric;

            SINFO sinfo = null;
            M_PLG mplg = null;

            for (int i = 0; i < countToBuild; i++)
            {
                var woSetupX = new WorkOrderEnvironmentSetup();
                woSetupX.Create(uow, service, idn, idn, $"{codmsePrefix}{i}", $"{codutePrefix}{i}", setupMmuDmon, setupDmof, hesPlugin, sinfo, mplg, null, null);

                if (i == 0)
                {
                    sinfo = woSetupX.Sinfo;
                    mplg = woSetupX.Mplg;
                }


                var woReq = WorkOrders.Request(service, woSetupX.SupplyPoint.Code, woSetupX.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                        .SupplyDisconnectionForSecondGenerationDeviceOfElectricService();

                woReq.Value.ExecutionMode = executionMode;
                woReq.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                woReq.Value.RequestId = "UTREQID";

                if(hesPlugin == MdmHesPluginKind.Atlantica)
                {
                    woReq.Value.SupplyPointGroup = "SUPGRP";
                }

                var resultEnqueue = serviceWo.EnqueueForExternalApi(woReq, false);
                var woCreated = resultEnqueue.Data;

                createdItems.Add(woCreated.Id);
            }

            if (includeHesCommandCreation)
            {
                await serviceWo.ValidateAndProcessIncomingRequestsAsync(1000, countToBuild / 1000 + countToBuild % 1000, cancellationToken)
                .ConfigureAwait(false);

                await serviceWo.WorkFlowManagerAsync(1000, countToBuild / 1000 + countToBuild % 1000, cancellationToken)
                    .ConfigureAwait(false);

            }


            return createdItems;
        }

        protected async Task<List<string>> BuildMassiveDataReadingWorkOrderAsync(IMdmUnitOfWork uow, int countToBuild, bool includeHesCommandCreation, CancellationToken cancellationToken, MdmHesPluginKind hesPlugin, string idn = SampleORM.SampleIDN)
        {
            var createdItems = new List<string>();

            var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
            var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);
            DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
            DateTime? setupDmof = null;
            string codutePrefix = "IT017E9000";
            string codmsePrefix = "08T4E5A741401";
            var service = MdmServiceKind.Electric;

            var woSetup = new WorkOrderEnvironmentSetup();
            woSetup.Create(uow, service, idn, idn, codmsePrefix + "0", codutePrefix + "0", setupMmuDmon, setupDmof, hesPlugin, null, null);

            for (int i = 1; i < countToBuild; i++)
            {
                var woSetupX = new WorkOrderEnvironmentSetup();
                woSetupX.Create(uow, service, idn, idn, $"{codmsePrefix}{i}", $"{codutePrefix}{i}", setupMmuDmon, setupDmof, hesPlugin, woSetup.Sinfo, woSetup.Mplg, null, null);
            }

            IWorkOrderV1Service woService = BuildWorkOrderService(uow);

            string raw = new WorkOrderDataReadingElectricContentV1()
            {
                Code = MdmDataReadingCode.Totalizers,
                Criteria = MdmDataReadingFilterMode.Billing,
                BillingPeriod = MdmDataReadingBillingPeriod.Last,
            }.SerializeAsJson(uow.Context);

            var woRequest = new List<WorkOrderRequestMainInfoV1>();
            for (int i = 0; i < countToBuild; i++)
                woRequest.Add(new WorkOrderRequestMainInfoV1() { DeviceSerialNumber = $"08T4E5A741401{i}", SupplyPointCode = $"IT017E9000{i}", RequestId = "MASSIVEID" });

            MassiveWorkOrderRequestV1 request = new MassiveWorkOrderRequestV1()
            {
                Code = MdmWorkOrderCode.DataReading,
                Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = raw },
                DueDate = DateTime.Now.AddDays(2),
                ErpCode = MdmErpCode.TerranovaReadings,
                ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                ExternalCompanyCode = idn,
                ExternalId = "RRO odl",
                Service = service,
                StartDate = DateTime.Now,
                WorkOrderRequests = woRequest,
            };

            var result = woService.EnqueueForMassiveExternalApi(request);
            createdItems.AddRange(result.Data.Select(x => x.DataItem.Id));

            if (includeHesCommandCreation)
            {
                await woService.ValidateAndProcessIncomingRequestsAsync(1000, countToBuild / 1000 + countToBuild % 1000, cancellationToken)
                        .ConfigureAwait(false);

                await woService.WorkFlowManagerAsync(1000, countToBuild / 1000 + countToBuild % 1000, cancellationToken)
                            .ConfigureAwait(false);
            }

            return createdItems;
        }
    }
}