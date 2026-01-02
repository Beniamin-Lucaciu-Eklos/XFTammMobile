using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.WebApiSender;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class WebApiSenderOptionsFakeInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var application = serviceProvider.GetRequiredService<ISacApplication>();
        var provider = application.RootConfigurationProvider;

        provider.Set(WebApiSenderOptions.MdmSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string> { { "WebApiClient", "ClientForMDM" } }
        });

        provider.Set(WebApiSenderOptions.PatavinaSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string>
            {
                { "WebApiClient", "ClientForPatavina" },
                { "WebApiClient1", "ClientForPatavina1" },
            }
        });

        provider.Set(WebApiSenderOptions.TtsSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string> { { "WebApiClient1", "ClientForTTS" } }
        });

        provider.Set(WebApiSenderOptions.ChsSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string> { { "WebApiClient1", "ClientForCHS" } }
        });

        provider.Set(WebApiSenderOptions.TPSManagerSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string>()
        });

        provider.Set(WebApiSenderOptions.URMSenderSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string>()
        });

        provider.Set(WebApiSenderOptions.NTMSenderSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string>()
        });
    }
}
