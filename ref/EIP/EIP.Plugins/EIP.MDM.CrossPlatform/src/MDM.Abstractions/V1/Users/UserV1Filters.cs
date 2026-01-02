using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users
{
    /// <summary>
    /// Filters of the user
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class UserV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter User id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }
        /// <summary>
        /// Filter Username: Equal or Like or StartsWith comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter Username { get; set; }
        /// <summary>
        /// Filter User first name profile id: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter FirstName { get; set; }
        /// <summary>
        /// Filter User last name: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter LastName { get; set; }
        /// <summary>
        /// Filter User email: only Equal comparison is supported
        /// </summary>
        public TrnStringFilter Email { get; set; }
        /// <summary>
        /// Filter User language: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnLanguage> Language { get; set; }
        /// <summary>
        /// Filter User company profile id: only Equal comparison is supported 
        /// </summary>
        public TrnStringArrayFilter CompanyProfileId { get; set; }
        /// <summary>
        /// Filter User last access date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOrEqual
        /// </summary>
        public TrnDateTimeFilter LastAccessDate { get; set; }
        /// <summary>
        /// Filter User status: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnUserStatus> Status { get; set; }

        /// <summary>
        /// Filter User internal id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter InternalId { get; set; }

        /// <summary>
        /// Filter Sw feature: only Equal comparison is supported
        /// </summary>
        public TrnStringFilter SwFeatureCode { get; set; }
        
    }
}