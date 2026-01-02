using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class EventLogbookEntriesInUseForUniTSGatewayAttribute : EventLogbookEntriesInUseForUniTSAttribute
    {
        public EventLogbookEntriesInUseForUniTSGatewayAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 0, 255 }, 7, 7, device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EventLogbookEntriesInUseForUniTSGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
