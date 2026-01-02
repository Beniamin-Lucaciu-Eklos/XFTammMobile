using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class EventCounterForUniTSGatewayAttribute : NonMetrologicalEventCounterForUniTSAttribute
    {
        public EventCounterForUniTSGatewayAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 96, 15, 2, 255 }, 1, 2, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EventCounterForUniTSGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}