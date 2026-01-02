using TammMobile.Common.IValue;
using TammMobile.Core.Devices;

namespace TammMobile.Common.Devices
{
    public class KVDeviceStatusPair : KVPair<DeviceStatus, string>
    {
        public KVDeviceStatusPair(DeviceStatus key, string value) : base(key, value) { }
    }
}
