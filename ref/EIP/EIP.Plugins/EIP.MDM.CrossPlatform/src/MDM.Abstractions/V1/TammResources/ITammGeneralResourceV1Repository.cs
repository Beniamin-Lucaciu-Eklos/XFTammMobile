using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources
{
    public interface ITammGeneralResourceV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<TammResourceV1> Search(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
