using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData
{
    internal static class DeviceRawDataV1DefaultValuesHelper
    {
        public static void SetDefaultValues(this DeviceRawDataV1 dto, ITrnContext context)
        {
            if (dto.DeviceSerialNumber.IsNullOrEmpty())
                dto.DeviceSerialNumber = "#";

            if (dto.RemoteReadingId.IsNullOrEmpty())
                dto.RemoteReadingId = "#";
        }
    }
}