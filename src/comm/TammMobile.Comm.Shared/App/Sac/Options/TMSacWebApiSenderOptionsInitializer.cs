using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.WebApiSender;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacWebApiSenderOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var application = serviceProvider.GetRequiredService<ISacApplication>();
        var provider = application.RootConfigurationProvider;

        provider.Set(WebApiSenderOptions.MdmSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string> { { "WebApiClient", "ClientForMDM" } }
        }, reload: false);

        provider.Set(WebApiSenderOptions.PatavinaSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string>
            {
                { "WebApiClient", "ClientForPatavina" },
                { "WebApiClient1", "ClientForPatavina1" },
            }
        }, reload: false);

        provider.Set(WebApiSenderOptions.TtsSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string> { { "WebApiClient1", "ClientForTTS" } }
        }, reload: false);

        provider.Set(WebApiSenderOptions.ChsSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string> { { "WebApiClient1", "ClientForCHS" } }
        }, reload: false);

        provider.Set(WebApiSenderOptions.TPSManagerSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string>()
        }, reload: false);

        provider.Set(WebApiSenderOptions.URMSenderSectionKey, new WebApiSenderOptions
        {
            Content = new Dictionary<string, string>()
        }, reload: false);
    }
}
