using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.AccessServer;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacAccessServerOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new AccessServerOptions();

        options.AccessServerMembers = new List<AccessServerAccount>();

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(AccessServerOptions.SectionKey, options, reload: false);
    }
}
