using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

public class WebApiClientOptionsFromAppConfigInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new WebApiClientOptions();

        options.Clients = new List<WebApiClientInfo>();

        var section = (WebApiClientSection)System.Configuration.ConfigurationManager.GetSection(WebApiClientOptions.SectionKey);

        if (section is not null)
        {
            foreach (var item in section.Clients)
            {
                options.Clients.Add(new WebApiClientInfo().Acquire((WebApiClientConfigElement)item));
            }
        }
        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(WebApiClientOptions.SectionKey, options);
    }
}
