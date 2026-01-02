using Newtonsoft.Json;
using SACObjects.Abstractions.Configuration.WebApi;
using SACObjects.Abstractions.Configuration.WebApi.LoginHttpClients;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using System.Net.Http;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

public class TrnJsonWebApiHttpClientIV : TrnJsonHttpClientSAC
{
    public TrnJsonWebApiHttpClientIV(WebApiConfig waConfig, HttpMessageHandler clientHandler = null) : base(waConfig, clientHandler)
    {
        Username = waConfig.User;
        TokenFromConfig = waConfig.Token;
        SetHeader(waConfig.Token);
    }

    private readonly string Username;
    private readonly string TokenFromConfig;  //Token letto da app.config, è quello persistente

    protected override void SetCustomHeader(string token)
    {
        if (!string.IsNullOrEmpty(token))
        {
            DefaultRequestHeaders.Add("apiSessionToken", token);
            //Se il token è stato richiesto con il client di login, la username non va usata
            //Se invece è quello persistente letto dall'app.config va usata la username
            if (token == TokenFromConfig)
                DefaultRequestHeaders.Add("username", Username);
        }
    }

    protected override ApiReplyOutcome<TResult> ParseResponse<TResult>(string jsonOutcome, string url, HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            var content = JsonConvert.DeserializeObject<TResult>(jsonOutcome);
            ApiReplyOutcome<TResult> outc = new ApiReplyOutcome<TResult>
            {
                reply = content,
                status = response.StatusCode,
            };
            return outc;
        }
        else
        {
            ApiReplyOutcome<TResult> Error = new ApiReplyOutcome<TResult>();
            var content = JsonConvert.DeserializeObject<TResult>(jsonOutcome);
            LoggerManager.Error($"Error code: {(content as IVError).errorCode}, {(content as IVError).errorMessage}");
            Error.status = response.StatusCode;
            Error.error = (content as IVError).errorCode;
            return Error;
        }
    }
}
