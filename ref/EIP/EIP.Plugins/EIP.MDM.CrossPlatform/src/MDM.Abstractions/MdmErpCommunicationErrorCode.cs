using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmErpCommunicationErrorCode
    {
        public const string ResourcePrefix = nameof(MdmErpCommunicationErrorCode);

        public const string GenericError = "GenericError";
        public const string WrongFormat = "WrongFormat";
        public const string CommunicationError = "CommunicationError";
    }

    public static class MdmErpCommunicationErrorCodeExtensions
    {
        public static string GetErpCommunicationErrorCodeResource(this string erpCommunicationErrorCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string erpCommunicationErrorCodeResource = manager.GetConstantResource(MdmCommandErrorCode.ResourcePrefix, erpCommunicationErrorCode, culture);
            return erpCommunicationErrorCodeResource;
        }
    }
}
