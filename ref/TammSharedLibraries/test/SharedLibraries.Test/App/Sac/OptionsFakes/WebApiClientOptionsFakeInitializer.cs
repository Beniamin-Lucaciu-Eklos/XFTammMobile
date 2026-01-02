using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.WebApi.WebApiClients;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class WebApiClientOptionsFakeInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new WebApiClientOptions();

        options.Clients = new List<WebApiClientInfo>
        {
            new WebApiClientInfo
            {
                Name = "ClientForUrmet",
                LoginClientName = "LoginForURM",
                Url = new Uri("https://217.57.132.245:10443"),
                Mode = "MDM",
                Type = "URM"
            },
            new WebApiClientInfo
            {
                Name = "ClientForMDM",
                LoginClientName = "LoginForMDM",
                Url = new Uri("http://10.0.0.245:8081"),
                Mode = "MDM",
                Type = "Terranova",
            },
            new WebApiClientInfo
            {
                Name = "ClientForPatavina",
                LoginClientName = "LoginForPatavina",
                Url = new Uri("https://ptnetsuite.a2asmartcity.io"),
                Mode = "MDM",
                Type = "Patavina",
                User = "lereti"
            },
            new WebApiClientInfo
            {
                Name = "ClientForPatavina1",
                LoginClientName = "LoginForPatavina1",
                Url = new Uri("https://ptnetsuite.a2asmartcity.io"),
                Mode = "MDM",
                Type = "Patavina",
                User = "lereti"
            },
            new WebApiClientInfo
            {
                Name = "ClientForCHS",
                LoginClientName = "LoginForCHS",
                Url = new Uri("http://lns.iqmenic.com:8090"),
                Mode = "MDM",
                Type = "CHS",
                User = "Unused",
                Token = "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJhdWQiOiJjaGlycHN0YWNrIiwiaXNzIjoiY2hpcnBzdGFjayIsInN1YiI6IjQ2YTcxN2ZlLTg5YzctNGNkOC05ZTFkLTM0NmVmMWUxYzUwMSIsInR5cCI6ImtleSJ9.bo86ZJbFnyDJc0t5HQdgwY_dRozFD32A28GdYRwcKYo"
            }
        };
        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(WebApiClientOptions.SectionKey, options);
    }
}
