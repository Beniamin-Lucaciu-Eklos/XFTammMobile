using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.RegisteredMeters
{
    public static class RegisteredMeterV1MappingHelper
    {
        public static RegisteredMeterV1 MapRegisteredMeterV1(MSEEx mseEx, Dictionary<string, M_PLG> m_plgDefault, ITrnContext context)
        {
            RegisteredMeterV1 dto = new RegisteredMeterV1();

            if (!mseEx.IsValid())
                return dto;

            WarehouseMeterV1MappingHelper.MapWithBaseWarehouseMeterV1(dto, mseEx, m_plgDefault, context);

            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(mseEx, context);
            dto.InstalledMeter = SupplyPointMeterV1MappingHelper.MapInstalledMeterV1(mseEx, context);

            return dto;
        }
    }
}