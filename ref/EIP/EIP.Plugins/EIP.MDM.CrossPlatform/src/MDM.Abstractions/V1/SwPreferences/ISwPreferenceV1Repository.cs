using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwPreferences
{
    public interface ISwPreferenceV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SwPreferenceV1 Load(string id);

        List<SwPreferenceV1> Search(SwPreferenceV1Filters filters, TrnSearchSettingsV1 settings);

        SwPreferenceV1 Create(SwPreferenceV1 dto);

        SwPreferenceV1 Update(SwPreferenceV1 dto);

        int Delete(string id);
        int DeleteByKey(string keyTpref);
    }
}
