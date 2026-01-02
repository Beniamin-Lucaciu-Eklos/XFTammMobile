using Microsoft.Extensions.Options;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

public interface IWebApiClientOptionsService : ITrnOptionsService<WebApiClientOptions>
{
    IReadOnlyList<WebApiClientInfo> Clients { get; }
}

public class WebApiClientOptionsService : TrnOptionsMonitorService<WebApiClientOptions>, IWebApiClientOptionsService
{
    public WebApiClientOptionsService(IOptionsMonitor<WebApiClientOptions> options)
        : base(options)
    {
    }

    public IReadOnlyList<WebApiClientInfo> Clients => Options.Clients;
}
