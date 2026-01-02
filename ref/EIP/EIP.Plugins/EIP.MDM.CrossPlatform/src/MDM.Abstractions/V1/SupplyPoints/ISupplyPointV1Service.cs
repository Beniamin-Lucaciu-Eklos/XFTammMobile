using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    public interface ISupplyPointV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDto> LoadForExtendedForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnStringFilter operatorCode, TrnReportSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForExtendedForApi(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnSearchSettingsV1 settings);

        List<SupplyPointV1> Search(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnStringFilter operatorCode, TrnSearchSettingsV1 settings);

        TrnDataOutcome<SupplyPointV1> Create(MdmServiceKind service, SupplyPointV1 dto);

        TrnDataOutcome<SupplyPointV1> Update(MdmServiceKind service, SupplyPointV1 dto);

        TrnDataOutcome<int> Delete(MdmServiceKind service, string id);

        TrnDataOutcome<int> DeleteForDataSet(MdmServiceKind service, List<string> idItems);

        void ValidateSearchConstraints(SupplyPointV1Constraints constraints);

        void ValidateSearchFilters(SupplyPointV1Filters filters);

        SupplyPointReducedV1 LoadByCode(MdmServiceKind service, string supplyPointCode);

        Task SynchronizeFromMasterTableToTammExtendedTableAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task CheckDataChangeForTriggerCreationAsync(int maxItemsPerIteration, int maxIterations, int updateTresholdInHours, CancellationToken cancellationToken);
    }
}