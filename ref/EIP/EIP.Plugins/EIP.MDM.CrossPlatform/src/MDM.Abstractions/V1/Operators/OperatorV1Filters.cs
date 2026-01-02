using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators
{
    /// <summary>
    /// Operator filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class OperatorV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Operator Id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }
        /// <summary>
        /// Filter Operator description: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter Description { get; set; }
        /// <summary>
        /// Filter Operator company id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }
        /// <summary>
        /// Filter Operator company description: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter CompanyDescription { get; set; }
        /// <summary>
        /// Filter Operator Company Profile id: only Equal comparison is supported
        /// </summary>
        public TrnStringFilter CompanyProfileId { get; set; }
        /// <summary>
        /// Filter Operator profile id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter SwProfileId { get; set; }
        /// <summary>
        /// Filter Operator SmartMetering enabled services: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> SmartMeteringEnabledServices { get; set; }
        /// <summary>
        /// Filter Operator SmartGrid enabled services: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> SmartGridEnabledServices { get; set; }
        /// <summary>
        /// Filter Operator SmartThings enabled services: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> SmartThingsEnabledServices { get; set; }
        /// <summary>
        /// Filter Operator SmartLighting enabled services: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> SmartLightingEnabledServices { get; set; }
        /// <summary>
        /// Filter Operator SmartNetwork enabled services: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> SmartNetworkEnabledServices { get; set; }
    }

    /// <summary>
    /// Unlinked operator filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class UnlinkedOperatorV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Unlinked Operator Description: Equal or Like comparison is supported, default is Equal. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Description { get; set; }
    }
}