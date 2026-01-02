using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.WebApi.WebApiClients;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacWebApiClientOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new WebApiClientOptions();

        options.Clients = new List<WebApiClientInfo>();
        
        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(WebApiClientOptions.SectionKey, options, reload: false);
    }
}
