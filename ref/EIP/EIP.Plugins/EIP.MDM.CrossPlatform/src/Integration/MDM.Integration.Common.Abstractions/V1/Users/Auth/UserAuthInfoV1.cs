using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth
{
    /// <summary>
    /// Auth info of user
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class UserAuthInfoV1 : ITrnDto
    {
        /// <summary>
        /// User Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Username
        /// </summary>
        [TrnMap(MdmProperty.AuthInfo)]
        public AuthInfoV1 AuthInfo { get; set; }
    }
}
