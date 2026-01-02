using System;
using System.Collections.Generic;
using Tsm.Comm;

namespace TammMobile.Comm
{
    public static class CommHelper
    {
        public static string SerializeICommDevice(ICommDevice device)
        {
            IEnumerable<Type> mobileDevices = new Type[] { typeof(TMBleVirtualCommDevice) };

            return Tsm.Tsm.SerializeICommDevice(device, mobileDevices);
        }

        public static ICommDevice TryDeserializeICommDevice(string serializedDevice)
        {
            IEnumerable<Type> mobileDevices = new Type[] { typeof(TMBleVirtualCommDevice) };

            try
            {
                return Tsm.Tsm.DeserializeICommDevice(serializedDevice, mobileDevices);
            }
            catch
            {
                return null;
            }
        }
    }
}
