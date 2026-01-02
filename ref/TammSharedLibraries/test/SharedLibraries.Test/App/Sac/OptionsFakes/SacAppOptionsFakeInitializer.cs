using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class SacAppOptionsFakeInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        SacAppOptions options = new SacAppOptions();

        ISacPlatformService platformService = serviceProvider.GetRequiredService<ISacPlatformService>();
        options.Version = platformService.GetVersion();

        options.Name = SacAppOptions.ApplicationName;
        options.Description = SacAppOptions.ApplicationName;
        options.HostId = Environment.MachineName;

        options.MaxSerializableItems = 1000000;

        options.HideDisturbedValidationLandis = false;
        options.HideFlowValidation = false;
        options.HideInternalErrorValidation = false;
        options.HideGenericErrorValidation = false;
        options.HideClockValidation = false;
        options.FiorentiniAquosValveTiming = "80,80,80,80";
        options.NbIoTCommandResponseTimeout = 30;
        options.DelayForSwitchLandis = 1500;
        options.MetersitHourlyProfile = false;
        options.MetersitMaxDaysNumberPerRequest = 3;
        options.ReceiveTimeout = 15;
        options.SendingAttempts = 5;
        options.MaxBlocksDownloadSession = 30;
        options.MaxConnectionLengthInSeconds = 115;
        options.IEC62056MaxRetry = 20;
        options.CtzRatTimer = 20;
        options.Prepaid = false;
        options.UseRedisForDtmCache = false;

        ISacApplication application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(SacAppOptions.SectionKey, options);
    }
}
