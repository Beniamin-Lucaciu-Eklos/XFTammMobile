using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class AuthResultBaseV1 : ITrnDto
    {
        public bool IsValid { get; set; }
        public int Code { get; set; }
        public string Description { get; set; }
        public string Detail { get; set; }
    }
}
