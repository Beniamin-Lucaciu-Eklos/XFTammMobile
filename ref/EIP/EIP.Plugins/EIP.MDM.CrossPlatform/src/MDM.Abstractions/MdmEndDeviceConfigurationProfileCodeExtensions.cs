using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class MdmEndDeviceConfigurationProfileCodeExtensions
    {
        public static string GetMdmEndDeviceConfigurationProfileCodeResource(this string endDeviceConfigurationProfileCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string endDeviceConfigurationProfileCodeResource = manager.GetConstantResource(MdmEndDeviceConfigurationProfileCode.ResourcePrefix, endDeviceConfigurationProfileCode, culture);
            return endDeviceConfigurationProfileCodeResource;
        }

        public static bool IsKnownMdmEndDeviceConfigurationProfileCode(this string endDeviceConfigurationProfileCode)
        {
            return !endDeviceConfigurationProfileCode.IsNullOrWhiteSpace() && MdmEndDeviceConfigurationProfileCode.KnownEndDeviceConfigurationProfilesCode.Contains(endDeviceConfigurationProfileCode);
        }

        public static bool IsPairMdmEndDeviceConfigurationProfileCode(this string endDeviceConfigurationProfileCode)
        {
            return !endDeviceConfigurationProfileCode.IsNullOrWhiteSpace() && MdmEndDeviceConfigurationProfileCode.PairEndDeviceConfigurationProfilesCode.Contains(endDeviceConfigurationProfileCode);
        }

        public static bool IsUnpairMdmEndDeviceConfigurationProfileCode(this string endDeviceConfigurationProfileCode)
        {
            return !endDeviceConfigurationProfileCode.IsNullOrWhiteSpace() && MdmEndDeviceConfigurationProfileCode.UnpairEndDeviceConfigurationProfilesCode.Contains(endDeviceConfigurationProfileCode);
        }
    }
}
