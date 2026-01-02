using System;
using Terranova.CrossPlatform.Core.Web;
using Terranova.WebApi.Controllers;

namespace Terranova.EIP.Plugin.MDM.DAL.WebApiClients
{
    //TODO [CR]
    public abstract class TerranovaWebApiClient
    {
        protected TrnJsonHttpClient BuildWebApiClient(string pluginUrl, string eipMode, string token)
        {
            var client = new TrnJsonHttpClient(new Uri(pluginUrl));
            client.DefaultRequestHeaders.Add(ControllersHelper.EIPModeHeaderName, eipMode);
            client.DefaultRequestHeaders.Add(ControllersHelper.TokenHeaderName, token);

            return client;
        }
    }
}
