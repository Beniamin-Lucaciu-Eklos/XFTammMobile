using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacWebApiLoginClientOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new WebApiLoginClientOptions();

        options.Clients = new List<WebApiLoginClientInfo>();

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(WebApiLoginClientOptions.SectionKey, options, reload: false);
    }
}
