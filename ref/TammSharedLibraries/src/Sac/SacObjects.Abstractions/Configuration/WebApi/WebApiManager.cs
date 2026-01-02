using System;
using System.Net.Http;
using System.Threading;
using SACObjects.Abstractions.Configuration.WebApi.WebApiClients;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Abstractions.Configuration.WebApi;

    public class WebApiManager
    {
        protected WebApiConfig config;
        protected SemaphoreSlim semaphore;
        private readonly TrnJsonHttpClientSAC trnWebApiClient;

        public TrnJsonHttpClientSAC TrnWebApiClient
        {
            get { return trnWebApiClient; }
        }

        private string token;   // Valutare se conviene portarlo dentro TrnClient

        public bool IsMissingToken
        {
            get { return string.IsNullOrEmpty(token); }
        }

        public bool IsConfigured
        {
            get { return !string.IsNullOrEmpty(config?.loginClient?.loginRoute); }
        }

        public string Name
        {
            get { return config.Name; }
        }

        public string User
        {
            get { return config.User; }
        }

        public string Type
        {
            get { return config.Type; }
        }

        public string Ppm
        {
            get { return config.Ppm; }
        }

        public void setLoginRoute(string loginRoute)
        {   //Potrei non avere un client di login
            if (config.loginClient != null)
                config.loginClient.loginRoute = loginRoute;
        }

        public string Routes
        {
            get { return config.Routes; }
        }

        public WebApiManager(WebApiConfig config)
        {
            this.config = config;
            switch (config.Type)
            {
                case "URM":
                    HttpClientHandler handlerURM = WebApiConfigLoader.CreateHandle();
                    trnWebApiClient = new TrnJsonWebApiHttpClientURM(config, handlerURM);
                    break;
                case "Patavina":
                    trnWebApiClient = new TrnJsonHttpClientPatavina(config);
                    break;
                case "NTM":
                    trnWebApiClient = new TrnJsonHttpClientNetmore(config);
                    break;
                case "TTS":
                case "CHS":
                    trnWebApiClient = new TrnJsonWebApiHttpClientTTS(config);
                    break;
                case "IV":
                    HttpClientHandler Handler = WebApiConfigLoader.CreateHandle(config.Cert);
                    if (Handler == null)
                        trnWebApiClient = new TrnJsonWebApiHttpClientIV(config);
                    else
                        trnWebApiClient = new TrnJsonWebApiHttpClientIV(config, Handler);
                    if (!string.IsNullOrEmpty(config.Token))
                        token = config.Token;
                    break;
                case "C4T":
                    trnWebApiClient = new TrnJsonWebApiHttpClientC4T(config);
                    break;
                default:
                    //Terranova
                    trnWebApiClient = new TrnJsonHttpClientSAC(config);
                    break;
            }
            semaphore = new SemaphoreSlim(1);
        }


        /// <summary>
        /// Richiede il Token se manca o se non è più valido
        /// </summary>
        /// <param name="refresh">Forzatura per la richiesta del Token anche se già disponibile</param>
        /// <returns>Indicazione di validità del Token</returns>
        public bool tokenManagement(bool refresh)
        {
            bool result = false;
            LoggerManager.Debug("Waiting Semaphore");
            if (semaphore.Wait(TimeSpan.FromSeconds(30)))
            {
                try
                {
                    string message = null;
                    if (refresh)
                    {
                        message = "Refresh token";
                    }
                    else if (string.IsNullOrEmpty(token))
                    {
                        message = "Token not present, login is requested";
                    }

                    if (string.IsNullOrEmpty(message))
                        result = true;
                    else
                    {
                        LoggerManager.Debug(message);
                        if (config.loginClient.Login(ref token))
                        {
                            LoggerManager.Debug($"Token valid: {token}");
                            trnWebApiClient.SetHeader(token);
                            result = true;
                        }
                        else
                        {
                            LoggerManager.Error("Error reading Token");
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("Exception reading Token: " + ex.Message, ex);
                }
                finally
                {
                    semaphore.Release();
                    LoggerManager.Debug("Semaphore released");
                }
            }
            else
            {
                LoggerManager.Warn("Timed out waiting for Token");
            }
            return result;
        }
    }