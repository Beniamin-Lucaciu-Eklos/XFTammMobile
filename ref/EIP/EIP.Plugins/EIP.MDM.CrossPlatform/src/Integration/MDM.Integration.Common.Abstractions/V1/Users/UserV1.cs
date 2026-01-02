using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users
{
    [ExcludeFromCodeCoverage]
    public class UserMainInfoV1 : ITrnDto
    {
        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// User name
        /// </summary>
        [TrnMap(MdmProperty.UserName)]
        public string UserName { get; set; }

        /// <summary>
        /// First name
        /// </summary>
        [TrnMap(MdmProperty.FirstName)]
        public string FirstName { get; set; }

        /// <summary>
        /// Last name
        /// </summary>
        [TrnMap(MdmProperty.LastName)]
        public string LastName { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(UserName), UserName);
        }
    }

    /// <summary>
    /// A user
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class UserV1 : UserMainInfoV1
    {
        /// <summary>
        /// Email
        /// </summary>
        [TrnMap(MdmProperty.Email)]
        public string Email { get; set; }

        /// <summary>
        /// Language
        /// </summary>
        [TrnMap(MdmProperty.Language)]
        public TrnEnum<TrnLanguage> Language { get; set; }

        /// <summary>
        ///  Date of last access
        /// </summary>
        [TrnMap(MdmProperty.LastAccessDate)]
        public DateTime? LastAccessDate { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<TrnUserStatus> Status { get; set; }

        /// <summary>
        /// Internal ID
        /// </summary>
        [TrnMap(MdmProperty.InternalId)]
        public string InternalId { get; set; }

        /// <summary>
        /// Company profile of the user
        /// </summary>
        [TrnMap(MdmProperty.CompanyProfile)]
        public CompanyProfileReducedV1 CompanyProfile { get; set; }

        /// <summary>
        /// List of <see cref="OperatorV1"/> of user
        /// </summary>
        [TrnMap(MdmProperty.Operators)]
        public List<OperatorV1> Operators { get; set; }

        /// <summary>
        /// List of <see cref="SwFeatureV1"/> of user
        /// </summary>
        [TrnMap(MdmProperty.SwFeatures)]
        public List<SwFeatureV1> SwFeatures { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.IsAdmin)]
        public bool IsAdmin { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(Email), Email);
        }
    }
}