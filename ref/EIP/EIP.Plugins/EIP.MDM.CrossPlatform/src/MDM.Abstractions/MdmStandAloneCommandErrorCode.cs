using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmStandAloneCommandErrorCode
    {
        public const string ResourcePrefix = nameof(MdmStandAloneCommandErrorCode);

        public const string GenericError = "GenericError";
        public const string Expired = "Expired";
        public const string Canceled = "Canceled";
        public const string NotificationFailed = "NotificationFailed";
        public const string ValidationFailed = "ValidationFailed";
        public const string CommandCreationFailed = "CommandCreationFailed";
    }

    public static class MdmStandAloneCommandErrorCodeExtensions
    {
        public static string GetStandAloneCommandErrorCodeResource(this string commandErrorCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string commandErrorCodeResource = manager.GetConstantResource(MdmStandAloneCommandErrorCode.ResourcePrefix, commandErrorCode, culture);
            return commandErrorCodeResource;
        }
    }
}
