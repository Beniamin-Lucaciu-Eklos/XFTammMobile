using Newtonsoft.Json;
using SACObjects.Abstractions.Configuration.WebApi;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using System;
using System.Net.Http;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

public class TrnJsonWebApiHttpClientC4T : TrnJsonHttpClientSAC
{
    public TrnJsonWebApiHttpClientC4T(WebApiConfig waConfig) : base(waConfig)
    {
        if (string.IsNullOrEmpty(waConfig?.Token))
            throw new ArgumentException("Token not present in config file");
        SetHeader(waConfig.Token);
    }

    protected override void SetCustomHeader(string token)
    {
        if (!string.IsNullOrEmpty(token))
            DefaultRequestHeaders.Add("apikey", token);
    }


    protected override ApiReplyOutcome<TResult> ParseResponse<TResult>(string jsonOutcome, string url, HttpResponseMessage response)
    {
        string error = string.Empty;
        if (!response.IsSuccessStatusCode)
            error = $"Error {(uint)response.StatusCode}: {response.StatusCode}";

        var content = JsonConvert.DeserializeObject<TResult>(jsonOutcome);
        ApiReplyOutcome<TResult> outc = new ApiReplyOutcome<TResult>
        {
            error = error,
            reply = content,
            status = response.StatusCode,
        };
        return outc;
    }
}
