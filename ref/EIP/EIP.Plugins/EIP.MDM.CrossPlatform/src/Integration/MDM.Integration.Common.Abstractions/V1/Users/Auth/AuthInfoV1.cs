using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth
{
    /// <summary>
    /// Auth info
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class AuthInfoV1 : ITrnDto
    {
        /// <summary>
        /// Email
        /// </summary>
        [TrnMap(MdmProperty.Email)]
        public string Email { get; set; }

        /// <summary>
        /// Allowed Authentication Kinds
        /// </summary>
        [TrnMap(MdmProperty.AllowedAuthenticationKinds)]
        public TrnEnumCollection<TrnAuthenticationKind> AllowedAuthenticationKinds { get; set; }

        /// <summary>
        /// Authentication Kinds
        /// </summary>
        [TrnMap(MdmProperty.AuthenticationKinds)]
        public TrnEnumCollection<TrnAuthenticationKind> AuthenticationKinds { get; set; }

        /// <summary>
        /// User Internal ID (EIP.AUTH User code)
        /// </summary>
        [TrnMap(MdmProperty.InternalId)]
        public string InternalId { get; set; }

        /// <summary>
        /// Username
        /// </summary>
        [TrnMap(MdmProperty.UserName)]
        public string UserName { get; set; }

        public bool IsFormAuthenticationActive() => AuthenticationKinds?.Contains(TrnAuthenticationKind.Form) ?? false;
    }
}
