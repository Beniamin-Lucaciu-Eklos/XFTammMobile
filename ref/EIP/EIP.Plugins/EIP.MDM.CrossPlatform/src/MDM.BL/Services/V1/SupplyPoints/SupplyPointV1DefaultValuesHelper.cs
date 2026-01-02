using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Position;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPoints
{
    internal static class SupplyPointDefaultValuesHelper
    {
        public static void SetDefaultValues(SupplyPointV1 dto, ITrnContext context)
        {
            if (dto.Position == null)
                dto.Position = new PositionV1();

            if (dto.Position.GPSPoint == null)
                dto.Position.GPSPoint = new GPSPointV1();
        }
    }
}
