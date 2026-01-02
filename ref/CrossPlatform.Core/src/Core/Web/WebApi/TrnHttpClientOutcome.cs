using System;
using System.Net.Http;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Web
{
    public class TrnHttpClientOutcome<T>
    {
        /// <summary>
        ///  ctor TrnHttpClientOutcome
        /// </summary>
        /// <param name="requestUrl">requestUrl</param>
        /// <param name="response">HttpResponseMessage</param>
        /// <param name="outcome">TrnDataOutcome of T type</param>
        /// <param name="isCanceled">isCanceled default false</param>
        public TrnHttpClientOutcome(string requestUrl, HttpResponseMessage response, TrnDataOutcome<T> outcome, bool isCanceled = false)
            : this(requestUrl, response, outcome, null, isCanceled)
        {
        }

        /// <summary>
        /// ctorTrnHttpClientOutcome
        /// </summary>
        /// <param name="requestUrl">requestUrl</param>
        /// <param name="response">HttpResponseMessage</param>
        /// <param name="errorOutcome">TrnDataOutcome of TrnErrorOutcome type</param>
        /// <param name="isCanceled">isCanceled default false</param>
        public TrnHttpClientOutcome(string requestUrl, HttpResponseMessage response, TrnDataOutcome<TrnErrorOutcome> errorOutcome, bool isCanceled = false)
            : this(requestUrl, response, null, errorOutcome, isCanceled)
        {
        }

        protected TrnHttpClientOutcome(string requestUrl, HttpResponseMessage response,
                                        TrnDataOutcome<T> outcome, TrnDataOutcome<TrnErrorOutcome> errorOutcome,
                                        bool isCanceled = false)
        {
            RequestUrl = requestUrl;
            Response = response;
            Outcome = outcome;
            ErrorOutcome = errorOutcome;
            IsCanceled = isCanceled;
        }

        /// <summary>
        /// IsCanceled
        /// </summary>
        public bool IsCanceled { get; protected set; }

        // <summary>
        /// IsSuccess
        /// <see langword="true"/> if not IsCanceled and ErrorOutcome null
        /// </summary>
        public bool IsSuccess => !IsCanceled && ErrorOutcome is null;

        /// <summary>
        /// HasResponse
        /// <see langword="true"/> if Response not null
        /// </summary>
        public bool HasResponse => Response is not null;

        /// <summary>
        /// RequestUrl
        /// </summary>
        public string RequestUrl { get; protected set; }

        /// <summary>
        /// Response
        /// </summary>
        public HttpResponseMessage Response { get; protected set; }

        /// <summary>
        /// Outcome
        /// </summary>
        public TrnDataOutcome<T> Outcome { get; protected set; }

        /// <summary>
        /// ErrorOutcome
        /// </summary>
        public TrnDataOutcome<TrnErrorOutcome> ErrorOutcome { get; protected set; }

        /// <summary>
        /// ToString method
        /// </summary>
        /// <returns>formatted string  RequestUrl : {RequestUrl} | Response: {Response} | Outcome : {Outcome} | ErrorOutcome : {ErrorOutcome}</returns>
        public override string ToString()
        {
            return new TrnStringBuilder(nameof(RequestUrl), RequestUrl)
                .Add(nameof(Response), Response)
                .Add(nameof(Outcome), Outcome)
                .Add(nameof(ErrorOutcome), ErrorOutcome);
        }
    }

    public static class TrnHttpClientOutcomeExtensions
    {
        /// <summary>
        /// ToHttpClientException Extension Method
        /// </summary>
        /// <param name="errorContent">TrnDataOutcome errorContent</param>
        /// <returns> if <paramref name="errorContent"/> not null returns TrnHttpClientException, otherwise null</returns>
        public static Exception ToHttpClientException(this TrnDataOutcome<TrnErrorOutcome> errorContent)
        {
            if (errorContent is not null)
            {
                var ex = new TrnHttpClientException(errorContent.Data?.ErrorCode, errorContent.Data?.ErrorMessage);
                return ex;
            }

            return null;
        }
    }
}