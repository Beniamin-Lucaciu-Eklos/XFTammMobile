using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies
{
    /// <summary>
    /// Company filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CompanyV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>. 
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }
        /// <summary>
        /// Filter External Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter ExternalId { get; set; }

        /// <summary>
        /// Filter Description: Equal or Like comparison is supported, default is Equal. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Description { get; set; }

        /// <summary>
        /// Filter Code: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Code { get; set; }

        /// <summary>
        /// Filter Company Profile Id: Equal or NotEqual or Null or NotNullcomparison is supported, default is Equal. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CompanyProfileId { get; set; }
    }

    /// <summary>
    /// Unlinked company filters
    /// </summary>
    public class UnlinkedCompanyV1Filters : ITrnFilters
    {
        /// <summary>
        /// Unlinked Company Description: Equal or Like comparison is supported, default is Equal. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Description { get; set; }
    }
}