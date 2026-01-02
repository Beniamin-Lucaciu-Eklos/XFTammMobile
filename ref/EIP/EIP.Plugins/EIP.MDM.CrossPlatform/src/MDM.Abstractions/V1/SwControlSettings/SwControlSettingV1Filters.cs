using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwControlSettings
{
    /// <summary>
    /// Sw Control Setting
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwControlSettingV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Control Id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter ControlId { get; set; }
    }
}