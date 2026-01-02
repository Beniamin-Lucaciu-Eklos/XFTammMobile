using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings
{
    /// <summary>
    /// Filters of the tamm mobile license
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammMobileSettingV1Filters
    {
        /// <summary>
        /// Filter Company id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class InternalTammMobileSettingV1Filters : TammMobileSettingV1Filters
    {
        /// <summary>
        /// Filter settings parameters: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Parameters { get; set; }
    }
}
