using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointContracts
{
    public interface ISupplyPointContractV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointContractV1Constraints constraints, SupplyPointContractV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SupplyPointContractV1Constraints constraints, SupplyPointContractV1Filters filters, TrnReportSettingsV1 settings);

        List<SupplyPointContractV1> Search(SupplyPointContractV1Constraints constraints, SupplyPointContractV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<SupplyPointContractV1> Create(MdmServiceKind service, SupplyPointContractV1 dto);

        TrnDataOutcome<SupplyPointContractV1> Update(MdmServiceKind service, SupplyPointContractV1 dto);

        TrnDataOutcome<int> Delete(MdmServiceKind service, string id);

        void ValidateSearchConstraints(SupplyPointContractV1Constraints constraints);

        void ValidateSearchFilters(SupplyPointContractV1Filters filters);
    }
}