using System;
using System.Runtime.Remoting.Contexts;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms
{
    public class AlarmV1UnitOfWork : ReportV1UnitOfWork<WebAlarmV1Constraints, WebAlarmV1ReportFilters>, IAlarmV1UnitOfWork
    {
        public IAlarmV1Service AlarmV1Service => _svcAlarmV1.Value;
        public IAlarmSettingsV1Service AlarmSettingsV1Service => _svcAlarmSettings.Value;

        private readonly Lazy<IAlarmV1Service> _svcAlarmV1;
        private readonly Lazy<IAlarmSettingsV1Service> _svcAlarmSettings;

        public AlarmV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcAlarmV1 = new Lazy<IAlarmV1Service>(() => BuildAlarmService());
            _svcAlarmSettings = new Lazy<IAlarmSettingsV1Service>(() => BuildAlarmSettingsService());
        }

        public AlarmV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
            _svcAlarmV1 = new Lazy<IAlarmV1Service>(() => BuildAlarmService());
            _svcAlarmSettings = new Lazy<IAlarmSettingsV1Service>(() => BuildAlarmSettingsService());
        }

        public async Task ElaborateAlarmTriggersAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token)
        {
            DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettingsHelperV1 = BuildDeviceEventAlarmSettingsHelper(Context);
            deviceEventAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service);

            DeviceAlarmSettingsHelperV1 deviceAlarmSettingsHelperV1 = BuildDeviceAlarmSettingsHelper(Context);
            deviceAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service);

            MeasurementAlarmSettingsHelperV1 measurementAlarmSettingsHelperV1 = BuildMeasurementAlarmSettingsHelper(Context);
            measurementAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service);

            await AlarmV1Service.ElaborateDeviceRemovalAlarmTriggersAsync(maxItemsPerIteration, maxIterations, deviceEventAlarmSettingsHelperV1, deviceAlarmSettingsHelperV1, measurementAlarmSettingsHelperV1, token).ConfigureAwait(false);

            await AlarmV1Service.ElaborateDeviceInstallationAlarmTriggersAsync(maxItemsPerIteration, maxIterations, deviceEventAlarmSettingsHelperV1, deviceAlarmSettingsHelperV1, measurementAlarmSettingsHelperV1, token).ConfigureAwait(false);
        }

        public async Task DeviceEventAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token)
        {
            DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettingsHelperV1 = BuildDeviceEventAlarmSettingsHelper(Context);
            deviceEventAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service);

            await AlarmV1Service.DeviceEventAlarmsProcessAsync(maxItemsPerIteration, maxIterations, deviceEventAlarmSettingsHelperV1, token).ConfigureAwait(false);
        }

        public async Task CommunicationAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token)
        {
            DeviceAlarmSettingsHelperV1 deviceAlarmSettingsHelperV1 = BuildDeviceAlarmSettingsHelper(Context);
            deviceAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service);

            await AlarmV1Service.CommunicationAlarmsProcessAsync(maxItemsPerIteration, maxIterations, deviceAlarmSettingsHelperV1, token).ConfigureAwait(false);
        }

        public async Task ReadingAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token)
        {
            MeasurementAlarmSettingsHelperV1 measurementAlarmSettingsHelperV1 = BuildMeasurementAlarmSettingsHelper(Context);
            measurementAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service);

            await AlarmV1Service.ReadingAlarmsProcessAsync(maxItemsPerIteration, maxIterations, measurementAlarmSettingsHelperV1, token).ConfigureAwait(false);
        }

        public async Task LoadProfileAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token)
        {
            MeasurementAlarmSettingsHelperV1 measurementAlarmSettingsHelperV1 = BuildMeasurementAlarmSettingsHelper(Context);
            measurementAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service);

            await AlarmV1Service.LoadProfileAlarmsProcessAsync(maxItemsPerIteration, maxIterations, measurementAlarmSettingsHelperV1, token).ConfigureAwait(false);
        }

        public async Task DeviceDataAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token)
        {
            DeviceAlarmSettingsHelperV1 deviceAlarmSettingsHelperV1 = BuildDeviceAlarmSettingsHelper(Context);
            deviceAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service);

            await AlarmV1Service.DeviceDataAlarmsProcessAsync(maxItemsPerIteration, maxIterations, deviceAlarmSettingsHelperV1, token).ConfigureAwait(false);
        }

        public async Task NeverCommunicatingDeviceProcessAsync(int maxItemsPerIteration, CancellationToken token)
        {
            DeviceAlarmSettingsHelperV1 deviceAlarmSettingsHelperV1 = BuildDeviceAlarmSettingsHelper(Context);
            deviceAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service);

            await AlarmV1Service.DeviceNeverCommunicatingProcessAsync(maxItemsPerIteration, deviceAlarmSettingsHelperV1, token).ConfigureAwait(false);
        }

        public async Task CommunicationStabilityProcessAsync(int maxItemsPerIteration, CancellationToken token)
        {
            DeviceAlarmSettingsHelperV1 deviceAlarmSettingsHelperV1 = BuildDeviceAlarmSettingsHelper(Context);
            deviceAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service);

            await AlarmV1Service.CommunicationStabilityProcessAsync(maxItemsPerIteration, deviceAlarmSettingsHelperV1, token).ConfigureAwait(false);
        }

        public async Task MissingCommunicationsProcessAsync(int maxItemsPerIteration, CancellationToken token)
        {
            DeviceAlarmSettingsHelperV1 deviceAlarmSettingsHelperV1 = BuildDeviceAlarmSettingsHelper(Context);
            deviceAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service);

            await AlarmV1Service.MissingCommunicationsProcessAsync(maxItemsPerIteration, deviceAlarmSettingsHelperV1, token).ConfigureAwait(false);
        }

        public DeviceEventAlarmSettingsHelperV1 GetDeviceEventAlarmSettings(bool forceLoad = false)
        {
            DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettingsHelperV1 = BuildDeviceEventAlarmSettingsHelper(Context);
            deviceEventAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service, forceLoad);

            return deviceEventAlarmSettingsHelperV1;
        }

        public DeviceAlarmSettingsHelperV1 GetDeviceAlarmSettings(bool forceLoad = false)
        {
            DeviceAlarmSettingsHelperV1 deviceAlarmSettingsHelperV1 = BuildDeviceAlarmSettingsHelper(Context);
            deviceAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service, forceLoad);

            return deviceAlarmSettingsHelperV1;
        }

        public MeasurementAlarmSettingsHelperV1 GetMeasurementAlarmSettings(bool forceLoad = false)
        {
            MeasurementAlarmSettingsHelperV1 measurementAlarmSettingsHelperV1 = BuildMeasurementAlarmSettingsHelper(Context);
            measurementAlarmSettingsHelperV1.LoadIfNecessary(AlarmSettingsV1Service, forceLoad);

            return measurementAlarmSettingsHelperV1;
        }

        protected override void ValidateSearchConstraints(WebAlarmV1Constraints constraints)
        {
            AlarmV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(WebAlarmV1ReportFilters filters)
        {
            AlarmV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(WebAlarmV1Constraints constraints, WebAlarmV1ReportFilters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new WebAlarmV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                AlarmService = AlarmV1Service
            };

            return contentInfo;
        }

        private IAlarmV1Service BuildAlarmService()
        {
            var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = this };
            var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };

            var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = this };
            return service;
        }

        private IAlarmSettingsV1Service BuildAlarmSettingsService()
        {
            var service = new AlarmSettingsV1Service() { UnitOfWork = this };
            return service;
        }

        private DeviceEventAlarmSettingsHelperV1 BuildDeviceEventAlarmSettingsHelper(IMdmContext context)
        {
            var result = new DeviceEventAlarmSettingsHelperV1(
                            () => Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadDeviceEventAlarmElectricSettings(companyId),
                            (companyId) => Framework.GetCompanyInternalIdFromId(companyId));
            return result;
        }

        private DeviceAlarmSettingsHelperV1 BuildDeviceAlarmSettingsHelper(IMdmContext context)
        {
            var result = new DeviceAlarmSettingsHelperV1(
                            () => Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadDeviceAlarmElectricSettings(companyId),
                            (companyId) => Framework.GetCompanyInternalIdFromId(companyId));
            return result;
        }

        private MeasurementAlarmSettingsHelperV1 BuildMeasurementAlarmSettingsHelper(IMdmContext context)
        {
            var result = new MeasurementAlarmSettingsHelperV1(
                            () => Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadMeasurementAlarmElectricSettings(companyId),
                            (companyId) => Framework.GetCompanyInternalIdFromId(companyId));
            return result;
        }
    }
}