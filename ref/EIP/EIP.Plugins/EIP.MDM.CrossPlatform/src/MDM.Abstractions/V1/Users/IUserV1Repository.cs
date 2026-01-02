using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users
{
    public interface IUserV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalUserV1 Load(string id);

        LoggedUserV1 LoadLoggedUser(string operatorCode);

        List<UserV1> Search(UserV1Filters filters, TrnSearchSettingsV1 settings);
        bool ExistsUserV1(string kauth);

        UserV1 Create(UserV1 item, string kauth);

        UserV1 Update(UserV1 dto);
        UserV1 UpdateLinkedOperators(UserV1 dto, bool reloadDto = false);
        int UpdateUserName(string id, string userName);
        int UpdateLastAccessInfo(string id, DateTime lastAccess);

        int Delete(string id);

        string GetOperatorCode(UserV1 item);

        IMdmUser MapMdmUser(UserV1 user, string token);

    }
}
