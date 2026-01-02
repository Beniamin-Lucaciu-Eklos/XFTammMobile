using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets
{
    public interface IServedMunicipalityStreetV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        ServedMunicipalityStreetV1 Load(string companyId, string id);
        List<ServedMunicipalityStreetV1> Search(ServedMunicipalityStreetV1Constraints constraints, ServedMunicipalityStreetV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
