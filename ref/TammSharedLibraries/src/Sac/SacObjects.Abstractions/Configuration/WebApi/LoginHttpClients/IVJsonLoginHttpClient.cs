using System.Net.Http;
using System.Threading.Tasks;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;

namespace SACObjects.Abstractions.Configuration.WebApi.LoginHttpClients;

public class IVJsonLoginHttpClient : TrnJsonLoginHttpClient
{
    internal IVJsonLoginHttpClient(WebApiLoginClientInfo waConfig, HttpMessageHandler clientHandler = null)
        : base(waConfig, clientHandler)
    {
        loginRoute = waConfig.Routes;
    }

    protected override bool SetCustomHeader(string token)
    {
        return !string.IsNullOrEmpty(token);
    }

    protected override Task<string> PerformLogin()
    {
        IVLoginRequest Login = new IVLoginRequest
        {
            username = auth[0],
            userToken = auth[1] //"yWo0yQTpFZTrBivDqHtSCGtPsrCLkeoVENu0o_wsAKetUzZmDNfW2wd9CTj36-9lY1Lq-_Dk-_WWwZDmMbL1CA";
        };
        return PerformPostAsyncNoJson(loginRoute, Login);
    }
}
