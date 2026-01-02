using Newtonsoft.Json;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Abstractions.Configuration.WebApi.LoginHttpClients;

public class TrnJsonLoginHttpClient : HttpClient
{
    protected const string JsonMediaType = "application/json";

    protected WebApiLoginClientInfo clientConfig;
    public string loginRoute;
    public string[] auth;

    private readonly Regex tokenRegExp = new Regex(@"[Tt]oken\""\:\""(?<token>[^""]+)""");

    public TrnJsonLoginHttpClient(WebApiLoginClientInfo clientConfig) : base()
    {
        this.clientConfig = clientConfig;
        BaseAddress = clientConfig.Url;
        try
        {
            auth = SACUtils.DecryptString(clientConfig.Auth).Split(';');
        }
        catch
        {
            //Non era cifrato?
            auth = clientConfig.Auth.Split(';');
        }
    }

    internal TrnJsonLoginHttpClient(WebApiLoginClientInfo clientConfig, HttpMessageHandler clientHandler) : base(clientHandler)
    {
        this.clientConfig = clientConfig;
        BaseAddress = clientConfig.Url;
        try
        {
            auth = SACUtils.DecryptString(clientConfig.Auth).Split(';');
        }
        catch
        {
            //Non era cifrato?
            auth = clientConfig.Auth.Split(';');
        }
    }

    protected bool SetHeader(string token)
    {
        DefaultRequestHeaders.Clear();
        DefaultRequestHeaders.Accept.Clear();
        DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(JsonMediaType));
        return SetCustomHeader(token);
    }

    protected virtual bool SetCustomHeader(string token)
    {
        DefaultRequestHeaders.Add("mde", clientConfig.Mode);
        if (string.IsNullOrEmpty(token))
            return false;
        DefaultRequestHeaders.Add("token", token);
        return true;
    }

    public bool Login(ref string token)
    {
        SetHeader(token);
        token = PerformLogin().Result;
        return SetHeader(token);  //Nota: il token è un ref, se è stato letto viene poi assegnato al "vero" client. il set del token nell'header di login non serve a niente 
                                  // Se il token è stato letto occorre uscire con true
    }

    protected virtual Task<string> PerformLogin()
    {
        var Login = new TrnLoginInfoV1
        {
            UserName = auth[0],
            Password = auth[1],
            Application = clientConfig.Application,
            AuthenticationKind = clientConfig.AuthKind
        };
        return PerformPostAsyncNoJson(loginRoute, Login);
    }

    public async Task<string> PerformPostAsyncNoJson<TEntity>(string url, TEntity entity)
    {
        try
        {
            HttpContent postContent = new StringContent(JsonConvert.SerializeObject(entity), Encoding.UTF8, JsonMediaType);
            HttpResponseMessage response = await PostAsync(url, postContent);
            string json = await response.Content.ReadAsStringAsync();
            bool match = tokenRegExp.IsMatch(json);
            if (match)
            {
                Match expMatch = tokenRegExp.Match(json);
                Group grp = expMatch.Groups["token"];
                LoggerManager.Debug($"Token: {grp.Value}");
                return grp.Value;
            }
            else
            {
                return null;
            }
        }
        catch (Exception ex)
        {
            LoggerManager.Debug(ex.Message);
            return null;
        }
    }
}