using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebDeviceReducedV1 : DeviceMainInfoV1
    {
        /// <summary>
        /// FurtherInfo
        /// </summary>
        [TrnMap(MdmProperty.FurtherInfo)]
        public DeviceFurtherInfoV1 FurtherInfo { get; set; }
    }
}