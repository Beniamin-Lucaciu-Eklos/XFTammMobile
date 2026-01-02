using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class TslAppOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var platformService = serviceProvider.GetRequiredService<ITslPlatformServiceFake>();
        var options = new TslAppOptions
        {
            Name = TslAppOptions.ApplicationName,
            Description = $"{TslAppOptions.ApplicationName} test application",
            Version = platformService.GetVersion(),
            HostId = Environment.MachineName
        };

        options.CustomAppSetting = nameof(options.CustomAppSetting);

        var application = serviceProvider.GetRequiredService<ITslApplicationFake>();
        application.RootConfigurationProvider.Set(TslAppOptions.SectionKey, options);
    }
}
