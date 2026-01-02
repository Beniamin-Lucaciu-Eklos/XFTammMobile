using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    public interface IDailyLoadProfileV1Service : IMdmService<IMdmUnitOfWork>
    {
        void ValidateSearchConstraints(DailyLoadProfileV1Constraints constraints);
        void ValidateSearchFilters(DailyLoadProfileV1Filters filters);
        TrnDataOutcome<TrnDto> LoadForApi(DailyLoadProfileV1Constraints constraints, string supplyPointCode, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApi(DailyLoadProfileV1Constraints constraints, DailyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(DailyLoadProfileV1Constraints constraints, DailyLoadProfileV1Filters filters, TrnReportSettingsV1 settings);
    }
}