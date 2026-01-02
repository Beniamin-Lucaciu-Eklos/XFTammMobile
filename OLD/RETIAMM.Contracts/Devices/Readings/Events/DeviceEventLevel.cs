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
        LEVEL_INFO,
        [DBValue("W")]
        LEVEL_WARNING,
        [DBValue("E")]
        LEVEL_ERROR
    }
}
