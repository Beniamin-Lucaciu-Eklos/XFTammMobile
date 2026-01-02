using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings
{
    public class DeviceEvent
    {
        public DeviceEvent(DeviceEventKind kind)
        {
            Kind = kind;
        }

        public string ID { get; set; }
        public DateTime Timestamp { get; set; }
        public string Code { get; set; }
        public DeviceEventRaiseKind RaiseKind { get; set; }
        public DeviceEventKind Kind { get; private set; }
        public object RawData { get; set; }
        public Dictionary<DeviceEventAdditionalInfoKind, Tuple<object, object>> AdditionalData { get; set; }
    }
}
