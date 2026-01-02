using Newtonsoft.Json;
using SACObjects.Abstractions.Configuration.WebApi;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using System.Net.Http;
using System.Net.Http.Headers;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

public class TrnJsonHttpClientPatavina : TrnJsonHttpClientSAC
{
    public TrnJsonHttpClientPatavina(WebApiConfig waConfig) : base(waConfig) { }

    protected override void SetCustomHeader(string token)
    {
        //Nota:la differenza con il base è solo il tipo di autorizzazione. Probabilmente il campo mde non serve
        DefaultRequestHeaders.Add("mde", webApiConfig.RouteMde);
        if (!string.IsNullOrEmpty(token))
            DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    protected override ApiReplyOutcome<TResult> ParseResponse<TResult>(string jsonOutcome, string url, HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return JsonConvert.DeserializeObject<ApiReplyOutcome<TResult>>(jsonOutcome);
        }
        else
        {
            ApiReplyOutcome<TResult> Error = new ApiReplyOutcome<TResult>();
            Error.status = response.StatusCode;
            Error.error = jsonOutcome;
            return Error;
        }
    }
}
