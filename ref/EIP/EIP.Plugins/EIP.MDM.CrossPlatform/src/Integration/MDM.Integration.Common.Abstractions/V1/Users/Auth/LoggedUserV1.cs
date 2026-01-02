using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth
{
    /// <summary>
    /// A user logged to TAMM API
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class LoggedUserV1 : UserV1
    {
        /// <summary>
        /// The authentication token. It has to be passed has a HTTP header parameter (named \"token\") to all TAMM API inheriting from MdmAuthorizedController.
        /// </summary>
        [TrnMap(MdmProperty.Token)]
        public string Token { get; set; }

        public LoggedUserV1() { }

        public LoggedUserV1(UserV1 user)
        {
            Id = user.Id;
            UserName = user.UserName;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Email = user.Email;
            Language = user.Language;
            LastAccessDate = user.LastAccessDate;
            Status = user.Status;
            InternalId = user.InternalId;
            CompanyProfile = user.CompanyProfile;
            Operators = user.Operators;
            SwFeatures = user.SwFeatures;
            IsAdmin = user.IsAdmin;
        }
    }
}
