using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.WebApi.Query;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public interface IReadingV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForApi(ReadingV1Constraints constraints, ReadingV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(ReadingV1Constraints constraints, ReadingV1Filters filters, TrnReportSettingsV1 settings);

        void ValidateSearchConstraints(ReadingV1Constraints constraints);
        void ValidateSearchFilters(ReadingV1Filters filters);
        TrnUploadDataSettings ValidateUploadDataSettings(TrnUploadDataSettings settings);

        TrnDataOutcome<List<TrnDataItemOutcome<ReadingRawDataV1>>> CreateForDataSet(IEnumerable<ReadingRawDataV1> items, MdmExternalDataSource source, TrnUploadDataSettings settings);

        TrnDataOutcome<List<TrnDataItemOutcome<ReadingRawDataV1>>> CreateForTammMobileDataSet(IEnumerable<TammMobileReadingRawDataV1> dtoItems, TrnUploadDataSettings settings);

        Task ImportNewItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);


        Task WorkFlowElaboratedManagerAsync(int maxItemsPerIteration, int maxIterations, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken cancellationToken);
        Task WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken cancellationToken);
        Task WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowElaboratedManager_PerfomCleanupReadingHistoryItemsAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken cancellationToken);
        Task WorkFlowManager_SendUnknownReadingsExportedToTammAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalReadingsExportedItemsAsync(int maxItemsPerIteration, uint thresholdDays, CancellationToken cancellationToken);
        Task VerifyRejectedForImportAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
    }
}