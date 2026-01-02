using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

public class WebApiClientOptions : TrnOptions, ITrnAcquireService<WebApiClientOptions>
{
    public const string SectionKey = "WebApiClientSettings";

    public WebApiClientOptions Acquire(WebApiClientOptions other)
    {
        if (other is not null && other != this)
        {
            Clients = new List<WebApiClientInfo>(other.Clients ?? new List<WebApiClientInfo>());
        }

        return this;
    }

    public List<WebApiClientInfo> Clients { get; set; }
}
