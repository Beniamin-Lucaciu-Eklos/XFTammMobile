using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports
{
    public interface ISwCustomReportV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SwCustomReportV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SwCustomReportV1Filters filters, TrnReportSettingsV1 settings);

        TrnDtoCollection SearchForCustomReport(SwCustomReportV1ExecutionFilters filters, TrnReportSettingsV1 settings);

        void ValidateSearchFilters(SwCustomReportV1Filters filters);

        void ValidateSearchFiltersForExecution(SwCustomReportV1ExecutionFilters filters);
    }
}