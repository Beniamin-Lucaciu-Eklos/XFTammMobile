using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles
{
    public interface ISwProfileV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SwProfileV1 Load(string id, bool includeMenuItems = true);
        SwProfileReducedV1 LoadForReduced(string id);
        List<SwProfileReducedV1> SearchForReduced(SwProfileV1Filters filters, TrnSearchSettingsV1 settings);
        SwProfileV1 Create(SwProfileV1 dto);
        SwProfileV1 Update(SwProfileV1 dto);
        int Delete(string id);
        int DeleteForDataSet(List<string> idItems);

        List<SwFeatureV1> SearchForSwProfileFeatures(string id, TrnSearchSettingsV1 settings);
        List<SwFeatureV1> SearchForCompanyAllowedFeatures(SwFeatureV1Filters filters, TrnSearchSettingsV1 settings);

        List<SwMenuItemV1> SearchForUserEnabledSwMenus(string userId, SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);
        List<SwMenuItemV1> SearchForSwProfileMenus(string profileId, SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);
        List<SwMenuItemV1> SearchForCompanyAllowedMenus(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);

        bool isProfileConnected(string id);
        bool HasAdminPermission(string id);
    }
}
