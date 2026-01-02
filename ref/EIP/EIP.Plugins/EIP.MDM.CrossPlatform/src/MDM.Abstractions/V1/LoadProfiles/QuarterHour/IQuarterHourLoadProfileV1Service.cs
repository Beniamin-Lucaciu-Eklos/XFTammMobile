using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour
{
    public interface IQuarterHourLoadProfileV1Service : IMdmService<IMdmUnitOfWork>
    {
        void ValidateSearchConstraints(QuarterHourlyLoadProfileV1Constraints constraints);
        void ValidateSearchFilters(QuarterHourlyLoadProfileV1Filters filters);

        TrnDataOutcome<TrnDto> LoadForApi(QuarterHourlyLoadProfileV1Constraints constraints, string supplyPointCode, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApi(QuarterHourlyLoadProfileV1Constraints constraints, QuarterHourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(QuarterHourlyLoadProfileV1Constraints constraints, QuarterHourlyLoadProfileV1Filters filters, TrnReportSettingsV1 settings);
        TrnDataOutcome<List<TrnDataItemOutcome<QuarterHourLoadProfileRawDataV1>>> CreateForDataSet(IEnumerable<QuarterHourLoadProfileRawDataV1> dtoItems, MdmExternalDataSource source, TrnDataItemOutcomeSettings settings);
        Task WorkFlowManager_PerformInsertIntoProcessingTableAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowManager_PerformPrevalidationBaseAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(int maxItemsPerIteration, int maxIterations, int cutOffMinutesThresholdForExport, uint monthsBackward, CancellationToken cancellationToken);
        Task WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken cancellationToken);
        Task WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        TrnDataOutcome<TrnDtoCollection> LoadRateStatistics(QuarterHourlyLoadProfileV1Constraints constraints, string supplyPointCode, TrnSearchSettingsV1 settings);
        Task WorkFlowElaboratedManager_CleanupQuarterHourLoadProfileHistoryAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken cancellationToken);
        Task VerifyRejectedForImportAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
    }
}