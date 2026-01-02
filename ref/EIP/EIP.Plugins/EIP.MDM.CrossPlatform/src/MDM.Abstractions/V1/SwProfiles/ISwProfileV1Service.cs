using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles
{
    public interface ISwProfileV1Service : IMdmService<IMdmUnitOfWork>
    {
        SwProfileV1 Load(string id, bool includeMenuItems);

        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDto> LoadForWfmApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SwProfileV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchAvailableSwProfilesForLoggedUserApi(SwProfileV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SwProfileV1Filters filters, TrnReportSettingsV1 settings);

        void ValidateSearchFilters(SwProfileV1Filters filters);

        TrnDataOutcome<SwProfileV1> Create(SwProfileV1 dto);

        TrnDataOutcome<SwProfileV1> Update(SwProfileV1 dto);

        TrnDataOutcome<int> Delete(string id);

        TrnDataOutcome<int> DeleteForDataSet(List<string> idItems);

        List<SwMenuItemV1> SearchForLoggedUserEnabledSwMenus(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);

        List<SwMenuItemV1> SearchForSwProfileMenus(string profileId, SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);

        List<SwMenuItemV1> SearchForCompanyAllowedMenus(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);

        List<SwFeatureV1> SearchForCompanyAllowedFeatures(SwFeatureV1Filters filters, TrnSearchSettingsV1 settings);
    }
}