using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public interface IDeviceCommunicationSessionStatisticsV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(DeviceCommunicationSessionStatisticsV1Constraints constraints, string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDto> LoadExtendedForApi(DeviceCommunicationSessionStatisticsV1Constraints constraints, string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDto> LoadForApi(DeviceCommunicationSessionStatisticsTestV1Constraints constraints, string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApi(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchExtendedForApi(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsExtendedV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApi(DeviceCommunicationSessionStatisticsTestV1Constraints constraints, DeviceCommunicationTestV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsV1Filters filters, TrnReportSettingsV1 settings);
        TrnDtoCollection SearchForDeviceCommunicationSessionStatisticsTestReport(DeviceCommunicationSessionStatisticsTestV1Constraints constraints, DeviceCommunicationTestV1Filters filters, TrnReportSettingsV1 settings);
        void ValidateSearchConstraints(DeviceCommunicationSessionStatisticsTestV1Constraints constraints);
        void ValidateSearchConstraints(DeviceCommunicationSessionStatisticsV1Constraints constraints);
        void ValidateSearchFilters(DeviceCommunicationSessionStatisticsV1Filters filters);
        void ValidateSearchFilters(DeviceCommunicationTestV1Filters filters);
        TrnDataOutcome<List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>>> CreateForDataSet(IEnumerable<DeviceCommunicationSessionStatisticsRawDataV1> items, TrnDataItemOutcomeSettings settings);

        Task ImportNewItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ImportItemsForReportingAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ProcessAlarmsAsync(int maxItemsPerIteration, int maxIterations, DeviceAlarmSettingsHelperV1 deviceAlarmSettingsHelper, CancellationToken cancellationToken);
        Task ImportDailyDeviceCommunicationStatisticItemsAsync(int maxItemsPerIteration, int maxIterations, uint dailyDeviceCommunicationStatisticsThreshold, CancellationToken cancellationToken);
        Task CleanupDeviceCommunicationHistoryAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken cancellationToken);

        Task CalculatesExpectedDailyDeviceCommunicationsAsync(int maxItemsPerIteration, int maxIterations, uint numberOfDaysToGenerate, CancellationToken cancellationToken);
        TrnDataOutcome<DeviceCommunicationTestV1> EnqueueForApi(DeviceCommunicationSessionStatisticsTestV1Constraints constraints, DeviceCommunicationTestRequestV1 request);
        Task MarkAsFailedPendingCommunicationTestsAsync(int maxItemsPerIteration, int maxIterations, uint pendingDaysThreshold, CancellationToken cancellationToken);
    }
}