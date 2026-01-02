using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using System;
using TammMobile.Core.App;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacAppOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new SacAppOptions();

        var tmOptions = serviceProvider.GetRequiredService<ITMAppOptionsService>();

        options.Name = tmOptions.Name;
        options.Description = tmOptions.Description;
        options.Version = tmOptions.Version;
        options.HostId = tmOptions.HostId;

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

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(SacAppOptions.SectionKey, options, reload: false);
    }
}
