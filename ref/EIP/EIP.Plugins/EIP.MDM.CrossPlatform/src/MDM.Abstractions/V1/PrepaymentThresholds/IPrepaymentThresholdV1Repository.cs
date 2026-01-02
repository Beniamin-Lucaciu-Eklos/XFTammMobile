using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaymentThresholds
{
    public interface IPrepaymentThresholdV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        PrepaymentThresholdV1 Load(string id);

        List<PrepaymentThresholdV1> Search(PrepaymentThresholdV1Filters filters, TrnSearchSettingsV1 settings);

        PrepaymentThresholdV1 Create(PrepaymentThresholdV1 dto);

        PrepaymentThresholdV1 Update(PrepaymentThresholdV1 dto);
    }
}
