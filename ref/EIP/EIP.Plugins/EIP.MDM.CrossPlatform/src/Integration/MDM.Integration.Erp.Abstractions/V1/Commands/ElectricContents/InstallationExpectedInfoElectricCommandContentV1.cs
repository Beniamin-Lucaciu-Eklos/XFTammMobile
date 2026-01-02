using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class InstallationExpectedInfoElectricCommandContentV1 : IInstallationExpectedInfoElectricCommandContentV1
    {
        public string ExpectedMeterCode { get; set; }
        
        public string ExpectedDeviceSerialNumber { get; set; }
    }
}
