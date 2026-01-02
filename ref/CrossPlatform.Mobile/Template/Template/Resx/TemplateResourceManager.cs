using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public class TemplateResourceManager : TrnResourceManager
    {
        private static readonly Lazy<TemplateResourceManager> _instance = new Lazy<TemplateResourceManager>(() => new TemplateResourceManager());

        private TemplateResourceManager()
        {
            AddResourceSet("ClientResources", Terranova.CrossPlatform.Mobile.Template.Resx.AppResources.ResourceManager);
        }

        public static TemplateResourceManager Instance => _instance.Value;

        public override string GetErrorMessage(string errorCode, CultureInfo culture, string additionalInformations, params TrnPropertyKvp[] properties)
        {
            string message = null;
            try
            {
                string fullAdditionalInformations = null;

                if (!additionalInformations.IsNullOrWhiteSpace())
                {
                    fullAdditionalInformations = string.Format(GetResource("AdditionalInformationsMask", culture), additionalInformations);
                }

                string errorCodeResource;
                switch (errorCode)
                {
                    case TrnErrorCode.CriticalServerError:
                    case TrnErrorCode.CriticalClientError:
                    case TrnErrorCode.Unauthorized:
                    case TrnErrorCode.UnauthorizedResource:
                    case TrnErrorCode.InvalidOperation:
                    case TrnErrorCode.ResourceNotFound:
                    case TrnErrorCode.MissingParameter:
                    case TrnErrorCode.WrongParameter:
                    case TrnErrorCode.InvalidKey:
                    case TrnErrorCode.DuplicateKey:
                    case TrnErrorCode.InvalidConfiguration:
                    case TrnErrorCode.HostNotFound:
                    case TrnErrorCode.InvalidLicense:
                        errorCodeResource = errorCode.GetErrorCodeResource(this, culture);
                        var detailsMessage = GetDetailsMessage(properties.SafeJoin(TrnSeparators.PropertiesSeparator), culture);
                        message = $"{errorCodeResource}.";
                        message += !detailsMessage.IsNullOrWhiteSpace() ? $" {detailsMessage}." : string.Empty;
                        message += !fullAdditionalInformations.IsNullOrWhiteSpace() ? $" {fullAdditionalInformations}" : string.Empty;
                        break;

                    default:
                        errorCodeResource = errorCode.GetErrorCodeResource(this, culture);
                        message = $"{errorCodeResource}. {fullAdditionalInformations}".Trim();
                        break;
                }
            }
            catch (Exception ex)
            {
                message = $"ErrorCode: {errorCode} - {ex.Message}";
            }

            return message;
        }

        private string GetDetailsMessage(string detailsMessage, CultureInfo culture)
        {
            string fullDetailsMessage = !detailsMessage.IsNullOrWhiteSpace() ? string.Format(GetResource("DetailsMessageMask", culture), detailsMessage) : null;
            return fullDetailsMessage;
        }
    }
}
