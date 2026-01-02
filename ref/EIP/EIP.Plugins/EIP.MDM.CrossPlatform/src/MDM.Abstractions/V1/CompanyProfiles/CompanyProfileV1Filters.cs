using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles
{
    /// <summary>
    /// Company Profile filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CompanyProfileV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Company profile id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }
        /// <summary>
        /// Filter Company profile description: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter Description { get; set; }
        /// <summary>
        /// Filter Company profile kind: Equal or NotEqual comparison is supported, default is Equal
        /// </summary>
        public TrnEnumArrayFilter<MdmCompanyProfileKind> Kind { get; set; }
        /// <summary>
        /// Company profile linked companies size: GreaterOrEqual or LesserOrEqual or Between comparison is supported, default is GreaterOrEqual
        /// </summary>
        public TrnIntFilter LinkedCompaniesSize { get; set; }
        /// <summary>
        /// Filter Company id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }
    }
}