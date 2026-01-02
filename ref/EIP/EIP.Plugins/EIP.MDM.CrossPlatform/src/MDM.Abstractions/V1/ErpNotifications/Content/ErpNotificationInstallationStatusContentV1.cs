using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications.Content
{
    [ExcludeFromCodeCoverage]
    public class ErpNotificationInstallationStatusContentV1 : ITrnDto
    {
        public string DeviceSerialNumber { get; set; }
        public string SupplyPointCode { get; set; }
        public string InstallationStatusCode { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
