using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmCommandErrorCode
    {
        public const string ResourcePrefix = nameof(MdmCommandErrorCode);

        public const string GenericError = "GenericError";
        public const string Expired = "Expired";
        public const string WrongFormat = "WrongFormat";
        public const string Canceled = "Canceled";
        public const string InvalidTicket = "InvalidTicket";
        public const string MissingData = "MissingData";
        public const string MissingWorkForceData = "MissingWorkForceData";
        public const string CommunicationError = "CommunicationError";
        public const string TemporaryHesFailure = "TemporaryHesFailure";
        public const string CommandAlreadyExistOnHes = "CommandAlreadyExistOnHes";
        public const string InvalidParameter = "InvalidParameter";
        public const string SecurityViolation = "SecurityViolation";
        public const string InvalidCommand = "InvalidCommand";
        public const string UnknownDevice = "UnknownDevice";
    }

    public static class MdmCommandErrorCodeExtensions
    {
        public static string GetCommandErrorCodeResource(this string commandErrorCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string commandErrorCodeResource = manager.GetConstantResource(MdmCommandErrorCode.ResourcePrefix, commandErrorCode, culture);
            return commandErrorCodeResource;
        }
    }
}
