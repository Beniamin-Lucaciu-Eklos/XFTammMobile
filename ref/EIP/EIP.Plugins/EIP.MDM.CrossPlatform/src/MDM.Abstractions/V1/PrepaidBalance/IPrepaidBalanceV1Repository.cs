using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidBalance
{
    public interface IPrepaidBalanceV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<PrepaidBalanceV1> Search(PrepaidBalanceV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
