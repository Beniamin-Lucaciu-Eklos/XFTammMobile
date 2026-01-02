using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwFeatureActivationInfoV1 : SwFeatureV1, ITrnDto
    {
        [TrnMap(MdmProperty.ActivationStatus)]
        public TrnEnum<MdmSwFeatureActivationStatus> ActivationStatus { get; set; }
    }
}