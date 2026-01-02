using TammMobile.Common.IValue;
using TammMobile.Contracts.Devices;
using TammMobile.Core.Devices;

namespace TammMobile.Common.Devices
{
    public class KVChannelPair : KVPair<PhysicalChannelBaudRate, string>
    {
        public KVChannelPair(PhysicalChannelBaudRate key, string value) : base(key, value) { }
    }
}
