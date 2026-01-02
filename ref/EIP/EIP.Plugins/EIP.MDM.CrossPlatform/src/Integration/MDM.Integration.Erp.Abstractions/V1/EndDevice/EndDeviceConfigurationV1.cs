using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDevice
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class EndDeviceConfigurationV1 : ITrnDto
    {
        public MdmEndDeviceConfigurationKind? Kind { get; set; }

        public string RawValue { get; set; }
    }
}
