using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.WebApi;
using SACObjects.Abstractions.Configuration.WebApi.LoginHttpClients;
using SACObjects.Abstractions.Configuration.WebApi.WebApiClients;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;

//TMBL [SHARING Configuration WebApiConfigLoader]
public class WebApiConfigLoader
{
    private Dictionary<string, TrnJsonLoginHttpClient> loginClients;
    private Dictionary<string, WebApiManager> webApiManagers;
    private Dictionary<string, List<string>> sectionWebApiManagerLink;

    public void LoadWebApiConfiguration(params string[] webApiSenderSectionNames)  //MDMSenderSettings, PatavinaSenderSettings
    {
        var webApiSenderOptions = SacApplication.Current.WebApiSenderOptions;

        sectionWebApiManagerLink = new Dictionary<string, List<string>>();

        foreach (string item in webApiSenderSectionNames.Where(t => !string.IsNullOrEmpty(t)))
        {
            var section = webApiSenderOptions[item]().Content;
            if (section?.Any() == true)
            {
                sectionWebApiManagerLink[item] = section.Select(t => t.Value).ToList(); //PataviaSenderSettings | ClientForPatavina, ClientForPAtavina1
            }
        }

        LoadWebApiConfiguration();
    }

    private void LoadWebApiConfiguration()
    {
        //Se nessuno usa i webapiManager non li carico nemmeno
        if (sectionWebApiManagerLink.Count == 0)
            return;

        LoadLoginClients();
        LoadWebApiClients();
    }

    public List<WebApiManager> GetWebApiManagerForSection(string sectionName)
    {
        List<string> LwebapiManagerName;
        if (!sectionWebApiManagerLink.TryGetValue(sectionName, out LwebapiManagerName))
        {
            LoggerManager.Warn($"Can't find WebApi Manager for {sectionName}");
            return null;
        }


        List<WebApiManager> retVal = new List<WebApiManager>();
        foreach (string webapiManagerName in LwebapiManagerName)
        {
            WebApiManager WAM = null;
            if (!webApiManagers.TryGetValue(webapiManagerName, out WAM))
            {
                LoggerManager.Warn($"Can't find WebApi Manager for {sectionName}");
                continue;
            }
            retVal.Add(WAM);
        }
        return retVal;
    }

    public void LoadLoginClients()
    {
        try
        {
            var webApiLoginClientOptions = SacApplication.Current.WebApiLoginClientOptions;

            loginClients = new Dictionary<string, TrnJsonLoginHttpClient>();
            //TMBL [SHARING Configuration]
            //Sembra che il fatto di aver messo IsKey = true alla proprietà "name" faccia sì che non si possano caricare
            //due config element con lo stesso nome.
            foreach (WebApiLoginClientInfo clientConfig in webApiLoginClientOptions.Clients)
            {
                TrnJsonLoginHttpClient client;
                switch (clientConfig.Type)
                {
                    case "URM":
                        HttpClientHandler handlerURM = CreateHandle();
                        client = new TrnJsonLoginHttpClientUrmet(clientConfig, handlerURM); //Il client Urmet per fare la login fa una PUT invece che una POST
                        break;
                    case "Patavina":
                    case "TTS":
                        client = new TrnJsonLoginHttpClientPatavina(clientConfig); //Il client Patavina per ora va bene anche per TTS
                        break;
                    case "NTM":
                        client = new TrnJsonLoginHttpClientNetmore(clientConfig);
                        break;
                    case "IV":
                        HttpClientHandler handler = CreateHandle(clientConfig.Cert);
                        if (handler == null)
                            client = new IVJsonLoginHttpClient(clientConfig);
                        else
                            client = new IVJsonLoginHttpClient(clientConfig, handler);
                        break;

                    default:
                        //Terranova
                        client = new TrnJsonLoginHttpClient(clientConfig);
                        break;
                }
                loginClients[clientConfig.Name] = client;
            }
        }
        catch (Exception e)
        {
            LoggerManager.Warn(e.Message);
        }
    }


    /// <summary>
    /// Creazione di un HttpClientHandler (con verifica SSL nel caso sia indicato il path del certificato)
    /// </summary>
    /// <param name="PathCertificate"></param>
    /// <returns></returns>
    public static HttpClientHandler CreateHandle(string PathCertificate = null)
    {
        HttpClientHandler handler = new HttpClientHandler()
        {
            SslProtocols = System.Security.Authentication.SslProtocols.Tls12
        };
        if (!string.IsNullOrEmpty(PathCertificate))
        {
            X509Certificate2 cert = new X509Certificate2(PathCertificate);
            handler.ClientCertificates.Add(cert);
        }
        handler.ServerCertificateCustomValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
        return handler;
    }

    public void LoadWebApiClients()
    {
        try
        {
            var webApiClientOptions = SacApplication.Current.WebApiClientOptions;

            webApiManagers = new Dictionary<string, WebApiManager>();
            //TMBL [SHARING ConfigurationManager]

            WebApiConfig waConfig;
            TrnJsonLoginHttpClient loginClient;

            //Sembra che il fatto di aver messo IsKey = true alla proprietà "name" faccia sì che non si possano caricare
            //due config element con lo stesso nome.
            foreach (WebApiClientInfo clientConfig in webApiClientOptions.Clients)
            {
                if (IsValidClientConfig(clientConfig))
                {
                    waConfig = new WebApiConfig();
                    waConfig.Name = clientConfig.Name;
                    waConfig.RouteUrl = clientConfig.Url;
                    waConfig.RouteMde = clientConfig.Mode;
                    waConfig.Type = clientConfig.Type;
                    waConfig.Ppm = clientConfig.Ppm;
                    waConfig.User = clientConfig.User;
                    waConfig.Cert = clientConfig.Cert;
                    waConfig.Routes = clientConfig.Routes;
                    waConfig.ServiceProviderCode = clientConfig.ServiceProviderCode;
                    try
                    {
                        waConfig.Token = SACUtils.DecryptString(clientConfig.Token);
                    }
                    catch
                    {
                        //Suppongo non sia cifrato
                        waConfig.Token = clientConfig.Token;
                    }

                    if (loginClients.TryGetValue(clientConfig.LoginClientName, out loginClient))
                    {
                        waConfig.loginClient = loginClient;
                        WebApiManager waManager = new WebApiManager(waConfig);
                        webApiManagers[clientConfig.Name] = waManager;
                    }
                    else
                    {
                        //Provo ad andare avanti
                        WebApiManager waManager = new WebApiManager(waConfig);
                        webApiManagers[clientConfig.Name] = waManager;
                    }
                }
                else
                {
                    LoggerManager.Warn($"Invalid configuration for client {clientConfig.Name}");
                }
            }
        }
        catch (Exception e)
        {
            LoggerManager.Warn(e.Message);
        }
    }

    private bool IsValidClientConfig(WebApiClientInfo wace)
    {
        bool ok = !string.IsNullOrEmpty(wace.Name) && wace.Url != null && !string.IsNullOrEmpty(wace.Mode);
        return ok;
    }

    //private bool validateAppConfig(string sectionName, string[] configStrings)
    //{
    //    bool validConfig = false;
    //    if (configStrings == null)
    //    {
    //        LoggerManager.Warn("Can't validate section " + sectionName);
    //        return validConfig;
    //    }

    //TMBL [SHARING ConfigurationManager]
    //    NameValueCollection section = (NameValueCollection)ConfigurationManager.GetSection(sectionName);
    //    if (section == null)
    //    {
    //        LoggerManager.Warn("Missing section " + sectionName);
    //        return validConfig;
    //    }
    //    validConfig = section.AllKeys.Intersect(configStrings).Count() == configStrings.Length;
    //    if (!validConfig)
    //        LoggerManager.Warn("Missing keys in section " + sectionName);
    //    return validConfig;
    //}

    //public virtual bool validateAppConfig(string sectionName)
    //{
    //    bool validConfig = false;
    //    if (configStrings == null)
    //    {
    //        LoggerManager.Warn("Can't validate section " + sectionName);
    //        return validConfig;
    //    }

    //TMBL [SHARING ConfigurationManager]
    //    NameValueCollection section = (NameValueCollection)ConfigurationManager.GetSection(sectionName);
    //    if (section == null)
    //    {
    //        LoggerManager.Warn("Missing section " + sectionName);
    //        return validConfig;
    //    }
    //    validConfig = section.AllKeys.Intersect(configStrings).Count() == configStrings.Length;
    //    if (!validConfig)
    //        LoggerManager.Warn("Missing keys in section " + sectionName);
    //    return validConfig;
    //}


    //public virtual bool loadWebApiConfiguration(string sectionName)
    //{
    //    if (configStrings == null)
    //    {
    //        LoggerManager.Warn("Can't load section " + sectionName);
    //        return false;
    //    }

    //    try
    //    {
    //TMBL [SHARING ConfigurationManager]
    //        NameValueCollection section = (NameValueCollection)ConfigurationManager.GetSection(sectionName);
    //        if (section == null)
    //        {
    //            LoggerManager.Warn("Missing section " + sectionName);
    //            return false;
    //        }

    //        if (string.IsNullOrEmpty(section[configStrings[0]]))
    //        {
    //            LoggerManager.Warn("Missing client name");
    //            return false;
    //        }

    //        TrnJsonLoginHttpClient client;
    //        if (!loginClients.TryGetValue(section[configStrings[0]], out client))
    //        {
    //            LoggerManager.Warn($"Missing client {section[configStrings[0]]} for WebApi manager {sectionName}");
    //            return false;
    //        }

    //        if (section != null)
    //        {
    //            WebApiConfig config = new WebApiConfig();
    //            config.loginClient = client;
    //            config.routeUrl = new Uri(section[configStrings[1]]);
    //            config.routeMde = section[configStrings[2]];

    //            managerConfigs[sectionName] = config;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        LoggerManager.Error("Exception: " + ex.Message, ex);
    //        return false;
    //    }
    //    return true;
    //}

    //public WebApiConfig getManagerConfig(string name)
    //{
    //    WebApiConfig retVal = null;
    //    if (!managerConfigs.TryGetValue(name, out retVal))
    //    {
    //        LoggerManager.Warn($"Can't find configuration for {name}");
    //    }
    //    return retVal;
    //}
}
