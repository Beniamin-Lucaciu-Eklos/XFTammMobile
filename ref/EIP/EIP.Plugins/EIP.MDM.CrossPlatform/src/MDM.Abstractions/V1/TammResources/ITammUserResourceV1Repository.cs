using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources
{
    public interface ITammUserResourceV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<TammResourceV1> SearchForCompanyResources(MdmEnvironmentKind environment, string companyId, TammResourceV1Filters filters, TrnSearchSettingsV1 settings);
        List<TammResourceV1> SearchForCompanyProfileResources(MdmEnvironmentKind environment, string companyProfileId, TammResourceV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
