using System;
using System.Threading.Tasks;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwNotifications;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.WebApi.Query.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings
{
    public class ReadingV1UnitOfWork : ReportV1UnitOfWork<ReadingV1Constraints, ReadingV1Filters>, IReadingV1UnitOfWork
    {
        private readonly Lazy<IReadingV1Service> _svcReadingV1;
        private readonly Lazy<ISwNotificationV1Service> _svcNotificationV1;
        private IAlarmSettingsV1Service AlarmSettingsV1Service => _svcAlarmSettings.Value;

        private Lazy<IAlarmSettingsV1Service> _svcAlarmSettings;

        public ReadingV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcReadingV1 = BuildReadingService();
            _svcNotificationV1  = BuildNotificationService();
            _svcAlarmSettings = BuildAlarmSettingsService();
        }

        public ReadingV1UnitOfWork(IMdmUnitOfWork uowParent)
            : base(uowParent)
        {
            _svcReadingV1 = BuildReadingService();
            _svcNotificationV1 = BuildNotificationService();
            _svcAlarmSettings = BuildAlarmSettingsService();
        }

        private Lazy<IReadingV1Service> BuildReadingService()
        {
            return new Lazy<IReadingV1Service>(() =>
            {
                var repository = new ReadingV1DbRepository() { UnitOfWork = this };
                var repositoryRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = this };
                var repositoryExport = new ReadingExportV1DbRepository() { UnitOfWork = this };
                var repositoryUnknownExport = new UnknownReadingExportV1DbRepository() { UnitOfWork = this };
                var service = new ReadingV1Service(repository, repositoryRawData, repositoryExport, repositoryUnknownExport) { UnitOfWork = this };

                return service;
            });
        }

        private Lazy<ISwNotificationV1Service> BuildNotificationService()
        {
            return new Lazy<ISwNotificationV1Service>(() =>
            {
                var repositoryNotification = new SwNotificationV1DbRepository() { UnitOfWork = this };
                var service = new SwNotificationV1Service(repositoryNotification) { UnitOfWork = this };
                return service;
            });
        }

        private Lazy<IAlarmSettingsV1Service> BuildAlarmSettingsService()
        {
            return new Lazy<IAlarmSettingsV1Service>(() => new AlarmSettingsV1Service() { UnitOfWork = this });
        }

        public IReadingV1Service ReadingV1Service => _svcReadingV1.Value;
        private ISwNotificationV1Service NotificationService => _svcNotificationV1.Value;

        public async Task WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            var measurementAlarmSettings = GetCompaniesMeasurementAlarmSettings(Encryptor);
            measurementAlarmSettings.LoadIfNecessary(AlarmSettingsV1Service);

            await ReadingV1Service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(maxItemsPerIteration, maxIterations, measurementAlarmSettings, cancellationToken).ConfigureAwait(false);
        }

        protected override void ValidateSearchConstraints(ReadingV1Constraints constraints)
        {
            ReadingV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(ReadingV1Filters filters)
        {
            ReadingV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ReadingV1Constraints constraints, ReadingV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new ReadingV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                ReadingService = ReadingV1Service
            };

            return contentInfo;
        }       

        private void BroadcastErrorUpload(string pluginCode, ISwMassiveOperationBroadcasterV1 brdReport, IGeneralNotificationV1Broadcaster brdNotification)
        {
            NotificationInfoV1 ni = new NotificationInfoV1()
            {
                PluginCode = pluginCode,
                Area = TrnNotificationArea.Export.Wrap(Context),
                Detail = TrnNotificationDetail.OperationCompletedWithError.Wrap(Context),
                Message = Context.Resources.GetResource("NotificationMessageErrorImportReading", Context.User.GetCultureInfo()),
                Timestamp = DateTime.Now
            };

            NotificationService.Create(ni);
            brdNotification?.BroadcastUser(ni, Context.Data.Settings.Dto, Context.User.Id);
        }

        private void BroadCastCompletedUpload(string pluginCode, ISwMassiveOperationBroadcasterV1 brdReport, IGeneralNotificationV1Broadcaster brdNotification)
        {
            //operationInfo = ReportService.CreateReport(internalOperationInfo, GetUploadContentInfo, brdReport, brdNotification);
            var userCultureInfo = Context.User.GetCultureInfo();
            string messageMask = Context.Resources.GetResource("NotificationMessageExportWithSuccessMask", userCultureInfo);
            string reportDescription = "";
            string message = string.Format(messageMask, reportDescription);

            NotificationInfoV1 ni = new NotificationInfoV1()
            {
                PluginCode = pluginCode,
                Area = TrnNotificationArea.Import.Wrap(Context),
                Detail = TrnNotificationDetail.OperationCompletedWithError.Wrap(Context),
                Message = message,
                ResourceId = null,
                ResourceUrl = null,
                Timestamp = DateTime.Now
            };
            brdNotification?.BroadcastUser(ni, Context.Data.Settings.Dto, Context.User.Id);
        }

        private MeasurementAlarmSettingsHelperV1 GetCompaniesMeasurementAlarmSettings(ITrnTextEncryptor encryptor)
        {
            var result = new MeasurementAlarmSettingsHelperV1(
                            () => Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadMeasurementAlarmElectricSettings(companyId),
                            (companyId) => TrnModelKey.FromId<SINFOKEY>(companyId, encryptor).IDN);
            return result;
        }

    }
}