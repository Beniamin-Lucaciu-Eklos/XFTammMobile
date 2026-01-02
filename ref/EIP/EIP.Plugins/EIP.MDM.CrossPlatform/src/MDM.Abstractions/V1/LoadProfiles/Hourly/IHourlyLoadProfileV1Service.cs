using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    public interface IHourlyLoadProfileV1Service : IMdmService<IMdmUnitOfWork>
    {
        void ValidateSearchConstraints(HourlyLoadProfileV1Constraints constraints);
        void ValidateSearchFilters(HourlyLoadProfileV1Filters filters);
        TrnDataOutcome<TrnDto> LoadForApi(HourlyLoadProfileV1Constraints constraints, string supplyPointCode, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApi(HourlyLoadProfileV1Constraints constraints, HourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(HourlyLoadProfileV1Constraints constraints, HourlyLoadProfileV1Filters filters, TrnReportSettingsV1 settings);

        TrnDataOutcome<List<TrnDataItemOutcome<HourlyLoadProfileRawDataV1>>> CreateForTammMobileDataSet(IEnumerable<TammMobileHourlyLoadProfileRawDataV1> dtoItems, MdmExternalDataSource source, TrnDataItemOutcomeSettings settings);

        Task WorkFlowManager_SendUnknownHourlyLoadProfilesExportedToTammAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalHourlyLoadProfilesExportedItemsAsync(int maxItemsPerIteration, uint thresholdDays, CancellationToken cancellationToken);
    }
}