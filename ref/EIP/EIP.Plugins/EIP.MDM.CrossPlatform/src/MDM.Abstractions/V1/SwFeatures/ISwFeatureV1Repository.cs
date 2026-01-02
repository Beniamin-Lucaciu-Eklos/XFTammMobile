using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures
{
    public interface ISwFeatureV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<SwFeatureV1> Search(SwFeatureV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
