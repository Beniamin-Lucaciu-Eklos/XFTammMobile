using System.Collections.Generic;

namespace TammMobile.Core.Devices
{
    public class BatteryChangeSettings : Dictionary<DeviceBattery, BatteryInfo>
    {
        public ushort OperationDurationTotalMinutes { get; set; }
    }
}
