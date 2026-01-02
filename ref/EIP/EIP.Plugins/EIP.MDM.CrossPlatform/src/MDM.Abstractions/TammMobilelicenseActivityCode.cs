using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class TammMobileLicenseActivityCode
    {
        public const string ResourcePrefix = nameof(TammMobileLicenseActivityCode);

        public const string LicenseTokenAssignment = "LicenseTokenAssignment";
        public const string LicenseDeviceRegistration = "LicenseDeviceRegistration";
        public const string LicenseRefusalAssignment = "LicenseRefusalAssignment";
        public const string LicenseDisabling = "LicenseDisabling";
        public const string LicenseEnabling = "LicenseEnabling";
        public const string LicenseTokenRenew = "LicenseTokenRenew";
        public const string LicenseRequest = "LicenseRequest";
    }

    public static class TammMobileLicenseActivityCodeExtensions
    {
        public static string GetTammMobileLicenseActivityCodeCodeResource(this string tammMobileLicenseActivityCodeCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string resource = manager.GetConstantResource(TammMobileLicenseActivityCode.ResourcePrefix, tammMobileLicenseActivityCodeCode, culture);
            return resource;
        }
    }
}
