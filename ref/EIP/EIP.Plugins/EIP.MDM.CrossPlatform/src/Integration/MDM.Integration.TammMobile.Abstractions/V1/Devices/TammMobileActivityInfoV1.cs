using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices
{
    public interface ITammMobileActivityInfoV1
    {
        string DeviceSerialNumber { get; set; }
        string SupplyPointCode { get; set; }
        string DeviceModelCode { get; set; }
        TammMobileDeviceKind? DeviceKind { get; set; }
        TammMobileHandHeldRequestSource? Source { get; set; }
        string SourceId { get; set; }
        string SourceExternalId { get; set; }
        string SourceCode { get; set; }
        string SourceActivityCode { get; set; }
    }

    public class TammMobileActivityInfoV1 : ITammMobileActivityInfoV1
    {
        public string DeviceSerialNumber { get; set; }
        public string SupplyPointCode { get; set; }
        public string DeviceModelCode { get; set; }
        public TammMobileDeviceKind? DeviceKind { get; set; }
        public TammMobileHandHeldRequestSource? Source { get; set; }
        public string SourceId { get; set; }
        public string SourceExternalId { get; set; }
        public string SourceCode { get; set; }
        public string SourceActivityCode { get; set; }
    }
}
