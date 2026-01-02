using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log
{
    [ExcludeFromCodeCoverage]
    public class TammMobileLicenseLogRawDataV1 : ITammMobileLogRawDataV1
    {
        public string LicenseId { get; set; }

        public string WfmId { get; set; }

        public string DeviceId { get; set; }

        public string HandHeldId { get; set; }

        public DateTime Timestamp { get; set; }

        public TammMobilePlatform? Platform { get; set; }

        public string ApplicationVersion { get; set; }

        public HandHeldInfoV1 HandHeldInfo { get; set; }

        public TammMobileLogKind LogKind { get; set; }

        public TammMobileActivityKind ActivityKind { get; set; }

        public TammMobileLogResult Result { get; set; }

        public string OperatorDescription { get; set; }
    }
}
