using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public enum DeviceOperationActionType
    {
        Unknown,
        Read,
        Write,
        Action,
        ImageTransfer,
        PreProtected,
        ReadWithAccessParameters,
    }
}
