using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions.Users;
using Terranova.CrossPlatform.Core.Abstractions.Web;

namespace Terranova.CrossPlatform.Core.Web
{
    public class TrnWebApiRepositorySettings<TUser> : ITrnWebApiClientRepositorySettings<TUser>
        where TUser : ITrnUser
    {
        /// <summary>
        /// ApplicationName
        /// </summary>
        public string ApplicationName { get; set; }

        /// <summary>
        /// BaseAddress
        /// </summary>
        public Func<string> BaseAddress { get; set; }

        /// <summary>
        /// RoutePrefix
        /// </summary>
        public string RoutePrefix { get; set; }

        /// <summary>
        /// EipMode
        /// </summary>
        public Func<string> EipMode { get; set; }

        /// <summary>
        /// Timeout
        /// </summary>
        public Func<TimeSpan> Timeout { get; set; }

        /// <summary>
        /// User
        /// </summary>
        public Func<TUser> User { get; set; }

        /// <summary>
        /// HttpMessageHandler
        /// </summary>
        public Func<HttpMessageHandler> HttpMessageHandler { get; set; }
    }

    public abstract class TrnWebApiRepository<TUser, TUnitOfWork> : TrnRepository<ITrnDto, TUnitOfWork>, ITrnWebApiClientRepository<TUser, TUnitOfWork>
        where TUser : ITrnUser
        where TUnitOfWork : class, ITrnUnitOfWork
    {
        protected static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

        protected TrnWebApiRepository()
        {
            Settings = new TrnWebApiRepositorySettings<TUser> { Timeout = () => DefaultTimeout };
        }

        protected virtual async Task<TrnHttpClientOutcome<TOutcome>> PerformOperationAsync<TOutcome>(
                                                    Func<CancellationToken, Task<TrnHttpClientOutcome<TOutcome>>> webCall,
                                                    CancellationToken cancellationToken)
        {
            try
            {
                TrnHttpClientOutcome<TOutcome> outcome = await webCall(cancellationToken).ConfigureAwait(false);

                IsOnline = outcome.HasResponse;

                return outcome;
            }
            catch (Exception ex)
            {
                _ = ex;
                IsOnline = false;
                throw;
            }
        }

        protected virtual async Task<TrnHttpClientOutcome<TOutcome>> PerformSecuredOperationAsync<TOutcome>(
                                Func<CancellationToken, Task<TrnHttpClientOutcome<TOutcome>>> webCall,
                                CancellationToken cancellationToken)
            where TOutcome : class
        {
            try
            {
                TrnHttpClientOutcome<TOutcome> outcome = await webCall(cancellationToken).ConfigureAwait(false);

                if (outcome.Response?.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var loginSuccessful = await SafePerformSilentLoginAsync(cancellationToken).ConfigureAwait(false);
                    if (loginSuccessful)
                        outcome = await webCall(cancellationToken).ConfigureAwait(false);
                }

                IsOnline = outcome.HasResponse;

                return outcome;
            }
            catch (Exception ex)
            {
                _ = ex;
                IsOnline = false;
                throw;
            }
        }

        protected virtual Task<bool> SafePerformSilentLoginAsync(CancellationToken cancellationToken)
        {
            try
            {
                return PerformSilentLoginAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _ = ex;
                return Task.FromResult(false);
            }
        }

        private Task<bool> PerformSilentLoginAsync(CancellationToken cancellationToken)
        {
            try
            {
                return PerformLoginAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        protected abstract Task<bool> PerformLoginAsync(CancellationToken cancellationToken);

        protected virtual TrnJsonHttpClient BuildWebApiClient(string baseAddress)
        {
            var client = new TrnJsonHttpClient(new Uri(baseAddress), Settings.HttpMessageHandler(), UnitOfWork.Logger);

            client.DefaultRequestHeaders.Add("mde", Settings.EipMode());

            var token = Settings.User().Token;

            if (!token.IsNullOrWhiteSpace())
                client.DefaultRequestHeaders.Add("token", token);

            client.Timeout = Settings.Timeout();

            return client;
        }

        protected virtual TrnJsonHttpClient BuildWebApiClient()
        {
            return BuildWebApiClient(Settings.BaseAddress());
        }

        protected virtual string NormalizeBaseAddress(string baseAddress)
        {
            return !baseAddress.EndsWith("/") ? baseAddress += "/" : baseAddress;
        }

        /// <summary>
        /// Options
        /// </summary>
        public ITrnWebApiClientRepositorySettings<TUser> Settings { get; }

        /// <summary>
        /// IsOnline
        /// </summary>
        public bool IsOnline { get; protected set; }
    }
}