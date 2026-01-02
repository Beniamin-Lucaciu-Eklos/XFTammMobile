using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidSupplyPoints
{
    public interface IPrepaidSupplyPointV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        PrepaidSupplyPointV1 Load(string id);

        List<PrepaidSupplyPointV1> Search(PrepaidSupplyPointV1Filters filters, TrnSearchSettingsV1 settings);

        PrepaidSupplyPointV1 Update(PrepaidSupplyPointV1 dto);
    }
}
