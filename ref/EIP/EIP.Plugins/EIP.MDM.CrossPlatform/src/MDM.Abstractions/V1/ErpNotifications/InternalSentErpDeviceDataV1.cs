using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications
{
    [ExcludeFromCodeCoverage]
    public class InternalSentErpDeviceDataV1
    {
        public InternalDeviceRawDataToExportV1 DeviceData { get; set; }
        public string RequestSent { get; set; }
        public DateTime? SendDate { get; set; }
        public string OutcomeReceived { get; set; }
    }
}
