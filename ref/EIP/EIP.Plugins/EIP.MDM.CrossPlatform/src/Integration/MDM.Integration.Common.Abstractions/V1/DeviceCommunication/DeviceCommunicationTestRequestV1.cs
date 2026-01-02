using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceCommunicationTestRequestV1
    {
        public string CompanyId { get; set; }

        public string HesPluginId { get; set; }

        public string HesProtocolCode { get; set; }

        public string RemoteReadingId { get; set; }

        public MdmOutboundCallCommunicationMode? Mode { get; set; }

        public string DeviceNetworkAddress { get; set; }

        public string DevicePhoneNumber { get; set; }

        public string DeviceSecurityKey { get; set; }

        public bool? ApplyDeviceClockSynchronizationStrategy { get; set; }

        public string PhysicalAddress { get; set; }
    }
}
