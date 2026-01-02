using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileDeviceParametersV1
    {
        public string SerialNumber { get; set; }
        public string SupplyPointCode { get; set; }
        public string DeviceId { get; set; }
        public TammMobileStatusWordStringRawContentV1 StatusWord { get; set; }
        public TammMobileStatusWordStringRawContentV1 ExtendedStatusWord { get; set; }
        public TammMobileStatusWordStringRawContentV1 ExtendedStatusWord2 { get; set; }
        public TammMobileStatusWordStringRawContentV1 ExtendedStatusWord3 { get; set; }
        public string HwVersion { get; set; }
        public string SwVersion { get; set; }
        public string SwVersion2 { get; set; }
        public string FixedSwVersion { get; set; }
        public bool? DisconnectableSupply { get; set; }
        public bool? BidirectionalSupply { get; set; }
        public MdmNetworkVoltageKind? NetworkVoltageKind { get; set; }
    }
}