using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.Tamm.Abstractions;
namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings
{
    internal static class InternalReadingRawDataV1DefaultValuesHelper
    {
        public static void SetDefaultValues(InternalReadingRawDataV1 dto, ITrnContext context)
        {
            dto.NormalizeDeviceRawInfo();

            if (!dto.Origin.HasValue)
                dto.Origin = MdmReadingOrigin.Spontaneous;
        }
    }
}
