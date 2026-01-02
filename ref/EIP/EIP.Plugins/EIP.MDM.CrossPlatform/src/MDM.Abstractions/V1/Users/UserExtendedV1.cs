using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class UserExtendedV1 : UserV1
    {
        public UserExtendedV1() { }

        public UserExtendedV1(UserV1 userV1)
        {
            Id = userV1.Id;
            UserName = userV1.UserName;
            FirstName = userV1.FirstName;
            LastName = userV1.LastName;
            Email = userV1.Email;
            Language = userV1.Language;
            CompanyProfile = userV1.CompanyProfile;
            Operators = userV1.Operators;
            LastAccessDate = userV1.LastAccessDate;
            Status = userV1.Status;
            SwFeatures = userV1.SwFeatures;
            IsAdmin = userV1.IsAdmin;
            InternalId = userV1.InternalId;
        }

        [TrnMap(MdmProperty.AuthenticationKinds)]
        public TrnEnumCollection<TrnAuthenticationKind> AuthenticationKinds { get; set; }
    }
}
