using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointMeterV1 : InstalledMeterV1
    {
        public SupplyPointMeterV1() { }

        /// <summary>
        /// Supply Point
        /// </summary>
        [TrnMap(MdmProperty.SupplyPoint)]
        public SupplyPointMainInfoV1 SupplyPoint { get; set; }

        /// <summary>
        /// Meter
        /// </summary>
        [TrnMap(MdmProperty.Meter)]
        public MeterV1 Meter { get; set; }

        /// <summary>
        /// Device Ip Address
        /// </summary>
        [TrnMap(MdmProperty.IpAddress)]
        public string IpAddress { get; set; }

        /// <summary>
        /// Device Ip Port
        /// </summary>
        [TrnMap(MdmProperty.IpPort)]
        public string IpPort { get; set; }

        /// <summary>
        /// Device Network Address
        /// </summary>
        [TrnMap(MdmProperty.DeviceNetworkAddress)]
        public string DeviceNetworkAddress { get; set; }

        /// <summary>
        /// Device Phone Number
        /// </summary>
        [TrnMap(MdmProperty.DevicePhoneNumber)]
        public string DevicePhoneNumber { get; set; }

        /// <summary>
        /// Physical Address
        /// </summary>
        [TrnMap(MdmProperty.PhysicalAddress)]
        public int? PhysicalAddress { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .AddIf(() => nameof(SupplyPoint), SupplyPoint?.Id)
                .AddIf(() => nameof(Meter), Meter?.Id);
        }
    }
}