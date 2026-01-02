using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.AccessServer;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class AccessServerOptionsFakeInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new AccessServerOptions
        {
            AccessServerMembers = new List<AccessServerAccount>
            {
                new() { Name = "XB1000", Addr = "10.62.60.24:7004", Disco = "*" },
                new() { Name = "Fake", Addr = "192.178.0.1:5100", Disco = "00AF" }
            }
        };

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(AccessServerOptions.SectionKey, options);
    }
}
