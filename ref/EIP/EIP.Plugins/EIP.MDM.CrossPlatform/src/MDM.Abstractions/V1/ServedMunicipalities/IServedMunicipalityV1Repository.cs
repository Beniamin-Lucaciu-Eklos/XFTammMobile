using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities
{
    public interface IServedMunicipalityV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        ServedMunicipalityV1 Load(string companyId, string id);
        List<ServedMunicipalityV1> Search(ServedMunicipalityV1Constraints constraints, ServedMunicipalityV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
