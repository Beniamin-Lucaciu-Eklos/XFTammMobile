using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;

public class WebApiLoginClientInfo
{
    internal WebApiLoginClientInfo Acquire(WebApiLoginClientConfigElement other)
    {
        if (other is not null)
        {
            Application = other.Application;
            Auth = other.Auth;
            AuthKind = other.AuthKind;
            Cert = other.Cert;
            Mode = other.Mode;
            Name = other.Name;
            Routes = other.Routes;
            Type = other.Type;
            Url = other.Url;
        }

        return this;
    }

    public string Application { get; set; }

    public string Auth { get; set; }

    public TrnAuthenticationKind AuthKind { get; set; }

    public string Cert { get; set; }

    public string Mode { get; set; }

    public string Name { get; set; }

    public string Routes { get; set; }

    public string Type { get; set; }

    public Uri Url { get; set; }
}