using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;

public class WebApiLoginClientOptions : TrnOptions, ITrnAcquireService<WebApiLoginClientOptions>
{
    public const string SectionKey = "WebApiLoginSettings";

    public WebApiLoginClientOptions Acquire(WebApiLoginClientOptions other)
    {
        if (other is not null && other != this)
        {
            Clients = new List<WebApiLoginClientInfo>(other.Clients ?? new List<WebApiLoginClientInfo>());
        }

        return this;
    }

    public List<WebApiLoginClientInfo> Clients { get; set; }
}
