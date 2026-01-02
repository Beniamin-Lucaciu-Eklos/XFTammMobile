using Newtonsoft.Json;
using SACObjects.Abstractions.Configuration.WebApi;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

public class TrnJsonWebApiHttpClientTTS : TrnJsonHttpClientSAC
{
    public TrnJsonWebApiHttpClientTTS(WebApiConfig waConfig) : base(waConfig)
    {
        if (string.IsNullOrEmpty(waConfig?.Token))
            throw new ArgumentException("Token not present in config file");
        SetHeader(waConfig.Token);
    }

    protected override void SetCustomHeader(string token)
    {
        //Nota:la differenza con il base è il tipo di autorizzazione. Probabilmente il campo mde non serve
        DefaultRequestHeaders.Add("mde", webApiConfig.RouteMde);
        if (!string.IsNullOrEmpty(token))
            DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    //protected override ApiReplyOutcome<TResult> ParseResponse<TResult>(string jsonOutcome, string url, HttpResponseMessage response)
    //{
    //    if (response.IsSuccessStatusCode)
    //    {
    //        var content = JsonConvert.DeserializeObject<TResult>(jsonOutcome);
    //        ApiReplyOutcome<TResult> outc = new ApiReplyOutcome<TResult>
    //        {
    //            reply = content,
    //            status = response.StatusCode,
    //        };
    //        return outc;
    //    }
    //    else
    //    {
    //        ApiReplyOutcome<TResult> Error = new ApiReplyOutcome<TResult>();
    //        Error.status = response.StatusCode;
    //        Error.error = jsonOutcome;
    //        return Error;
    //    }
    //}

    protected override ApiReplyOutcome<TResult> ParseResponse<TResult>(string jsonOutcome, string url, HttpResponseMessage response)
    {
        ApiReplyOutcome<TResult> outc = new ApiReplyOutcome<TResult>();
        outc.status = response.StatusCode;

        try
        {
            var content = JsonConvert.DeserializeObject<TResult>(jsonOutcome);
            outc.reply = content;
        }
        catch
        {
            outc.error = jsonOutcome;
        }
        return outc;
    }
}
