using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.Core.Mdm.WorkOrders
{
    public class TammMobileRemovedDeviceInfo
    {
        public string SerialNumber { get; set; }

        public TammMobileDeviceCurrentReadingsV1 CurrentReadings { get; set; }

        public TammMobileDeviceBillingReadingsV1 LastBillingReadings { get; set; }
    }
}