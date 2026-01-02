using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Web;
using Terranova.WebApi.Controllers;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public struct HttpClientOptions
    {
        public string EipMode { get; set; }

        public string BaseAddress { get; set; }
    }

    public static class HttpClientOptionsExtensions
    {
        public static TrnJsonHttpClient BuildJsonHttpClient(this HttpClientOptions options, string token = null)
        {
            var client = new TrnJsonHttpClient(new Uri(options.BaseAddress));

            client.DefaultRequestHeaders.Add(ControllersHelper.EIPModeHeaderName, options.EipMode);
            if (!token.IsNullOrWhiteSpace())
                client.DefaultRequestHeaders.Add(ControllersHelper.TokenHeaderName, token);
            return client;
        }
    }
}
