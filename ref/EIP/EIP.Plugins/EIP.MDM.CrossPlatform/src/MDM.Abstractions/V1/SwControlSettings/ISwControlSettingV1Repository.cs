using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwControlSettings
{
    public interface ISwControlSettingV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SwControlSettingV1 Load(string id);

        List<SwControlSettingV1> Search(SwControlSettingV1Filters filters, TrnSearchSettingsV1 settings);

        SwControlSettingV1 Create(SwControlSettingV1 dto);

        SwControlSettingV1 Update(SwControlSettingV1 dto);

        int Delete(string id);
        int DeleteBy(string idctl, string idel, string typp);
    }
}
