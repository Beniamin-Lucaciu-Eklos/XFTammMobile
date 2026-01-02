using Newtonsoft.Json;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using System.Net.Http;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

public class TrnJsonHttpClientNetmore : TrnJsonHttpClientPatavina
{
    public TrnJsonHttpClientNetmore(WebApiConfig waConfig) : base(waConfig) { }

    protected override JsonSerializerSettings GetJsonSettings()
    {
        return new JsonSerializerSettings { StringEscapeHandling = StringEscapeHandling.EscapeNonAscii };
    }
    protected override ApiReplyOutcome<TResult> ParseResponse<TResult>(string jsonOutcome, string url, HttpResponseMessage response)
    {
        //Nel caso di Netmore non serve mai deserializzare l'oggetto di risposta in caso di successo
        //perchè non facciamo GET
        //Nel caso di fallimento si potrebbe deserializzare l'oggetto NTMError ma preferisco non farlo 
        //per semplicità. Lo lascio commentato nel caso servisse.

        if (response.IsSuccessStatusCode)
        {
            //Potrebbe essere sia HttpStatusCode.OK che HttpStatusCode.NoContent
            //TResult content = JsonConvert.DeserializeObject<TResult>(jsonOutcome);
            ApiReplyOutcome<TResult> outc = new ApiReplyOutcome<TResult>
            {
                status = response.StatusCode,
                //reply = content
            };
            return outc;
        }
        else
        {
            //TResult content = JsonConvert.DeserializeObject<TResult>(jsonOutcome);
            ApiReplyOutcome<TResult> Error = new ApiReplyOutcome<TResult>
            {
                status = response.StatusCode,
                error = jsonOutcome
                //Error.reply = content;
            };

            return Error;
        }
    }
}
