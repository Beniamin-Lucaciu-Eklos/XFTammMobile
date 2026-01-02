using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class EventLogbookProfileEntriesForUniTSGatewayAttribute : EventLogbookProfileEntriesForUniTSAttribute
    {
        public EventLogbookProfileEntriesForUniTSGatewayAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 0, 255 }, 7, 8, device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EventLogbookProfileEntriesForUniTSGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
