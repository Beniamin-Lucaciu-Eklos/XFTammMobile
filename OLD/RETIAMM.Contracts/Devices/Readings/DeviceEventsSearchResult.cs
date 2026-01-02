using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings
{
    public class DeviceEventsSearchResult
    {
        public DeviceEventsSearchResult()
        {
            SearchCriteria = new DeviceEventsSearchCriteria();
            Events = new List<DeviceEvent>();
        }

        public DeviceEventsSearchCriteria SearchCriteria { get; private set; }

        public List<DeviceEvent> Events { get; private set; }
    }
}
