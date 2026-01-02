using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;

namespace SACObjects.Abstractions;

public class SacAppOptionsFromAppConfigInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new SacAppOptions();
        options.Name = SacAppOptions.ApplicationName;
        options.Description = $"{SacAppOptions.ApplicationName}";

        var platformService = serviceProvider.GetRequiredService<ISacPlatformService>();
        options.Version = platformService.GetVersion();

        options.HostId = Environment.MachineName;

        options.MaxSerializableItems = ConfigurationManager.AppSettings["MaxSerializableItems"].TryParseAsInt(CultureInfo.InvariantCulture);
        options.HideDisturbedValidationLandis = ConfigurationManager.AppSettings["HideDisturbedValidationLandis"].TryParseAsBoolean() ?? false;
        options.HideFlowValidation = ConfigurationManager.AppSettings["HideFlowValidation"].TryParseAsBoolean() ?? false;
        options.HideInternalErrorValidation = ConfigurationManager.AppSettings["HideInternalErrorValidation"].TryParseAsBoolean() ?? false;
        options.HideGenericErrorValidation = ConfigurationManager.AppSettings["HideGenericErrorValidation"].TryParseAsBoolean() ?? false;
        options.HideClockValidation = ConfigurationManager.AppSettings["HideClockValidation"].TryParseAsBoolean() ?? false;
        options.FiorentiniAquosValveTiming = ConfigurationManager.AppSettings["FiorentiniAquos_ValveTiming"];
        options.NbIoTCommandResponseTimeout = ConfigurationManager.AppSettings["NBIOT_command_response_timeout"].TryParseAsInt(CultureInfo.InvariantCulture) ?? 0;
        options.DelayForSwitchLandis = ConfigurationManager.AppSettings["DelayForSwitchLandis"].TryParseAsInt(CultureInfo.InvariantCulture);
        options.MetersitHourlyProfile = ConfigurationManager.AppSettings["MetersitHourlyProfile"].TryParseAsBoolean() ?? false;
        options.MetersitMaxDaysNumberPerRequest = ConfigurationManager.AppSettings["MetersitMaxDaysNumberPerRequest"].TryParseAsUshort(CultureInfo.InvariantCulture);
        options.ReceiveTimeout = ConfigurationManager.AppSettings["ReceiveTimeout"].TryParseAsInt(CultureInfo.InvariantCulture);
        options.SendingAttempts = ConfigurationManager.AppSettings["SendingAttempts"].TryParseAsUshort(CultureInfo.InvariantCulture);
        options.MaxBlocksDownloadSession = ConfigurationManager.AppSettings["MaxBlocksDownloadSession"].TryParseAsInt(CultureInfo.InvariantCulture);
        options.MaxConnectionLengthInSeconds = ConfigurationManager.AppSettings["MaxConnectionLenghtInSeconds"].TryParseAsDouble(CultureInfo.InvariantCulture);
        options.IEC62056MaxRetry = ConfigurationManager.AppSettings["IEC62056_MAX_RETRY"].TryParseAsInt(CultureInfo.InvariantCulture);
        options.UseRedisForDtmCache = ConfigurationManager.AppSettings["UseRedisForDtmCache"].TryParseAsBoolean() ?? false;

        NameValueCollection sacSettings = (NameValueCollection)ConfigurationManager.GetSection("SACSettings");

        if (sacSettings is not null)
        {
            options.CtzRatTimer = sacSettings["CtzRatTimer"].TryParseAsInt(CultureInfo.InvariantCulture);
            options.Prepaid = sacSettings["prepaid"].TryParseAsBoolean() ?? false;
        }

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(SacAppOptions.SectionKey, options);
    }
}
