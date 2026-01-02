using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters
{
    public interface ISupplyPointMeterV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointMeterV1Constraints constraints, SupplyPointMeterV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SupplyPointMeterV1Constraints constraints, SupplyPointMeterV1Filters filters, TrnReportSettingsV1 settings);

        List<SupplyPointMeterV1> Search(SupplyPointMeterV1Constraints constraints, SupplyPointMeterV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<SupplyPointMeterV1> Create(MdmServiceKind service, SupplyPointMeterV1 dto);

        TrnDataOutcome<SupplyPointMeterV1> Update(MdmServiceKind service, SupplyPointMeterV1 dto);

        TrnDataOutcome<int> Delete(MdmServiceKind service, string id);

        void ValidateSearchConstraints(SupplyPointMeterV1Constraints constraints);

        void ValidateSearchFilters(SupplyPointMeterV1Filters filters);

        InternalSupplyPointMeterV1 SearchForCurrentOrDefault(TrnStringFilter deviceId, TrnStringFilter supplyPointId, TrnStringFilter supplyPointCode, TrnSearchSettingsV1 settings);

        Task SynchronizeFromMasterTableToTammExtendedTableAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task CheckDataChangeForTriggerCreationAsync(int maxItemsPerIteration, int maxIterations, int processLinesOlderInHour, CancellationToken cancellationToken);
    }
}