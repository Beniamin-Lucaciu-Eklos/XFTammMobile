using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using SACObjects.Abstractions.IO;
using System;
using System.IO;
using TammMobile.Core.IO;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacFileStorageOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new SacFileStorageOptions();

        var tmOptions = serviceProvider.GetRequiredService<ITMFileStorageOptionsService>();

        options.AppPath = tmOptions.AppPath;

        options.PersistentPath = tmOptions.AppPath;

        options.TemporaryPath = tmOptions.TemporaryPath;

        options.PdrStorePath = Path.Combine(tmOptions.AppPath, "Registries");

        options.ResultsPath = Path.Combine(tmOptions.AppPath, "Results");

        options.CommunicationsPath = Path.Combine(tmOptions.AppPath, "Communications");

        options.DirectivesPath = Path.Combine(tmOptions.AppPath, "Directives");

        options.NetworkPath = Path.Combine(tmOptions.AppPath, "Network");

        options.PushPath = Path.Combine(tmOptions.AppPath, "Pushes");

        options.CommandsPath = Path.Combine(tmOptions.AppPath, "Commands");

        options.AfterNotifyAction = SacFileStorageOptions.VALUE_MOVE_AFTERNOTIFYACTION;

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(SacFileStorageOptions.SectionKey, options, reload: false);
    }
}