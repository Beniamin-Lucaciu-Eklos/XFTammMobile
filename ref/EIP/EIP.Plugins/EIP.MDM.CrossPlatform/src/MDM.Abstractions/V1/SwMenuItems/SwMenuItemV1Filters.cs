using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems
{
    /// <summary>
    /// Filters of Sw Menu Items
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwMenuItemV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Sw menu items description: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter Description { get; set; }
        /// <summary>
        /// Filter Sw menu items application: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnApplicationKind> Application { get; set; }
        /// <summary>
        /// Filter Sw menu items SmartMetering applicable services: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> SmartMeteringApplicableServices { get; set; }
        /// <summary>
        /// Filter Sw menu items SmartGrid applicable services: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> SmartGridApplicableServices { get; set; }
        /// <summary>
        /// Filter Sw menu items SmartThings applicable services: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> SmartThingsApplicableServices { get; set; }
        /// <summary>
        /// Filter Sw menu items SmartLighting applicable services: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> SmartLightingApplicableServices { get; set; }
        /// <summary>
        /// Filter Sw menu items SmartNetwork applicable services: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> SmartNetworkApplicableServices { get; set; }
        /// <summary>
        /// Filter Company Id: only Equal comparison is supported
        /// </summary>
        public TrnStringFilter CompanyId { get; set; }
    }
}