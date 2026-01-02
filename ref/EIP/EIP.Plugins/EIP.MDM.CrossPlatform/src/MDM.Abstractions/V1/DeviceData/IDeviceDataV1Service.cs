using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    public interface IDeviceDataV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(DeviceDataV1Constraints constraints, string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDto> LoadForExtendedApi(DeviceDataV1Constraints constraints, string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApi(DeviceDataV1Constraints constraints, DeviceDataV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForExtendedApi(DeviceDataV1Constraints constraints, DeviceDataExtendedV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(DeviceDataV1Constraints constraints, DeviceDataV1Filters filters, TrnReportSettingsV1 settings);
        void ValidateSearchConstraints(DeviceDataV1Constraints constraints);
        void ValidateSearchFilters(DeviceDataV1Filters filters);
        TrnDataOutcome<List<TrnDataItemOutcome<DeviceRawDataV1>>> CreateForDataSetApi(IEnumerable<DeviceRawDataV1> dtoItems, MdmExternalSoftware source, TrnDataItemOutcomeSettings settings);
        DeviceRawDataV1 Create(DeviceRawDataV1 dto, MdmExternalSoftware source, DateTime? receivingDate, MdmDataSourceKind dataSourceKind);
        Task ImportNewItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ImportForReportingAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task PrepareExportAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ProcessForAlarmGenerationAsync(int maxItemsPerIteration, int maxIterations, DeviceAlarmSettingsHelperV1 deviceAlarmSettingsHelper, CancellationToken cancellationToken);
        Task CleanProcessedDataAsync(int maxItemsPerIteration, int maxIterations, uint processedDataCleanupDays, uint processedDataCleanupExportDays, CancellationToken cancellationToken);

        Task SendDeviceDataToRetiEnergiaV1Async(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
    }
}