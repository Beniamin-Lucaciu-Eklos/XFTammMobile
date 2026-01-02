using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;
using AppConfig = System.Configuration.ConfigurationManager;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;

public class WebApiLoginClientOptionsFromAppConfigInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new WebApiLoginClientOptions();

        options.Clients = new List<WebApiLoginClientInfo>();

        var section = (WebApiLoginSection)AppConfig.GetSection(WebApiLoginClientOptions.SectionKey);

        if (section is not null)
        {
            foreach (var item in section.Clients)
            {
                options.Clients.Add(new WebApiLoginClientInfo().Acquire((WebApiLoginClientConfigElement)item));
            }
        }

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(WebApiLoginClientOptions.SectionKey, options);
    }
}
