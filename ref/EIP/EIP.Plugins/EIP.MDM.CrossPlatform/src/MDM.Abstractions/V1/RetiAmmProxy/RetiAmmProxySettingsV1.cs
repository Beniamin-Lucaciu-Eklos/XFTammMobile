using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class RetiAmmProxySettingsV1 : ITrnDto
    {
        public bool IsTammMobileGasKeyRequestProxyEnabled { get; set; }
        
        public bool IsTammMobileWaterKeyRequestProxyEnabled { get; set; }
        
        public bool IsTammMobileGasDataProxyEnabled { get; set; }
        
        public bool IsTammMobileWaterDataProxyEnabled { get; set; }
        
        public string Url { get; set; }
    }
}
