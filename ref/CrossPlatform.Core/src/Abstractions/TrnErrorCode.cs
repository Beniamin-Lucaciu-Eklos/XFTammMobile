using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public abstract class TrnErrorCode
    {
        public const string ResourcePrefix = nameof(TrnErrorCode);

        public const string CriticalError = nameof(CriticalError);
        public const string CriticalServerError = nameof(CriticalServerError);
        public const string CriticalClientError = nameof(CriticalClientError);

        public const string Unauthorized = nameof(Unauthorized);
        public const string UnauthorizedResource = nameof(UnauthorizedResource);
        public const string InvalidLicense = nameof(InvalidLicense);

        public const string CanceledOperation = nameof(CanceledOperation);
        public const string InvalidOperation = nameof(InvalidOperation);
        public const string OperationTimeout = nameof(OperationTimeout);

        public const string ResourceNotFound = nameof(ResourceNotFound);
        public const string MissingParameter = nameof(MissingParameter);
        public const string WrongParameter = nameof(WrongParameter);
        public const string UnmappedValue = nameof(UnmappedValue);
        public const string InvalidKey = nameof(InvalidKey);
        public const string DuplicateKey = nameof(DuplicateKey);
        public const string InvalidConfiguration = nameof(InvalidConfiguration);
        public const string HostNotFound = nameof(HostNotFound);

        public static string GetLocalizedResource(string code, CultureInfo culture, ITrnResourcesService manager)
        {
            try
            {
                string resource = manager.GetConstantResource(ResourcePrefix, code, culture);
                return resource;
            }
            catch
            {
                return code;
            }
        }
    }
}