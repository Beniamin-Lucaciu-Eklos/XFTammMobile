using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileActivityDeviceDataV1
    {
        public string ModelCode { get; set; }
        public string HesProtocolCode { get; set; }
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public TammMobileDeviceParametersV1 Parameters { get; set; }
        public TammMobileDeviceDataV1 Data { get; set; }
    }
}
