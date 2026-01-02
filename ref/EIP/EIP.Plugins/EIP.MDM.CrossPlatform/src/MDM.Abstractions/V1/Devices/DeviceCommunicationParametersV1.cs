using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceCommunicationParametersV1 : ITrnDto
    {   
        /// <summary>
        /// Firmware version
        /// </summary>
        [TrnMap(MdmProperty.FirmwareVersion)]
        public string FirmwareVersion { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(FirmwareVersion), FirmwareVersion);
        }
    }
}