using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Invoke.WSAUTHFrontend;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.Auth
{
    public static class AuthV1EIPMappingHelper
    {
        private static Invoke.WSAUTHFrontend.AuthenticationType[] _knownEipAuthAuthentications = new Invoke.WSAUTHFrontend.AuthenticationType[] { Invoke.WSAUTHFrontend.AuthenticationType.ActiveDirectory, Invoke.WSAUTHFrontend.AuthenticationType.Form };

        public static Invoke.WSAUTHFrontend.AuthenticationType[] KnownEipAuthAuthentications => _knownEipAuthAuthentications;

        public static Invoke.WSAUTHFrontend.AuthenticationType MapAuthenticationType(TrnAuthenticationKind authenticationKind)
        {
            switch (authenticationKind)
            {
                case TrnAuthenticationKind.ActiveDirectory:
                    return Invoke.WSAUTHFrontend.AuthenticationType.ActiveDirectory;

                case TrnAuthenticationKind.Form:
                default:
                    return Invoke.WSAUTHFrontend.AuthenticationType.Form;

            }
        }

        public static TrnAuthenticationKind MapAuthenticationType(Invoke.WSAUTHFrontend.AuthenticationType authenticationType)
        {
            if (!KnownEipAuthAuthentications.Contains(authenticationType))
                throw new TrnNotSupportedException($"Unable to map EIP.AUTH authentication type {authenticationType.ToString()} : not supported yet!");

            switch (authenticationType)
            {
                case Invoke.WSAUTHFrontend.AuthenticationType.ActiveDirectory:
                    return TrnAuthenticationKind.ActiveDirectory;

                default:
                case Invoke.WSAUTHFrontend.AuthenticationType.Form:
                    return TrnAuthenticationKind.Form;
            }
        }

        public static AuthInfoOutcomeV1 MapAuthInfoV1(OutcomeInfo outcomeInfo, ITrnContext context)
        {
            var outcome = new AuthInfoOutcomeV1()
            {
                Code = outcomeInfo.Code,
                Description = outcomeInfo.Description,
                Detail = outcomeInfo.Detail,
                IsValid = outcomeInfo.IsValid,
            };

            if (outcome.IsValid)
            {
                var allowedAuthentications = outcomeInfo.User.Locations.Select(y => MapAuthenticationType(y.Authentication)).ToArray();
                var activeAuthentications = outcomeInfo.User.Locations.Where(x => x.IsActive).Select(y => MapAuthenticationType(y.Authentication)).ToArray();
                var username = outcomeInfo.User.Locations.Where(x => x.Authentication == AuthenticationType.Form).FirstOrDefault()?.Username;

                outcome.AuthInfo = new AuthInfoV1
                {
                    AuthenticationKinds = new TrnEnumCollection<TrnAuthenticationKind>(context, activeAuthentications),
                    AllowedAuthenticationKinds = new TrnEnumCollection<TrnAuthenticationKind>(context, allowedAuthentications),
                    Email = outcomeInfo.User.Email,
                    InternalId = outcomeInfo.User.UserCode,
                    UserName = username,
                };
            }

            return outcome;
        }
    }
}
