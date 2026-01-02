using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants
{
    public interface IPlantV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(PlantV1Constraints constraints, PlantV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(PlantV1Constraints constraints, PlantV1Filters filters, TrnReportSettingsV1 settings);

        List<PlantV1> Search(PlantV1Constraints constraints, PlantV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchConstraints(PlantV1Constraints constraints);

        void ValidateSearchFilters(PlantV1Filters filters);
    }
}