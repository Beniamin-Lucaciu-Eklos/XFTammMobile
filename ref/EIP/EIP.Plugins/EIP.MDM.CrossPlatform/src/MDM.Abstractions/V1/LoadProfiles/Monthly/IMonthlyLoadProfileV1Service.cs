using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    public interface IMonthlyLoadProfileV1Service : IMdmService<IMdmUnitOfWork>
    {
        void ValidateSearchConstraints(MonthlyLoadProfileV1Constraints constraints);
        void ValidateSearchFilters(MonthlyLoadProfileV1Filters filters);
        TrnDataOutcome<TrnDto> LoadForApi(MonthlyLoadProfileV1Constraints constraints, string supplyPointCode, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApi(MonthlyLoadProfileV1Constraints constraints, MonthlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(MonthlyLoadProfileV1Constraints constraints, MonthlyLoadProfileV1Filters filters, TrnReportSettingsV1 settings);
    }
}