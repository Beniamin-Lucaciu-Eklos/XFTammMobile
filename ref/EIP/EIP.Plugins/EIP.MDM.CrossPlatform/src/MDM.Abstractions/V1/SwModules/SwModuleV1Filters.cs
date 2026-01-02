using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules
{
    /// <summary>
    /// Filters of Sw Module
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwModuleV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }
        /// <summary>
        /// Filter Code: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Code { get; set; }
        /// <summary>
        /// Filter Internal Code: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter InternalCode { get; set; }
        /// <summary>
        /// Filter Description: Equal or Like comparison is supported, default is Equal
        /// </summary>
        public TrnStringFilter Description { get; set; }
        /// <summary>
        /// Filter Application: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnApplicationKind> Application { get; set; }
    }
}