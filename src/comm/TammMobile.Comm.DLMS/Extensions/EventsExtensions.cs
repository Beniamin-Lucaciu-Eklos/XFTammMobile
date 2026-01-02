using System.Collections.Generic;
using TammMobile.Comm.Shared.Events;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace TammMobile.Comm.Dlms
{
    public static class EventsExtensions
    {
        public static List<DeviceEvent> Map(this IEnumerable<EventCaptureObject> captureObjects, string hesProtocolCode, MdmDeviceEventQueue queue)
        {
            var events = new List<DeviceEvent>();

            if (captureObjects is not null)
            {
                foreach (var captureObject in captureObjects)
                {
                    var deviceEvent = new DeviceEvent()
                    {
                        Code = captureObject.EventCode,
                        Info = DeviceEventsMapper.GetInfo(hesProtocolCode, captureObject.EventCode, queue),
                        Timestamp = captureObject.LocalDateTime,
                    };

                    deviceEvent.Info.ProgressiveValue = captureObject.EventCounter;

                    events.Add(deviceEvent);
                }
            }

            return events;
        }
    }
}
