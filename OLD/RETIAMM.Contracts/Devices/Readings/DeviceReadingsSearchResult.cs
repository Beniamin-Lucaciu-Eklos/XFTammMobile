using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings
{
    public class DeviceReadingsSearchResult
    {
        public DeviceReadingsSearchCriteria SearchCriteria { get; private set; }

        public List<DeviceReading> Readings { get; private set; }

        public DeviceReadingsSearchResult()
        {
            Readings = new List<DeviceReading>();
            SearchCriteria = new DeviceReadingsSearchCriteria();
        }
    }
}
