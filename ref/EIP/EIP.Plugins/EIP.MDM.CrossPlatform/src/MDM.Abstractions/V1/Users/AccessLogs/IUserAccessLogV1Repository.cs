using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs
{
    public interface IUserAccessLogV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<UserAccessLogV1> Search(UserAccessLogV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
