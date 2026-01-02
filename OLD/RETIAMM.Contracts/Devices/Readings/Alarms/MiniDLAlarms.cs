using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Alarms
{
    public class MiniDLAlarms : MiniDLAlarmsOrEventsBase<MiniDLAlarm>
    {
        public MiniDLAlarms(DateTime downloadTimeStamp, List<MiniDLAlarm> records)
            : base(downloadTimeStamp, records)
        {
        }
    }
}