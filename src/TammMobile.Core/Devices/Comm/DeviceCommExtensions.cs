using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm;

namespace TammMobile.Core.Devices.Comm
{
    public static class DeviceCommExtensions
    {
        public static bool IsDeviceTimeoutException(this Exception ex)
        {
            bool isTimeout = ex is TsmFixupException
                                || ex is TimeoutException
                                || ex is TrnTimeoutException;
            return isTimeout;
        }
    }
}
