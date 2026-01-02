using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
#if DEBUG
#endif

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public static class TestHelper
    {
        public static MdmV1UnitOfWork BuildTestUnitOfWork(OnLogMessage logMessage)
        {
            IMdmContext context = CreateContext(logMessage);
            var uow = DependencyResolverV1.GetMdmV1UnitOfWork(context);
            return uow;
        }

        public static IMdmContext CreateContext(OnLogMessage logMessage)
        {
            var context = MdmApplicationStub.Current.ContextFactory.Create(new TrnLoggerStub { OnLogMessage = logMessage });
            return context;
        }

        public static async Task<TrnHttpClientOutcome<byte[]>> PerformGetFileAsync(string relativeUrl, string token, PerformOptions options)
        {
            var _client = options.HttpOptions.BuildJsonHttpClient(token);

            var result = await _client.PerformGetFileAsync(relativeUrl, options.CancellationToken).ConfigureAwait(false);

            if (result.IsSuccess)
            {
                byte[] fileContent = new byte[result.Outcome.Data.Length];

                await result.Outcome.Data.ReadAsync(fileContent, 0, (int)result.Outcome.Data.Length).ConfigureAwait(false);
                return new TrnHttpClientOutcome<byte[]>(result.RequestUrl, result.Response,
                                                        new TrnDataOutcome<byte[]>(fileContent, 1, 0, true, TrnDataOutcomeStatus.Success));
            }
            else
                return new TrnHttpClientOutcome<byte[]>(result.RequestUrl, result.Response, result.ErrorOutcome);
        }

        public static async Task<TrnHttpClientOutcome<TResult>> PerformJsonGetAsync<TResult>(string relativeUrl, string token, PerformOptions options)
        {
            var _client = options.HttpOptions.BuildJsonHttpClient(token);

            var result = await _client.PerformGetAsync<TResult>(relativeUrl, options.CancellationToken).ConfigureAwait(false);

            return result;
        }

        public static Task<TrnHttpClientOutcome<TEntity>> PerformJsonPostAsync<TEntity>(TEntity entity, string relativeUrl, string token, PerformOptions options)
        {
            return PerformJsonPostAsync<TEntity, TEntity>(entity, relativeUrl, token, options);
        }

        public static async Task<TrnHttpClientOutcome<TResult>> PerformJsonPostAsync<TEntity, TResult>(TEntity entity, string relativeUrl, string token, PerformOptions options)
        {
            var _client = options.HttpOptions.BuildJsonHttpClient(token);

            var result = await _client.PerformPostAsync<TEntity, TResult>(relativeUrl, entity, options.CancellationToken).ConfigureAwait(false);

            return result;
        }

        public static Task<TrnHttpClientOutcome<TEntity>> PerformJsonPatchAsync<TEntity>(TEntity entity, string relativeUrl, string token, PerformOptions options)
        {
            return PerformJsonPatchAsync<TEntity, TEntity>(entity, relativeUrl, token, options);
        }

        public static async Task<TrnHttpClientOutcome<TResult>> PerformJsonPatchAsync<TEntity, TResult>(TEntity entity, string relativeUrl, string token, PerformOptions options)
        {
            var _client = options.HttpOptions.BuildJsonHttpClient(token);

            var result = await _client.PerformPatchAsync<TEntity, TResult>(relativeUrl, entity, options.CancellationToken).ConfigureAwait(false);

            return result;
        }

        public static Task<TrnHttpClientOutcome<TEntity>> PerformJsonPutAsync<TEntity>(TEntity entity, string relativeUrl, string token, PerformOptions options)
        {
            return PerformJsonPutAsync<TEntity, TEntity>(entity, relativeUrl, token, options);
        }

        public static async Task<TrnHttpClientOutcome<TResult>> PerformJsonPutAsync<TEntity, TResult>(TEntity entity, string relativeUrl, string token, PerformOptions options)
        {
            var _client = options.HttpOptions.BuildJsonHttpClient(token);

            var result = await _client.PerformPutAsync<TEntity, TResult>(relativeUrl, entity, options.CancellationToken).ConfigureAwait(false);

            return result;
        }

        public static async Task<TrnHttpClientOutcome<int>> PerformJsonDeleteAsync(string relativeUrl, string token, PerformOptions options)
        {
            var _client = options.HttpOptions.BuildJsonHttpClient(token);

            var result = await _client.PerformDeleteAsync(relativeUrl, options.CancellationToken).ConfigureAwait(false);

            return result;
        }
    }
}