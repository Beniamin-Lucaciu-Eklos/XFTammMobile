using System;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

public class WebApiClientInfo
{
    internal WebApiClientInfo Acquire(WebApiClientConfigElement other)
    {
        if (other is not null)
        {
            Cert = other.Cert;
            LoginClientName = other.LoginClientName;
            Mode = other.Mode;
            Name = other.Name;
            Ppm = other.Ppm;
            Routes = other.Routes;
            ServiceProviderCode = other.ServiceProviderCode;
            Token = other.Token;
            Type = other.Type;
            Url = other.Url;
            User = other.User;
        }

        return this;
    }

    public string Cert { get; set; }

    public string LoginClientName { get; set; }

    public string Mode { get; set; }

    public string Name { get; set; }

    public string Ppm { get; set; }

    public string Routes { get; set; }

    public string ServiceProviderCode { get; set; }

    public string Token { get; set; }

    public string Type { get; set; }

    public Uri Url { get; set; }

    public string User { get; set; }
}