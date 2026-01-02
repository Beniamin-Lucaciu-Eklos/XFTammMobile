using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class MdmEndDeviceConfigurationCodeExtensions
    {
        public static string GetMdmEndDeviceConfigurationCodeResource(this string endDeviceConfigurationCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string endDeviceConfigurationCodeResource = manager.GetConstantResource(MdmEndDeviceConfigurationCode.ResourcePrefix, endDeviceConfigurationCode, culture);
            return endDeviceConfigurationCodeResource;
        }

        public static bool IsKnownMdmEndDeviceConfigurationCode(this string endDeviceConfigurationCode)
        {
            return !endDeviceConfigurationCode.IsNullOrWhiteSpace() && MdmEndDeviceConfigurationCode.KnownEndDeviceConfigurationCodes.Contains(endDeviceConfigurationCode);
        }
    }
}
