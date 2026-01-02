using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceMainInfoV1 : ITrnDto
    {
        /// <summary>
        /// Resource id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Serial number
        /// </summary>
        [TrnMap(MdmProperty.SerialNumber)]
        public string SerialNumber { get; set; }

        /// <summary>
        /// Remote reading id
        /// </summary>
        [TrnMap(MdmProperty.RemoteReadingId)]
        public string RemoteReadingId { get; set; }

        /// <summary>
        /// Protocol used by one Hes for the communication (manufacturer)
        /// </summary>
        [TrnMap(MdmProperty.HesProtocol)]
        public DeviceHesProtocolV1 HesProtocol { get; set; } = new DeviceHesProtocolV1();

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(SerialNumber), SerialNumber);
        }
    }
}