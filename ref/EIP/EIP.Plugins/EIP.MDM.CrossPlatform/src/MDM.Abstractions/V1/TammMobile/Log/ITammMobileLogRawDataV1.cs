using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log
{
    public interface ITammMobileLogRawDataV1
    {
        string DeviceId { get; set; }

        string HandHeldId { get; set; }

        DateTime Timestamp { get; set; }

        TammMobilePlatform? Platform { get; set; }

        string ApplicationVersion { get; set; }

        HandHeldInfoV1 HandHeldInfo { get; set; }

        TammMobileLogKind LogKind { get; set; }

        TammMobileActivityKind ActivityKind { get; set; }

        TammMobileLogResult Result { get; set; }

        string OperatorDescription { get; set; }

    }
}
