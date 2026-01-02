using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth
{
    [ExcludeFromCodeCoverage]
    public class AuthInfoOutcomeV1 : AuthResultBaseV1, ITrnDto
    {
        public AuthInfoV1 AuthInfo { get; set; }
    }
}
