using System.Net.Http.Headers;
using System.Threading.Tasks;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;

namespace SACObjects.Abstractions.Configuration.WebApi.LoginHttpClients;

public class TrnJsonLoginHttpClientNetmore : TrnJsonLoginHttpClient
{
    public TrnJsonLoginHttpClientNetmore(WebApiLoginClientInfo clientConfig)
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
        LoginInfoNetmore Login = new LoginInfoNetmore
        {
            password = auth[1]
        };
        return PerformPostAsyncNoJson($"{loginRoute}{auth[0]}", Login);
    }
}
