using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications.Content
{
    [ExcludeFromCodeCoverage]
    public class ErpNotificationReachabilityStatusContentV1 : ITrnDto
    {
        public string DeviceSerialNumber { get; set; }
        public string SupplyPointCode { get; set; }
        public string ReachabilityStatusCode { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
