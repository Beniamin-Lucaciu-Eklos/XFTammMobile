using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems
{
    public interface ISwMenuItemV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SwMenuItemV1 LoadUserFavorite(string userId, string id);

        List<SwMenuItemV1> SearchUserFavorites(string userId, SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);

        SwMenuItemV1 CreateUserFavorite(string userId, SwMenuItemV1 menuItem);

        int DeleteUserFavorite(string userId, string id);

        List<SwMenuItemV1> Search(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
