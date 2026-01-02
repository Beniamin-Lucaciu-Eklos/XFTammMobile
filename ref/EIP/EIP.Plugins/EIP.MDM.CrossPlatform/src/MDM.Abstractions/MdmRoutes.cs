using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public static class MdmRoutes
    {
        public const string WebFrameworkSwMassiveOperation = "web/framework/userswmassiveoperations";
        public const string WebFrameworkSwMassiveOperationDownloadAttachment = WebFrameworkSwMassiveOperation + "/attachments";

        public static string BuildRoute(string pluginCode, int apiVersion, string relativeUrl)
        {
            return $"api/{pluginCode}/v{apiVersion}/{relativeUrl}".ToString(CultureInfo.InvariantCulture);
        }
    }
}
