using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operations;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Rejected
{
    public interface ILoadProfileRejectedV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<LoadProfileRejectedV1> SearchForRejected(LoadProfileRejectedV1Constraints constraints, LoadProfileRejectedV1Filters filters, TrnSearchSettingsV1 settings);
    }
}