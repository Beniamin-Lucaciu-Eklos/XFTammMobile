using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Web
{
    public class TrnJsonHttpClient : HttpClient
    {
        private const string JsonMediaType = "application/json";

        /// <summary>
        /// TrnJsonHttpClient
        /// </summary>
        /// <param name="baseUri">Uri baseUri</param>
        /// <param name="clientHandler">HttpMessageHandler clientHandler</param>
        public TrnJsonHttpClient(Uri baseUri, HttpMessageHandler clientHandler = null, ITrnLogger logger = null)
            : base(clientHandler ?? new HttpClientHandler())
        {
            BaseAddress = baseUri;
            Logger = logger;
            DefaultRequestHeaders.Accept.Clear();
            DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(JsonMediaType));
        }

        /// <summary>
        /// PerformGetFileAsync
        /// </summary>
        /// <param name="url">string url</param>
        /// <param name="cancellationToken">CancellationToken cancellationToken</param>
        /// <returns>TrnHttpClientOutcome of Stream</returns>
        public async Task<TrnHttpClientOutcome<Stream>> PerformGetFileAsync(string url, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = null;
            try
            {
                response = await GetAsync(url, cancellationToken/*, HttpCompletionOption.ResponseHeadersRead*/).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                    var result = stream.AsCompleted();
                    return new TrnHttpClientOutcome<Stream>(url, response, result);
                }
                else
                {
                    var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    TrnDataOutcome<TrnErrorOutcome> errorContent;
                    if (!json.IsNullOrEmpty())
                    {
                        errorContent = json.DeserializeJson<TrnDataOutcome<TrnErrorOutcome>>(TrnJsonSettings.Legacy);
                    }
                    else
                    {
                        errorContent = new TrnHttpClientException($"StatusCode:{response.StatusCode}").AsOutcome(Logger);
                    }

                    return new TrnHttpClientOutcome<Stream>(url, response, errorContent);
                }
            }
            catch (Exception ex)
            {
                return TryParseException<Stream>(ex, BaseAddress, url, response, cancellationToken);
            }
        }

        /// <summary>
        /// PerformGetAsync 
        /// </summary>
        /// <typeparam name="TResult">get TResult type value</typeparam>
        /// <param name="url">string url</param>
        /// <param name="cancellationToken">CancellationToken cancellationToken</param>
        /// <returns>TrnHttpClientOutcome of type TResult</returns>
        public async Task<TrnHttpClientOutcome<TResult>> PerformGetAsync<TResult>(string url, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = null;
            try
            {
                response = await GetAsync(url, cancellationToken).ConfigureAwait(false);
                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                var outcome = ParseResponse<TResult>(json, BaseAddress, url, response);
                return outcome;
            }
            catch (Exception ex)
            {
                return TryParseException<TResult>(ex, BaseAddress, url, response, cancellationToken);
            }
        }

        /// <summary>
        /// PerformPostAsync
        /// </summary>
        /// <typeparam name="TEntity">send TEntity type value</typeparam>
        /// <param name="url">string url</param>
        /// <param name="entity">TEntity entity</param>
        /// <param name="cancellationToken">CancellationToken cancellationToken</param>
        /// <returns>TrnHttpClientOutcome of type TEntity</returns>
        public Task<TrnHttpClientOutcome<TEntity>> PerformPostAsync<TEntity>(string url, TEntity entity, CancellationToken cancellationToken)
        {
            return PerformPostAsync<TEntity, TEntity>(url, entity, cancellationToken);
        }

        /// <summary>
        /// PerformPostAsync
        /// </summary>
        /// <typeparam name="TEntity">send TEntity type value</typeparam>
        /// <typeparam name="TResult">get TResult type value from body</typeparam>
        /// <param name="url">string url</param>
        /// <param name="entity">TEntity entity</param>
        /// <param name="cancellationToken">CancellationToken cancellationToken</param>
        /// <returns>TrnHttpClientOutcome of type TResult</returns>
        public async Task<TrnHttpClientOutcome<TResult>> PerformPostAsync<TEntity, TResult>(string url, TEntity entity, CancellationToken cancellationToken)
        {
            using (var tsTimeout = new CancellationTokenSource(Timeout))
            using (var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, tsTimeout.Token))
            {
                Task<HttpResponseMessage> taskPost;
                HttpResponseMessage response = null;
                try
                {
                    HttpContent postContent = new StringContent(entity.SerializeAsJson(TrnJsonSettings.Legacy), Encoding.UTF8, JsonMediaType);

                    taskPost = PostAsync(url, postContent, cts.Token);

                    response = await taskPost.ConfigureAwait(false);

                    string json = await taskPost.Result.Content.ReadAsStringAsync().ConfigureAwait(false);

                    var outcome = ParseResponse<TResult>(json, BaseAddress, url, response);
                    return outcome;
                }
                catch (Exception ex)
                {
                    var outcome = await Task.FromResult(TryParseException<TResult>(ex, BaseAddress, url, response, cancellationToken)).ConfigureAwait(false);
                    return outcome;
                }
            }
        }

        /// <summary>
        /// PerformPutAsync
        /// </summary>
        /// <typeparam name="TEntity">get TEntity type value</typeparam>
        /// <param name="url">string url</param>
        /// <param name="entity">TEntity entity</param>
        /// <param name="cancellationToken">CancellationToken cancellationToken</param>
        /// <returns>TrnHttpClientOutcome of type TEntity</returns>
        public Task<TrnHttpClientOutcome<TEntity>> PerformPutAsync<TEntity>(string url, TEntity entity, CancellationToken cancellationToken)
        {
            return PerformPutAsync<TEntity, TEntity>(url, entity, cancellationToken);
        }

        /// <summary>
        /// PerformPutAsync
        /// </summary>
        /// <typeparam name="TEntity">TEntity param</typeparam>
        /// <typeparam name="TResult">get TResult param</typeparam>
        /// <param name="url">string url</param>
        /// <param name="entity">TEntity entity</param>
        /// <param name="cancellationToken">CancellationToken cancellationToken</param>
        /// <returns>TrnHttpClientOutcome of type TResult</returns>
        public async Task<TrnHttpClientOutcome<TResult>> PerformPutAsync<TEntity, TResult>(string url, TEntity entity, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpContent postContent = new StringContent(entity.SerializeAsJson(TrnJsonSettings.Legacy), Encoding.UTF8, JsonMediaType);

                response = await PutAsync(url, postContent, cancellationToken).ConfigureAwait(false);
                string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                var outcome = ParseResponse<TResult>(json, BaseAddress, url, response);
                return outcome;
            }
            catch (Exception ex)
            {
                return TryParseException<TResult>(ex, BaseAddress, url, response, cancellationToken);
            }
        }

        /// <summary>
        /// PerformPatchAsync
        /// </summary>
        /// <typeparam name="TEntity">TEntity param</typeparam>
        /// <param name="url">string url</param>
        /// <param name="entity">TEntity entity</param>
        /// <param name="cancellationToken">CancellationToken cancellationToken</param>
        /// <returns>TrnHttpClientOutcome of type TEntity</returns>
        public Task<TrnHttpClientOutcome<TEntity>> PerformPatchAsync<TEntity>(string url, TEntity entity, CancellationToken cancellationToken)
        {
            return PerformPatchAsync<TEntity, TEntity>(url, entity, cancellationToken);
        }

        /// <summary>
        /// PerformPatchAsync method
        /// </summary>
        /// <typeparam name="TEntity">TEntity param</typeparam>
        /// <typeparam name="TResult">TResult param</typeparam>
        /// <param name ="url"> string url</param>
        /// <param name="entity">TEntity entity</param>
        /// <param name="cancellationToken">CancellationToken cancellationToken</param>
        /// <returns>TrnHttpClientOutcome of type TResult</returns>
        public async Task<TrnHttpClientOutcome<TResult>> PerformPatchAsync<TEntity, TResult>(string url, TEntity entity, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = null;
            try
            {
                var method = new HttpMethod("PATCH");
                HttpContent patchContent = new StringContent(entity.SerializeAsJson(TrnJsonSettings.Legacy), Encoding.UTF8, JsonMediaType);
                var request = new HttpRequestMessage(method, url) { Content = patchContent };

                response = await SendAsync(request, cancellationToken).ConfigureAwait(false);

                string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                var outcome = ParseResponse<TResult>(json, BaseAddress, url, response);
                return outcome;
            }
            catch (Exception ex)
            {
                return TryParseException<TResult>(ex, BaseAddress, url, response, cancellationToken);
            }
        }

        /// <summary>
        /// PerformDeleteAsync
        /// </summary>
        /// <param name="url">string url</param>
        /// <param name="cancellationToken">CancellationToken cancellationToken</param>
        /// <returns>TrnHttpClientOutcome of type int</returns>
        public async Task<TrnHttpClientOutcome<int>> PerformDeleteAsync(string url, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = null;
            try
            {
                response = await DeleteAsync(url, cancellationToken).ConfigureAwait(false);
                string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                var outcome = ParseResponse<int>(json, BaseAddress, url, response);
                return outcome;
            }
            catch (Exception ex)
            {
                return TryParseException<int>(ex, BaseAddress, url, response, cancellationToken);
            }
        }

        protected virtual TrnHttpClientOutcome<TResult> ParseResponse<TResult>(string jsonOutcome, Uri baseAddress, string url, HttpResponseMessage response)
        {
            string fullUrl = baseAddress.ToString() + url;

            try
            {
                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        var content = jsonOutcome.DeserializeJson<TrnDataOutcome<TResult>>(TrnJsonSettings.Legacy);
                        return new TrnHttpClientOutcome<TResult>(fullUrl, response, content);
                    }
                    catch (Exception ex)
                    {
                        var errorContent = new TrnHttpClientException(TrnErrorCode.CriticalClientError, $"StatusCode:{response.StatusCode} - outcome:{jsonOutcome} - error:{ex.Message}").AsOutcome(Logger);
                        return new TrnHttpClientOutcome<TResult>(fullUrl, response, errorContent);
                    }
                }
                else
                {
                    TrnDataOutcome<TrnErrorOutcome> errorContent;
                    if (!jsonOutcome.IsNullOrEmpty())
                    {
                        try
                        {
                            errorContent = jsonOutcome.TryDeserializeJson<TrnDataOutcome<TrnErrorOutcome>>(TrnJsonSettings.Legacy);

                            if (errorContent?.Data is null)
                            {
                                string errorCode = response.StatusCode == System.Net.HttpStatusCode.Unauthorized
                                                    ? TrnErrorCode.Unauthorized
                                                    : TrnErrorCode.CriticalServerError;

                                errorContent = new TrnHttpClientException(errorCode, $"StatusCode:{response.StatusCode} - outcome:{jsonOutcome}").AsOutcome(Logger);
                            }
                        }
                        catch (Exception ex)
                        {
                            errorContent = new TrnHttpClientException(TrnErrorCode.CriticalClientError, $"StatusCode:{response.StatusCode} - outcome:{jsonOutcome} - error:{ex.Message}").AsOutcome(Logger);
                        }
                    }
                    else
                    {
                        errorContent = new TrnHttpClientException($"StatusCode:{response.StatusCode}").AsOutcome(Logger);
                    }

                    return new TrnHttpClientOutcome<TResult>(fullUrl, response, errorContent);
                }
            }
            catch (Exception ex)
            {
                return TryParseException<TResult>(ex, baseAddress, url, response, CancellationToken.None);
            }
        }

        protected virtual TrnHttpClientOutcome<TResult> TryParseException<TResult>(Exception ex,
                                                                                    Uri baseAddress,
                                                                                    string url,
                                                                                    HttpResponseMessage response,
                                                                                    CancellationToken cancellationToken)
        {
            string fullUrl = $"{baseAddress}{url}";
            TrnDataOutcome<TrnErrorOutcome> errorContent;
            bool isCanceled = false;

            try
            {
                if (ex is OperationCanceledException)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                    isCanceled = true;
                        errorContent = new TrnCanceledException(ex).AsOutcome(Logger);
                    }
                    else
                    {
                        errorContent = new TrnTimeoutException(ex).AsOutcome(Logger);
                    }
                }
                else if (ex is TimeoutException)
                {
                    errorContent = new TrnTimeoutException(ex).AsOutcome(Logger);
                }
                else
                    errorContent = ex.AsOutcome(Logger);
            }
            catch (Exception exFatal)
            {
                errorContent = new TrnHttpClientException(exFatal).AsOutcome(Logger);
            }

            var outcome = new TrnHttpClientOutcome<TResult>(fullUrl, response, errorContent, isCanceled);
            return outcome;
        }

        protected ITrnLogger Logger { get; }
    }
}