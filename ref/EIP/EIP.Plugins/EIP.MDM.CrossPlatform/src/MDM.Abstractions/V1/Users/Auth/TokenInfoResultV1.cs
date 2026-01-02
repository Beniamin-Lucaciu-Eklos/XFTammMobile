using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TokenInfoResultV1 : AuthResultBaseV1, ITrnDto
    {
        public string OperatorCode { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }
    }
}
