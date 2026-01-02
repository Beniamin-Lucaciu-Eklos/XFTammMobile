using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures
{
    /// <summary>
    /// A Sw Feature
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwFeatureBaseInfoV1 : ITrnDto
    {
        /// <summary>
        /// Permission code
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }
    }
}