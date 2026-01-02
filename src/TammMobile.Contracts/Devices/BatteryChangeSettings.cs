using System.Collections.Generic;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices
{
    public class BatteryChangeSettings : Dictionary<DeviceBattery, BatteryInfo>
    {
        public ushort OperationDurationTotalMinutes { get; set; }
    }
}
