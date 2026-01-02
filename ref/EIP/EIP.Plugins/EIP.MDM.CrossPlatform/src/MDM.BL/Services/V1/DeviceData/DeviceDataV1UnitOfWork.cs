using System;
using System.Threading.Tasks;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaWorkForce;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.WebApi.Query.V1;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData
{
    public class DeviceDataV1UnitOfWork : ReportV1UnitOfWork<DeviceDataV1Constraints, DeviceDataV1Filters>, IDeviceDataV1UnitOfWork
    {
        private Lazy<IDeviceDataV1Service> _svc;

        private IAlarmSettingsV1Service AlarmSettingsV1Service => _svcAlarmSettings.Value;

        private Lazy<IAlarmSettingsV1Service> _svcAlarmSettings;

        public DeviceDataV1UnitOfWork(IMdmUnitOfWork parent)
    : base(parent)
        {
        }

        public DeviceDataV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            
        }

        protected override void Initialize()
        {
            base.Initialize();

            _svc = new Lazy<IDeviceDataV1Service>(() =>
            {
                var repositoryRaw = new DeviceRawDataV1DbRepository() { UnitOfWork = this };
                var repository = new DeviceDataV1DbRepository() { UnitOfWork = this };
                var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                var service = new DeviceDataV1Service(repository, repositoryRaw, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = this };

                return service;
            });

            _svcAlarmSettings = new Lazy<IAlarmSettingsV1Service>(() => new AlarmSettingsV1Service() { UnitOfWork = this });
        }

        public IDeviceDataV1Service DeviceDataV1Service => _svc.Value;

        public async Task ProcessForAlarmGenerationAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            DeviceAlarmSettingsHelperV1 companiesDeviceAlarmSettingsV1 = GetCompaniesDeviceAlarmSettings(Encryptor);
            companiesDeviceAlarmSettingsV1.LoadIfNecessary(AlarmSettingsV1Service);

            await DeviceDataV1Service.ProcessForAlarmGenerationAsync(maxItemsPerIteration, maxIterations, companiesDeviceAlarmSettingsV1, cancellationToken);
        }

        protected override void ValidateSearchConstraints(DeviceDataV1Constraints constraints)
        {
            DeviceDataV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(DeviceDataV1Filters filters)
        {
            DeviceDataV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(DeviceDataV1Constraints constraints, DeviceDataV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new DeviceDataV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                Service = DeviceDataV1Service
            };
            return contentInfo;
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