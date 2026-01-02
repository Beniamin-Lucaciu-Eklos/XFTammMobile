using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings
{
    public interface ISwSettingV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SwSettingV1 Load(string id);

        List<SwSettingV1> SearchByParams(string companyId, string param);

        List<SwSettingBaseInfoV1> Search(string companyId, TrnStringArrayFilter parameters);

        SwSettingV1 Create(SwSettingV1 dto);

        SwSettingV1 Create(string companyId, SwSettingBaseInfoV1 dto);

        SwSettingV1 Update(SwSettingV1 dto);

        SwSettingV1 CreateOrUpdate(SwSettingV1 item);

        int Delete(string companyId, string param);

        DefaultWorkOrderCommandSettingsV1 SearchForCompanyDefaultWorkOrderCommandSettings(string companyId, bool useHardcodedSettings = false);

        DefaultWorkOrderCommandSettingsV1 Create(string companyId, DefaultWorkOrderCommandSettingsV1 commandSettings);
    }
}