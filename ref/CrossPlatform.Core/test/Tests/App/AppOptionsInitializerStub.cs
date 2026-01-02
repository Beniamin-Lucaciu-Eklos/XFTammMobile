using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Tests.App;

public class AppOptionsInitializerStub : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        AppOptionsStub options = new AppOptionsStub();
        options.Name = AppOptionsStub.ApplicationName;
        options.Description = $"{AppOptionsStub.ApplicationName} test application";

        IPlatformServiceStub platformService = serviceProvider.GetRequiredService<IPlatformServiceStub>();
        options.Version = platformService.GetVersion();

        options.HostId = Environment.MachineName;
        options.CustomAppSetting = nameof(options.CustomAppSetting);

        IApplicationStub application = serviceProvider.GetRequiredService<IApplicationStub>();
        application.RootConfigurationProvider.Set(AppOptionsStub.SectionKey, options);
    }
}
