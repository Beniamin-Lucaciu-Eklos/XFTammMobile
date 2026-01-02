using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public enum DeviceOperationResult
    {
        [DBValue("0")]
        Unsuccessful,
        [DBValue("1")]
        Successful,
        [DBValue("2")]
        Unapplicable
    }
}
