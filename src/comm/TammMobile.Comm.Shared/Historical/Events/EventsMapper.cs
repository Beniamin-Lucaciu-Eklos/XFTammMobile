using SharedDataStore;
using System.Collections.Generic;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace TammMobile.Comm.Shared.Events
{
    public static class EventsMapper
    {
        public static List<DeviceEvent> SacMeterEventToDeviceEvent(List<MeterEvent> sacEvents, string hesProtocolCode, MdmDeviceEventQueue queue)
        {
            var deviceEvents = new List<DeviceEvent>();

            sacEvents?.Each(x =>
            {
                DeviceEvent deviceEvent = new DeviceEvent
                {
                    Code = x.HexEvento.ParseHexStringAsInt(),
                    Timestamp = x.DataEvento,
                    Info = DeviceEventsMapper.GetInfo(hesProtocolCode, x.HexEvento.ParseHexStringAsInt(), queue)
                };
                deviceEvent.AdditionalData.Add(DeviceEventAdditionalInfoKind.GenericInfo1, x.InfoAggiuntive1);
                deviceEvent.AdditionalData.Add(DeviceEventAdditionalInfoKind.GenericInfo2, x.InfoAggiuntive2);

                deviceEvents.Add(deviceEvent);
            });

            return deviceEvents;
        }
    }
}