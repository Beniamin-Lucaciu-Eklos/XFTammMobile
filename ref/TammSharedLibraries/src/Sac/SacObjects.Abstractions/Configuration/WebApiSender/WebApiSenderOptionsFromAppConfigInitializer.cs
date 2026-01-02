using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace SACObjects.Abstractions.Configuration.WebApiSender;

public class WebApiSenderOptionsFromAppConfigInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var application = serviceProvider.GetRequiredService<ISacApplication>();
        var provider = application.RootConfigurationProvider;

        AddWebApiSenderOptions(WebApiSenderOptions.MdmSectionKey, provider);
        AddWebApiSenderOptions(WebApiSenderOptions.PatavinaSectionKey, provider);
        AddWebApiSenderOptions(WebApiSenderOptions.TtsSectionKey, provider);
        AddWebApiSenderOptions(WebApiSenderOptions.ChsSectionKey, provider);
        AddWebApiSenderOptions(WebApiSenderOptions.TPSManagerSectionKey, provider);
        AddWebApiSenderOptions(WebApiSenderOptions.URMSenderSectionKey, provider);
        AddWebApiSenderOptions(WebApiSenderOptions.NTMSenderSectionKey, provider);
    }

    private void AddWebApiSenderOptions(string sectionKey, ITrnConfigurationProvider provider)
    {
        var options = new WebApiSenderOptions();

        options.Content = new Dictionary<string, string>();

        var section = (NameValueCollection)System.Configuration.ConfigurationManager.GetSection(sectionKey);

        if (section is not null)
        {
            foreach (string key in section.AllKeys)
            {
                options.Content.Add(key, section[key]);
            }
        }

        provider.Set(sectionKey, options);
    }
}
