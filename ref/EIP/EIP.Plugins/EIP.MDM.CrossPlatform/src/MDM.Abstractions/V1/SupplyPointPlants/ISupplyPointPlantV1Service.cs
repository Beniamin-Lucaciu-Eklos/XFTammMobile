using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointPlants
{
    public interface ISupplyPointPlantV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointPlantV1Constraints constraints, SupplyPointPlantV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SupplyPointPlantV1Constraints constraints, SupplyPointPlantV1Filters filters, TrnReportSettingsV1 settings);

        List<SupplyPointPlantV1> Search(SupplyPointPlantV1Constraints constraints, SupplyPointPlantV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchConstraints(SupplyPointPlantV1Constraints constraints);
        void ValidateSearchFilters(SupplyPointPlantV1Filters filters);
    }
}