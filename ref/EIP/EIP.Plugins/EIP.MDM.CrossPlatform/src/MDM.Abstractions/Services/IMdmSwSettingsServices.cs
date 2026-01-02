using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmSwSettingsServices : ITrnDIDependent<IMdmUnitOfWork>
    {
        SwSettingV1 Load(string id);
        List<SwSettingBaseInfoV1> Search(string companyId, TrnStringArrayFilter parameters);
    }
}
