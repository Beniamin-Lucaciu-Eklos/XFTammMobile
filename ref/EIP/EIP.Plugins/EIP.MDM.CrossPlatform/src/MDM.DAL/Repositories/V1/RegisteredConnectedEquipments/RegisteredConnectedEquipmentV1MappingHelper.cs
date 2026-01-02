using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredConnectedEquipments;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointConnectedEquipments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseConnectedEquipments;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.RegisteredConnectedEquipments
{
    public static class RegisteredConnectedEquipmentV1MappingHelper
    {
        public static RegisteredConnectedEquipmentV1 MapRegisteredConnectedEquipmentV1(MSEEx mseEx, ITrnContext context)
        {
            RegisteredConnectedEquipmentV1 dto = new RegisteredConnectedEquipmentV1();

            if (!mseEx.IsValid())
                return dto;

            WarehouseConnectedEquipmentV1MappingHelper.MapWithBaseWarehouseConnectedEquipmentV1(dto, mseEx, context);

            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(mseEx, context);
            dto.InstalledConnectedEquipment = SupplyPointConnectedEquipmentV1MappingHelper.MapInstalledConnectedEquipmentV1(mseEx, context);

            return dto;
        }
    }
}