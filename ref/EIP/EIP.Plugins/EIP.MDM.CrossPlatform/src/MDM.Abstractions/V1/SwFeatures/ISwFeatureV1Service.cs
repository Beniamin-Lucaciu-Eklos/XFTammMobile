using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures
{
    public interface ISwFeatureV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForApi(SwFeatureV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchBySwProfileForApi(string swProfileId, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SwFeatureV1Filters filters, TrnReportSettingsV1 settings);

        List<SwFeatureV1> SearchBySwProfile(string swProfileId, TrnSearchSettingsV1 settings);

        void ValidateSearchFilters(SwFeatureV1Filters filters);
    }
}