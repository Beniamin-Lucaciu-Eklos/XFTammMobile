using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class UserUsernameEditV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        [TrnMap(MdmProperty.NewUsername)]
        public string NewUsername { get; set; }
    }
}
