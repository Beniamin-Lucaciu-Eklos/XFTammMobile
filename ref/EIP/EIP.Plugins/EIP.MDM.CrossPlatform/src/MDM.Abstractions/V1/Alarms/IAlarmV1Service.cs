using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public interface IAlarmV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForApi(WebAlarmV1Constraints constraints, WebAlarmV1Filters filters, TrnSearchSettingsV1 settings);

        List<WebAlarmV1> Search(WebAlarmV1Constraints constraints, WebAlarmV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDto> LoadForExtendedForApi(WebAlarmV1Constraints constraints, string id, TrnSearchSettingsV1 settings);

        WebAlarmExtendedV1 LoadForExtended(WebAlarmV1Constraints constraints, string id);

        TrnDataOutcome<List<TrnDataItemOutcome<string>>> UpdateForApi(WebAlarmV1Constraints constraints, MassiveAlarmUpdateStatusRequestV1 request);

        List<TrnDataItemOutcome<string>> Update(WebAlarmV1Constraints constraints, MassiveAlarmUpdateStatusRequestV1 request);

        void SolveAlarm(string id, DateTime timestamp, string notes);

        TrnDtoCollection SearchForReport(WebAlarmV1Constraints constraints, WebAlarmV1ReportFilters filters, TrnStringFilter operatorCode, TrnReportSettingsV1 settings);

        List<WebAlarmReportV1> SearchForReport(WebAlarmV1Constraints constraints, WebAlarmV1ReportFilters filters, TrnSearchSettingsV1 settings);
        List<TammAlarmDashboardV1> SearchForDashboard(MdmServiceKind service, string companyId, TammAlarmDashboardV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchConstraints(WebAlarmV1Constraints constraints);

        void ValidateSearchFilters(WebAlarmV1Filters filters);

        Task ElaborateDeviceRemovalAlarmTriggersAsync(int maxItemsPerIteration, int maxIterations, DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettings, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken token);
        Task ElaborateDeviceInstallationAlarmTriggersAsync(int maxItemsPerIteration, int maxIterations, DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettings, DeviceAlarmSettingsHelperV1 deviceAlarmSettingsV1, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken token);

        Task DeviceNeverCommunicatingProcessAsync(int maxItemsPerIteration, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, CancellationToken token);
        Task CommunicationStabilityProcessAsync(int maxItemsPerIteration, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, CancellationToken token);
        Task MissingCommunicationsProcessAsync(int maxItemsPerIteration, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, CancellationToken token);

        Task DeviceEventAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettings, CancellationToken token);
        Task DeviceEventAlarmsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token);

        Task CommunicationAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, CancellationToken token);
        Task CommunicationAlarmsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token);

        Task ReadingAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken token);
        Task ReadingAlarmsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token);

        Task LoadProfileAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken token);
        Task LoadProfileAlarmsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token);

        Task DeviceDataAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, CancellationToken token);
        Task DeviceDataAlarmsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token);

        Task ManuallySolvedAlarmsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token);
    }
}