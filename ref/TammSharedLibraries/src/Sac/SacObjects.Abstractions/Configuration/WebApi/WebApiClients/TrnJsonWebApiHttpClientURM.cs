using Newtonsoft.Json;
using SACObjects.Abstractions.Configuration.WebApi;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

public class TrnJsonWebApiHttpClientURM : TrnJsonHttpClientSAC
{
    public TrnJsonWebApiHttpClientURM(WebApiConfig waConfig, HttpMessageHandler clientHandler = null) : base(waConfig, clientHandler)
    {
        //Workaround per i test necessario visto che non si possono fare richieste di token troppo ravvicinate
        //In questo modo riutilizzo quello della sezione precedente scrivendolo nel app.config
        if (!string.IsNullOrEmpty(waConfig.Token))
            SetHeader(waConfig.Token);
    }

    protected override void SetCustomHeader(string token)
    {
        //DefaultRequestHeaders.Add("mde", webApiConfig.routeMde);
        if (!string.IsNullOrEmpty(token))
            DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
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
            //Se il token è scaduto invece di generare l'errore Unauthorized restituisce InternalServerError
            //Quindi se la richiesta aveva un token ipotizzo che sia scaduto e sovrascrivo InternalServerError con Unauthorized
            //Per generare una nuova richiesta di token. Se era un vero InternalServerError? Si spera che fallisca anche la successiva richiesta di token
            ApiReplyOutcome<TResult> Error = new ApiReplyOutcome<TResult>();
            if (response.RequestMessage.Headers.Authorization == null)
            {
                Error.status = response.StatusCode;
            }
            else
            {
                string TokenInRequestMessage = response.RequestMessage.Headers.Authorization.Parameter;
                if (response.StatusCode == HttpStatusCode.InternalServerError && !string.IsNullOrEmpty(TokenInRequestMessage))
                    Error.status = HttpStatusCode.Unauthorized;
                else
                    Error.status = response.StatusCode;
            }
            Error.error = jsonOutcome;
            return Error;
        }
    }


}
