using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings
{
    public class DeviceReadingsSearchCriteria
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }

        public void GetValuesFrom(DeviceReadingsSearchCriteria other)
        {
            From = other.From;
            To = other.To;
        }
    }
}
