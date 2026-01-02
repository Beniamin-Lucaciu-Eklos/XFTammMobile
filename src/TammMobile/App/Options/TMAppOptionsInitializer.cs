using Microsoft.Extensions.DependencyInjection;
using System;
using TammMobile.Core.App;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace TammMobile.App;

public class TMAppOptionsInitializer : ITrnDIInitializeService
{
    private const string WFMCode = "fewew34rf34f3434c4crt3cf34cfc34cf34!2132133z21?==818w2110";

    public void Initialize(IServiceProvider serviceProvider)
    {
        var application = serviceProvider.GetRequiredService<ITMApplication>();
        var options = application.Services.GetRequiredService<ITrnOptionsSingleton<TMAppOptions>>();

        var platformService = application.PlatformService;

        options.Value.Name = TMAppOptions.ApplicationName;
        options.Value.Version = platformService.GetVersion();
        options.Value.InstanceId = platformService.InstanceId;
        options.Value.WFMCode = WFMCode;
        options.Value.HostId = Environment.MachineName;
        options.Value.DatabaseVersion = "0";
        options.Value.WalkByCsvFileNamePrefix = "WalkByTest";
        options.Value.WalkByCsvSeparator = ";";
        options.Value.WebApiTimeout = TimeSpan.FromSeconds(10);

        options.NotifyChange();
    }
}
