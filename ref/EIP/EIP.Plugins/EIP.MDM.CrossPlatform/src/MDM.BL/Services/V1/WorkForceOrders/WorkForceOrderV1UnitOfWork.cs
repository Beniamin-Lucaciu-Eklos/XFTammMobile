using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOrders
{
    public class WorkForceOrderV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, WorkForceOrderV1ReportFilters>, IWorkForceOrderV1UnitOfWork
    {
        private Lazy<IWorkOrderV1Service> _svcWorkOrderV1;
        private Lazy<IUserFileV1Service> _svcUserFileV1;

        public WorkForceOrderV1UnitOfWork(IMdmUnitOfWork parent)
          : base(parent)
        {
        }

        public WorkForceOrderV1UnitOfWork(IMdmContext context)
            : base(context)
        {

        }
        protected override void Initialize()
        {
            base.Initialize();

            _svcWorkOrderV1 = new Lazy<IWorkOrderV1Service>(() =>
            {
                var repoWorkOrder = new WorkOrderV1DbRepository() { UnitOfWork = this };
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = this };
                var repoMassiveWorkOrder = new MassiveWorkOrderV1DbRepository() { UnitOfWork = this };
                var repoReadingRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = this };
                var repoReading = new ReadingV1DbRepository() { UnitOfWork = this };
                var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = this };
                var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = this };
                var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = this };
                var repoWorkOrderLog = new WorkOrderLogV1DbRepository() { UnitOfWork = this };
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

                var service = new WorkOrderV1Service(repoWorkOrder, repoWorkOrderLog, repoCommands, repoMassiveWorkOrder, repoReadingRawData, repoReading, repoLoadProfiles, repoTammMobileWorkOrders, repoMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml)
                { UnitOfWork = this };

                return service;
            });


            _svcUserFileV1 = new Lazy<IUserFileV1Service>(() =>
            {
                var repoAttachments = new AttachmentV1DbRepository() { UnitOfWork = this };
                var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                var repoSwMassiveOperation = new SwMassiveOperationV1DbRepository() { UnitOfWork = this };
                var repoFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = this };
                var service = new UserFileV1Service(repoAttachments, repoFileStorage, repoSwMassiveOperation, repoFirmware)
                { UnitOfWork = this };
                return service;
            });

        }
        public IWorkOrderV1Service WorkOrderV1Service => _svcWorkOrderV1.Value;
        public IUserFileV1Service UserFileV1Service => _svcUserFileV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(WorkForceOrderV1ReportFilters filters)
        {
            WorkOrderV1Service.ValidateWorkForceOrderSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, WorkForceOrderV1ReportFilters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new WorkForceOrderV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                WorkOrderService = WorkOrderV1Service
            };

            return contentInfo;
        }
    }
}