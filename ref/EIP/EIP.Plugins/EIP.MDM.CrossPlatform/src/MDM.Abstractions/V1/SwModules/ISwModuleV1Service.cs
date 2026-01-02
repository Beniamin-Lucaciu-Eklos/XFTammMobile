using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules
{
    public interface ISwModuleV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SwModuleV1Filters filters, TrnEnumArrayFilter<TrnLanguage> language, TrnReportSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SwModuleV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchFilters(SwModuleV1Filters filters);
    }
}