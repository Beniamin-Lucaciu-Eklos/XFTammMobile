using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations
{
    /// <summary>
    /// Sw Module Activation Info Filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwModuleActivationInfoV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Sw Module activation id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }
        /// <summary>
        /// Filter Sw Module Code: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter SwModuleCode { get; set; }
        /// <summary>
        /// Filter Sw Module Name: only Equal comparison is supported
        /// </summary>
        public TrnStringFilter SwModuleName { get; set; }
        /// <summary>
        /// Filter Sw Module activation description: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter SwModuleDescription { get; set; }
        /// <summary>
        /// Filter Sw Module activation application: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnApplicationKind> SwModuleApplication { get; set; }
        /// <summary>
        /// Filter Sw Module activation company id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }
        /// <summary>
        /// Filter Sw Module activation company description: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter CompanyDescription { get; set; }
        /// <summary>
        /// Filter Sw Module activation is active: only Equal comparison is supported
        /// </summary>
        public TrnBooleanFilter isActive { get; set; }
    }
}