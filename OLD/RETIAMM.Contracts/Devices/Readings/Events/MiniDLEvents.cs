using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Events
{
    public class MiniDLEvents : MiniDLAlarmsOrEventsBase<MiniDLEvent>
    {
        public MiniDLEvents() : base() { }

        public MiniDLEvents(DateTime downloadTimeStamp)
            : base(downloadTimeStamp)
        { }

        public MiniDLEvents(DateTime downloadTimeStamp, List<MiniDLEvent> records)
            : base(downloadTimeStamp, records)
        {
        }
    }
}
