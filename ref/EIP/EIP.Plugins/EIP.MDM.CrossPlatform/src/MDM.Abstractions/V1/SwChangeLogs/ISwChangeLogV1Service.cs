using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwChangeLogs
{
    public interface ISwChangeLogV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForApi(SwChangeLogV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SwChangeLogV1Filters filters, TrnEnumArrayFilter<TrnLanguage> language, TrnReportSettingsV1 settings);

        void ValidateSearchFilters(SwChangeLogV1Filters filters);
    }
}