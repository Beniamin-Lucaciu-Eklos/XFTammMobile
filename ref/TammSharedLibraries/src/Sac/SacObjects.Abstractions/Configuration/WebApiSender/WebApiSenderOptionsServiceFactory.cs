using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace SACObjects.Abstractions.Configuration.WebApiSender;

public interface IWebApiSenderOptionsServiceFactory : ITrnOptionsServiceFactory<IWebApiSenderOptionsService, string, WebApiSenderOptions>
{
}

public class WebApiSenderOptionsServiceFactory : TrnOptionsServiceFactory<IWebApiSenderOptionsService, string, WebApiSenderOptions>, IWebApiSenderOptionsServiceFactory
{
    public WebApiSenderOptionsServiceFactory(IServiceProvider serviceProvider)
    {
        var optionsMonitor = serviceProvider.GetRequiredService<IOptionsMonitor<WebApiSenderOptions>>();

        void add(string key) => Factories.Add(key, () => new WebApiSenderOptionsService(optionsMonitor, key));

        add(WebApiSenderOptions.MdmSectionKey);
        add(WebApiSenderOptions.PatavinaSectionKey);
        add(WebApiSenderOptions.TtsSectionKey);
        add(WebApiSenderOptions.ChsSectionKey);
        add(WebApiSenderOptions.TPSManagerSectionKey);
        add(WebApiSenderOptions.URMSenderSectionKey);
        add(WebApiSenderOptions.NTMSenderSectionKey);
    }
}