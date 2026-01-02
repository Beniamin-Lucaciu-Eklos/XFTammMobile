using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication
{
    public class DeviceCommunicationSessionStatisticsV1UnitOfWork : ReportV1UnitOfWork<DeviceCommunicationSessionStatisticsV1Constraints, DeviceCommunicationSessionStatisticsV1Filters>, IDeviceCommunicationSessionStatisticsV1UnitOfWork
    {
        public IDeviceCommunicationSessionStatisticsV1Service DeviceCommunicationSessionStatisticsV1Service { get; private set; }

        private IAlarmSettingsV1Service AlarmSettingsV1Service => _svcAlarmSettings.Value;

        private Lazy<IAlarmSettingsV1Service> _svcAlarmSettings;

        public DeviceCommunicationSessionStatisticsV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
            InitializeServices(parent.Context.Encryptor);
        }

        public DeviceCommunicationSessionStatisticsV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            InitializeServices(context.Encryptor);
        }

        protected void InitializeServices(ITrnTextEncryptor encryptor)
        {            
            var repositoryRaw = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = this };
            var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = this }; 
            var repository = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = this };
            var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = this };
            var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = this };
            var hesFactory = new HesCommandFactoryV1();

            DeviceCommunicationSessionStatisticsV1Service = new DeviceCommunicationSessionStatisticsV1Service(repository, repositoryRaw, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
            { UnitOfWork = this };

            _svcAlarmSettings = new Lazy<IAlarmSettingsV1Service>(() => BuildAlarmSettingsService());
        }

        public async Task ProcessAlarmsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            DeviceAlarmSettingsHelperV1 companiesDeviceAlarmSettingsV1 = GetCompaniesDeviceAlarmSettings(Encryptor);
            companiesDeviceAlarmSettingsV1.LoadIfNecessary(AlarmSettingsV1Service);

            await DeviceCommunicationSessionStatisticsV1Service.ProcessAlarmsAsync(maxItemsPerIteration, maxIterations, companiesDeviceAlarmSettingsV1, cancellationToken);
        }

        protected override void ValidateSearchConstraints(DeviceCommunicationSessionStatisticsV1Constraints constraints)
        {
            DeviceCommunicationSessionStatisticsV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(DeviceCommunicationSessionStatisticsV1Filters filters)
        {
            DeviceCommunicationSessionStatisticsV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new DeviceCommunicationSessionStatisticsV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                Service = DeviceCommunicationSessionStatisticsV1Service
            };
            return contentInfo;
        }

        public DeviceAlarmSettingsHelperV1 LoadDeviceAlarmSettings()
        {
            DeviceAlarmSettingsHelperV1 companiesDeviceAlarmSettingsV1 = GetCompaniesDeviceAlarmSettings(Encryptor);
            companiesDeviceAlarmSettingsV1.LoadIfNecessary(AlarmSettingsV1Service);

            return companiesDeviceAlarmSettingsV1;
        }

        private ICompanyV1Service BuildCompanyService()
        {
            var repoCompany = new CompanyV1DbRepository() { UnitOfWork = this };

            var service = new CompanyV1Service(repoCompany) { UnitOfWork = this };
            return service;
        }

        private IAlarmSettingsV1Service BuildAlarmSettingsService()
        {
            var service = new AlarmSettingsV1Service() { UnitOfWork = this };
            return service;
        }

        private DeviceAlarmSettingsHelperV1 GetCompaniesDeviceAlarmSettings(ITrnTextEncryptor encryptor)
        {
            var result = new DeviceAlarmSettingsHelperV1(
                            () => Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadDeviceAlarmElectricSettings(companyId),
                            (companyId) => TrnModelKey.FromId<SINFOKEY>(companyId, encryptor).IDN);
            return result;
        }
    }
}