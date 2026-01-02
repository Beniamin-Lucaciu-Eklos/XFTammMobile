using Newtonsoft.Json;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.CrossPlatform.Core.Web;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

public class TrnJsonHttpClientSAC : TrnJsonHttpClient
{
    protected WebApiConfig webApiConfig;
    protected const string JSON_MEDIA_TYPE = "application/json";

    public TrnJsonHttpClientSAC(WebApiConfig waConfig, HttpMessageHandler clientHandler = null) : base(waConfig.RouteUrl, clientHandler)
    {
        webApiConfig = waConfig;
        BaseAddress = waConfig.RouteUrl;
    }

    public string GetUsr()
    {
        return webApiConfig.User;
    }

    public string GetServiceProviderCode()
    {
        return webApiConfig.ServiceProviderCode;
    }

    public void SetHeader(string token)
    {
        DefaultRequestHeaders.Clear();
        DefaultRequestHeaders.Accept.Clear();
        DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(JSON_MEDIA_TYPE));
        SetCustomHeader(token);
    }

    protected virtual void SetCustomHeader(string token)
    {
        DefaultRequestHeaders.Add("mde", webApiConfig.RouteMde);
        if (!string.IsNullOrEmpty(token))
            DefaultRequestHeaders.Add("token", token);
    }


    #region HttpClient base

    //Le seguenti chiamate usano l'HttpClient di System e non le versioni del TrnJsonHttpClient (Terranova.CrossPlatform)
    // e sono usate da tutte le WebApi tranne quelle per l'MDM3 che appunto usano le versioni all'interno del TrnJsonHttpClient

    /// <summary>
    /// Deserializza il Json e crea la struttura ApiReplyOutcome per poter gestire tutti i risultati in modo uniforme
    /// Usata solo dalle classi derivate
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="jsonOutcome"></param>
    /// <param name="url"></param>
    /// <param name="response"></param>
    /// <returns></returns>
    protected virtual ApiReplyOutcome<TResult> ParseResponse<TResult>(string jsonOutcome, string url, HttpResponseMessage response)
    {
        throw new InvalidOperationException("Do not use ParseResponse with base class");
    }


    public async Task<ApiReplyOutcome<TResult>> PerformGetAsync<TResult>(string url)
    {
        HttpResponseMessage response = null;
        try
        {
            response = await GetAsync(url);
            var json = await response.Content.ReadAsStringAsync();

            var outcome = ParseResponse<TResult>(json, url, response);
            return outcome;
        }
        catch (Exception ex)
        {
            ApiReplyOutcome<TResult> ErrorOutcome = new ApiReplyOutcome<TResult>();
            if (response != null)
            {
                ErrorOutcome.status = response.StatusCode;
                ErrorOutcome.error = $"{response.ReasonPhrase}: {ex.Message}";
            }
            else
            {
                ErrorOutcome.error = ex.Message;
                ErrorOutcome.status = HttpStatusCode.InternalServerError; //Da valutare in seguito
            }
            return ErrorOutcome;
        }
    }

    public async Task<ApiReplyOutcome<TResult>> PerformPostAsync<TEntity, TResult>(string url, TEntity entity)
    {
        HttpResponseMessage response = null;
        try
        {
            //HttpContent postContent = new StringContent(entity.SerializeAsJson(TrnJsonSettings.Default), Encoding.UTF8, JsonMediaType);
            JsonSerializerSettings settings = GetJsonSettings();
            HttpContent postContent = new StringContent(JsonConvert.SerializeObject(entity, settings), Encoding.UTF8, JSON_MEDIA_TYPE);
            //HttpContent postContent = new StringContent(JsonConvert.SerializeObject(entity), Encoding.UTF8, JsonMediaType);
            string jsontosend = JsonConvert.SerializeObject(entity, settings);

            LoggerManager.Debug($"Message to send on {url}:{jsontosend}");
            response = await PostAsync(url, postContent);
            string json = await response.Content.ReadAsStringAsync();
            LoggerManager.Debug($"Response: {json}");
            ApiReplyOutcome<TResult> outcome = ParseResponse<TResult>(json, url, response);
            return outcome;
        }
        catch (Exception ex)
        {
            ApiReplyOutcome<TResult> ErrorOutcome = new ApiReplyOutcome<TResult>();
            if (response != null)
            {
                ErrorOutcome.status = response.StatusCode;
                ErrorOutcome.error = $"{response.ReasonPhrase}: {ex.Message}";
            }
            else
            {
                ErrorOutcome.error = ex.Message;
                ErrorOutcome.status = HttpStatusCode.InternalServerError; //Da valutare in seguito
            }
            return ErrorOutcome;
        }
    }

    public async Task<ApiReplyOutcome<TResult>> PerformPostAsync<TResult>(string url)
    {
        HttpResponseMessage response = null;
        try
        {
            HttpContent postContent = new StringContent(string.Empty, Encoding.UTF8, JSON_MEDIA_TYPE);

            response = await PostAsync(url, postContent);
            string json = await response.Content.ReadAsStringAsync();
            LoggerManager.Debug($"Response: {json}");
            ApiReplyOutcome<TResult> outcome = ParseResponse<TResult>(json, url, response);
            return outcome;
        }
        catch (Exception ex)
        {
            ApiReplyOutcome<TResult> ErrorOutcome = new ApiReplyOutcome<TResult>();
            if (response != null)
            {
                ErrorOutcome.status = response.StatusCode;
                ErrorOutcome.error = $"{response.ReasonPhrase}: {ex.Message}";
            }
            else
            {
                ErrorOutcome.error = ex.Message;
                ErrorOutcome.status = HttpStatusCode.InternalServerError; //Da valutare in seguito
            }
            return ErrorOutcome;
        }
    }


    public async Task<ApiReplyOutcome<TResult>> PerformPutAsync<TEntity, TResult>(string url, TEntity entity)
    {
        HttpResponseMessage response = null;
        try
        {


            JsonSerializerSettings settings = GetJsonSettings();
            HttpContent postContent = new StringContent(JsonConvert.SerializeObject(entity, settings), Encoding.UTF8, JSON_MEDIA_TYPE);
            string jsontosend = JsonConvert.SerializeObject(entity, settings);
            LoggerManager.Debug($"Message to send on {url}:{jsontosend}");

            response = await PutAsync(url, postContent);
            string json = await response.Content.ReadAsStringAsync();
            LoggerManager.Debug($"Response: {json}");

            var outcome = ParseResponse<TResult>(json, url, response);
            return outcome;
        }
        catch (Exception ex)
        {
            ApiReplyOutcome<TResult> ErrorOutcome = new ApiReplyOutcome<TResult>();
            if (response != null)
            {
                ErrorOutcome.status = response.StatusCode;
                ErrorOutcome.error = $"{response.ReasonPhrase}: {ex.Message}";
            }
            else
            {
                ErrorOutcome.error = ex.Message;
                ErrorOutcome.status = HttpStatusCode.InternalServerError; //Da valutare in seguito
            }
            return ErrorOutcome;
        }
    }

    protected virtual JsonSerializerSettings GetJsonSettings()
    {
        return new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore, StringEscapeHandling = StringEscapeHandling.EscapeNonAscii };
    }

    public async Task<ApiReplyOutcome<TResult>> PerformDeleteAsync<TResult>(string url)
    {
        HttpResponseMessage response = null;
        try
        {
            response = await DeleteAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            var outcome = ParseResponse<TResult>(json, url, response);
            return outcome;
        }
        catch (Exception ex)
        {
            ApiReplyOutcome<TResult> ErrorOutcome = new ApiReplyOutcome<TResult>();
            if (response != null)
            {
                ErrorOutcome.status = response.StatusCode;
                ErrorOutcome.error = $"{response.ReasonPhrase}: {ex.Message}";
            }
            else
            {
                ErrorOutcome.error = ex.Message;
                ErrorOutcome.status = HttpStatusCode.InternalServerError; //Da valutare in seguito
            }
            return ErrorOutcome;
        }
    }

    #endregion

}