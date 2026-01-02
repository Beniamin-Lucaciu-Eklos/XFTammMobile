using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool.Testers
{
    public static class AuthTester
    {
        public static Task<TrnHttpClientOutcome<LoggedUserV1>> ThrowIfNotLoginAsApplicationAsync(PerformOptions options)
        {
            return ThrowIfNotLoginAsync(SampleStorage.SampleDto.SampleUserEmail, SampleStorage.SampleDto.SamplePassword, SampleStorage.SampleDto.SampleAuthenticationKind, options);
        }

        public static async Task<TrnHttpClientOutcome<LoggedUserV1>> ThrowIfNotLoginAsync(string userName, string password, TrnAuthenticationKind authenticationKind, PerformOptions options)
        {
            var outcome = await LoginAsync(userName, password, authenticationKind, options).ConfigureAwait(false);

            if (!outcome.IsSuccess)
                throw new TrnUnauthorizeException(null, outcome.ErrorOutcome.Data.ErrorMessage);

            return outcome;
        }

        public static Task<TrnHttpClientOutcome<LoggedUserV1>> LoginAsApplicationAsync(PerformOptions options)
        {
            return LoginAsync(SampleStorage.SampleDto.SampleUserEmail, SampleStorage.SampleDto.SamplePassword, SampleStorage.SampleDto.SampleAuthenticationKind, options);
        }

        public static Task<TrnHttpClientOutcome<LoggedUserV1>> LoginAsync(string userName, string password, TrnAuthenticationKind authenticationKind, PerformOptions options)
        {
            var client = options.HttpOptions.BuildJsonHttpClient();

            var relativeUrl = "api/mdm/v1/auth/login/";

            var loginInfo = new LoginInfoV1()
            {
                UserName = userName,
                Password = password,
                AuthenticationKind = authenticationKind,
                Application = "@AMM"
            };

            return client.PerformPostAsync<LoginInfoV1, LoggedUserV1>(relativeUrl, loginInfo, options.CancellationToken);
        }
    }
}
