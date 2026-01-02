using System.Net.Http.Headers;
using System.Threading.Tasks;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;

namespace SACObjects.Abstractions.Configuration.WebApi.LoginHttpClients;

public class TrnJsonLoginHttpClientPatavina : TrnJsonLoginHttpClient
{
    public TrnJsonLoginHttpClientPatavina(WebApiLoginClientInfo clientConfig)
        : base(clientConfig)
    {
    }

    protected override bool SetCustomHeader(string token)
    {
        if (string.IsNullOrEmpty(token))
            return false;
        DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return true;
    }

    protected override Task<string> PerformLogin()
    {
        //Nota: la differenza con quello base è che username e password devono essere minuscoli
        LoginInfoPatavina Login = new LoginInfoPatavina
        {
            username = auth[0],
            password = auth[1]
        };
        return PerformPostAsyncNoJson(loginRoute, Login);
    }
}
