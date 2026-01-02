using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class WebApiLoginClientOptionsFakeInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new WebApiLoginClientOptions();

        options.Clients = new List<WebApiLoginClientInfo>
        {
            new WebApiLoginClientInfo
            {
                Name = "LoginForURM",
                Url = new Uri("https://217.57.132.245:10443"),
                Mode = "TWS",
                Auth = "terranovatest;S4rI#odru=ra",
                Application = "@AMM",
                AuthKind = TrnAuthenticationKind.Form,
                Type="URM"
            },
            new WebApiLoginClientInfo
            {
                Name = "LoginForMDM",
                Url = new Uri("http://10.0.0.245:8081"),
                Mode = "MDM",
                Auth = "9GAs5UI53bQIxF7fBq3vtUg7TyTjY6GkSKw3/MjkHiIGrOISgyfLc21OTXnKANBH",
                Application = "@AMM",
                AuthKind = TrnAuthenticationKind.Form,
                Type="Terranova"
            },
            new WebApiLoginClientInfo
            {
                Name = "LoginForMDMCina",
                Url = new Uri("http://180.169.51.182:8081"),
                Mode = "TWS",
                Auth = "LFUzvxBkuZEfkkV0Xd4hxPZ9uScOFN+Do8jQETlokw=",
                Application = "@AMM",
                AuthKind = TrnAuthenticationKind.Form,
                Type="Terranova"
            },
            new WebApiLoginClientInfo
            {
                Name = "LoginForPatavina",
                Url = new Uri("https://ptnetsuite.a2asmartcity.io"),
                Mode = "TWS",
                Auth = "35FxU8Ikef8LfeJX3ilVow==",
                Application = "@AMM",
                AuthKind = TrnAuthenticationKind.Form,
                Type = "Patavina"
            },
            new WebApiLoginClientInfo
            {
                Name = "LoginForPatavina1",
                Url = new Uri("https://ptnetsuite.a2asmartcity.io"),
                Mode = "TWS",
                Auth = "35FxU8Ikef8LfeJX3ilVow==",
                Application = "@AMM",
                AuthKind = TrnAuthenticationKind.Form,
                Type = "Patavina"
            },
            new WebApiLoginClientInfo
            {
                Name = "LoginForCHS",
                Url = new Uri("http://lns.iqmenic.com:8090"),
                Mode = "TWS",
                Auth = "UNUSED",
                Application = "@AMM",
                AuthKind = TrnAuthenticationKind.Form,
                Type = "Patavina"
            }
        };

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(WebApiLoginClientOptions.SectionKey, options);
    }
}
