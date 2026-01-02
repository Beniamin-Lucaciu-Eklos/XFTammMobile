using System.Collections.Generic;
using TammMobile.Core.Devices.Values.Historical;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace TammMobile.Core.Devices
{
    public class DeviceEvent : DeviceHistorical
    {
        public DeviceEvent()
        {
            Info = new DeviceEventInfoV1();
            AdditionalData = new Dictionary<DeviceEventAdditionalInfoKind, object>();
        }

        public int Code { get; set; }

        public DeviceEventInfoV1 Info { get; set; }

        public Dictionary<DeviceEventAdditionalInfoKind, object> AdditionalData { get; set; }
    }
}
