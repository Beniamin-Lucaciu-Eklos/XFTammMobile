using Newtonsoft.Json;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Abstractions.Configuration.WebApi.LoginHttpClients;

public class TrnJsonLoginHttpClientUrmet : TrnJsonLoginHttpClient
{
    public TrnJsonLoginHttpClientUrmet(WebApiLoginClientInfo clientConfig, HttpMessageHandler clientHandler = null)
        : base(clientConfig, clientHandler)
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
        LoginInfoUrmet Login = new LoginInfoUrmet
        {
            user = auth[0],
            password = auth[1]
        };
        return PerformPutAsync(loginRoute, Login);
    }

    //Usata solo da Urmet per la lettura del token
    public async Task<string> PerformPutAsync<TEntity>(string url, TEntity entity)
    {
        try
        {
            HttpContent putContent = new StringContent(JsonConvert.SerializeObject(entity), Encoding.UTF8, JsonMediaType);
            HttpResponseMessage response = await PutAsync(url, putContent);
            if (response == null)
            {
                LoggerManager.Error($"Error reading token: received null response");
                return null;
            }

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = await response.Content.ReadAsStringAsync();
                string Headers = response.Headers.ToString();
                if (Headers.Contains("Bearer"))
                {
                    LoggerManager.Debug("Header: " + Headers);
                    string[] res = Headers.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                    string Token = res[0].Substring(22);
                    return Token;
                }
                else
                    return null;
            }
            else
            {
                LoggerManager.Error($"Error reading token: StatusCode={response.StatusCode}, ReasonPhrase={response.ReasonPhrase}");
                return null;
            }

        }
        catch (Exception ex)
        {
            LoggerManager.Error(ex.Message);
            return null;
        }
    }
}
