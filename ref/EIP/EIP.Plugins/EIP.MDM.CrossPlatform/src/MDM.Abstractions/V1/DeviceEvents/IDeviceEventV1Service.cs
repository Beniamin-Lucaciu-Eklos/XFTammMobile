using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    public interface IDeviceEventV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForApi(DeviceEventV1Constraints constraints, DeviceEventV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDataOutcome<List<TrnDataItemOutcome<DeviceEventRawDataV1>>> CreateForDataSet(IEnumerable<DeviceEventRawDataV1> dtoItems, MdmExternalDataSource source, TrnDataItemOutcomeSettings settings);
        TrnDataOutcome<List<TrnDataItemOutcome<DeviceEventRawDataV1>>> CreateForTammMobileDataSet(IEnumerable<TammMobileDeviceEventRawDataV1> dtoItems, TrnDataItemOutcomeSettings settings);
        Task ImportItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ProcessNewItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ProcessForAlarmGenerationAsync(int maxItemsPerIteration, int maxIterations, DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettings, CancellationToken cancellationToken);
        Task DeviceEventsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken cancellationToken);
        Task VerifyRejectedForImportAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowManager_SendUnknownDeviceEventsExportedToTammAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalDeviceEventsExportedItemsAsync(int maxItemsPerIteration, uint thresholdDays, CancellationToken cancellationToken);
    }
}