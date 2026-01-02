using Microsoft.Extensions.Options;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;

public interface IWebApiLoginClientOptionsService : ITrnOptionsService<WebApiLoginClientOptions>
{
    IReadOnlyList<WebApiLoginClientInfo> Clients { get; }
}

public class WebApiLoginClientOptionsService : TrnOptionsMonitorService<WebApiLoginClientOptions>, IWebApiLoginClientOptionsService
{
    public WebApiLoginClientOptionsService(IOptionsMonitor<WebApiLoginClientOptions> options)
        : base(options)
    {
    }

    public IReadOnlyList<WebApiLoginClientInfo> Clients => Options.Clients;
}
