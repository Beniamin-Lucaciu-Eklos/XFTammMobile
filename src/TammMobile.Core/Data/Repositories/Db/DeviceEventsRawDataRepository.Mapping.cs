using System.Collections.Generic;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Core.Data
{
    public static class DeviceEventsRawDataRepositoryMappingHelper
    {
        public static IEnumerable<DbDeviceEventRawData> FillDeviceEvents(IEnumerable<DbDeviceEventRawData> items)
        {
            foreach (var item in items)
            {
                item.DeviceEvent = TryGetDeviceEvent(item.Content);
            }

            return items;
        }

        public static DeviceEvent TryGetDeviceEvent(string content)
        {
            var deviceEvent = content.TryDeserializeJson<DeviceEvent>(TrnJsonSettings.Default);
            return deviceEvent;
        }

        public static string TryGetDeviceEventAsJson(DeviceEvent deviceEvent)
        {
            var deviceEventContent = deviceEvent.TrySerializeAsJson(TrnJsonSettings.Default);
            return deviceEventContent;
        }

        public static List<DbDeviceEventRawData> Map(List<DeviceEventSearchResultDescriptor> items, MdmDeviceEventQueue defaultQueue)
        {
            var dbItems = new List<DbDeviceEventRawData>();

            items.ForEach(item => dbItems.Add(Map(item, defaultQueue)));

            return dbItems;
        }

        public static DbDeviceEventRawData Map(DeviceEventSearchResultDescriptor item, MdmDeviceEventQueue defaultQueue)
        {
            return new DbDeviceEventRawData
            {
                Content = TryGetDeviceEventAsJson(item.Event),
                DeviceEvent = item.Event,
                EventQueue = item.Event.Info.Queue ?? defaultQueue,
                ModelKind = item.ModelKind,
                OperatorId = item.OperatorId,
                SearchTimestamp = item.SearchTimestamp,
                SerialNumber = item.SerialNumber,
                SupplyPointCode = item.SupplyPointCode,
                Timestamp = item.Timestamp,
            };
        }
    }
}
