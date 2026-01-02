using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public class BatteryChangeSettings : Dictionary<Batteries, BatteryInfo>
    {
        public ushort OperationDurationTotalMinutes { get; set; }
    }
}
