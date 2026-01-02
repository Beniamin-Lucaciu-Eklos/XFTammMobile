using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings
{
    public class DeviceEventsSearchCriteria
    {
        public void GetValuesFrom(DeviceEventsSearchCriteria other)
        {
            From = other.From;
            To = other.To;
        }

        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }
}
