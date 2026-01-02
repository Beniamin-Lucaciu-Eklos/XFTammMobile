using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Events
{
    public enum DeviceEventLevel
    {
        [DBValue("I")]
        LevelInfo,
        [DBValue("W")]
        LevelWarning,
        [DBValue("E")]
        LevelError
    }
}
