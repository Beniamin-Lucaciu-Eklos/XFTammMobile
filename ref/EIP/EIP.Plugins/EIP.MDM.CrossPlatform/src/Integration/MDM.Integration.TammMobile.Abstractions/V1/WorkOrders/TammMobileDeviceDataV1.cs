using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Data.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileDeviceDataV1
    {
        public TammMobileDeviceCurrentReadingsV1 CurrentReadings { get; set; }
        public TammMobileDeviceBillingReadingsV1 LastBillingReadings { get; set; }
        public TammMobileDeviceLoadProfilesV1 LoadProfiles { get; set; }
    }
}