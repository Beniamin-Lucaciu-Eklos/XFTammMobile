using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth
{
    [ExcludeFromCodeCoverage]
    public class UserChangeUserNameOutcomeV1 : AuthResultBaseV1, ITrnDto
    {
        public string NewUserName { get; set; }
    }
}
