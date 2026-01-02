using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceEvents
{
    public class DeviceEventV1UnitOfWork : MdmV1UnitOfWork, IDeviceEventV1UnitOfWork
    {
        private readonly Lazy<IDeviceEventV1Service> _svcDeviceEvent;
        private readonly Lazy<IAlarmSettingsV1Service> _svcAlarmSettings;

        public DeviceEventV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcDeviceEvent = new Lazy<IDeviceEventV1Service>(() => BuildDeviceEventService());
            _svcAlarmSettings = new Lazy<IAlarmSettingsV1Service>(() => BuildAlarmSettingsService());
        }

        public DeviceEventV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
            _svcDeviceEvent = new Lazy<IDeviceEventV1Service>(() => BuildDeviceEventService());
            _svcAlarmSettings = new Lazy<IAlarmSettingsV1Service>(() => BuildAlarmSettingsService());
        }

        private IDeviceEventV1Service BuildDeviceEventService()
        {
            var repository = new DeviceEventV1DbRepository() { UnitOfWork = this };
            var repositoryRawData = new DeviceEventRawDataV1DbRepository() { UnitOfWork = this };
            var repoProcessingData = new DeviceEventProcessingDataV1DBRepository() { UnitOfWork = this };
            var repoUnknownDeviceExport = new UnknownDeviceEventExportV1DBRepository() { UnitOfWork = this };

            var service = new DeviceEventV1Service(repository, repositoryRawData, repoProcessingData, repoUnknownDeviceExport) { UnitOfWork = this };

            return service;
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

        public IDeviceEventV1Service DeviceEventV1Service => _svcDeviceEvent.Value;
        public IAlarmSettingsV1Service AlarmSettingsV1Service => _svcAlarmSettings.Value;

        public async Task DeviceEventsImportAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await DeviceEventV1Service.ImportItemsAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        public async Task DeviceEventsProcessingAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            DeviceEventAlarmSettingsHelperV1 companiesDeviceEventAlarmSettingsV1 = BuildCompaniesDeviceEventAlarmSettings(Context);
            companiesDeviceEventAlarmSettingsV1.LoadIfNecessary(AlarmSettingsV1Service);

            await DeviceEventV1Service.ProcessNewItemsAsync(maxItemsPerIteration, maxIterations, cancellationToken);
            await DeviceEventV1Service.ProcessForAlarmGenerationAsync(maxItemsPerIteration, maxIterations, companiesDeviceEventAlarmSettingsV1, cancellationToken);
        }

        public DeviceEventAlarmSettingsHelperV1 LoadDeviceEventAlarmSettings()
        {
            DeviceEventAlarmSettingsHelperV1 companiesDeviceEventAlarmSettingsV1 = BuildCompaniesDeviceEventAlarmSettings(Context);
            companiesDeviceEventAlarmSettingsV1.LoadIfNecessary(AlarmSettingsV1Service);

            return companiesDeviceEventAlarmSettingsV1;
        }

        private DeviceEventAlarmSettingsHelperV1 BuildCompaniesDeviceEventAlarmSettings(IMdmContext context)
        {
            var result = new DeviceEventAlarmSettingsHelperV1(
                            () => Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadDeviceEventAlarmElectricSettings(companyId),
                            (companyId) => TrnModelKey.FromId<SINFOKEY>(companyId, context.Encryptor).IDN);
            return result;
        }
    }
}