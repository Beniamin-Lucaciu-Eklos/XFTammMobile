using System;
using SACObjects.Abstractions.Configuration.WebApi.LoginHttpClients;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;

public class WebApiConfig
{
    public TrnJsonLoginHttpClient loginClient { get; set; }
    public string Name { get; set; }
    public Uri RouteUrl { get; set; }
    public string RouteMde { get; set; }
    public string Type { get; set; }
    public string Ppm { get; set; }
    public string User { get; set; }
    public string Token { get; set; }
    public string Cert { get; set; }
    public string Routes { get; set; }
    public string ServiceProviderCode { get; set; }
}
