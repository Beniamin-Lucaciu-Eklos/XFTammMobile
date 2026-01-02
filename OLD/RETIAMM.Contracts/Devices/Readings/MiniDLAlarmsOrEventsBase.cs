using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings
{
    public abstract class MiniDLAlarmsOrEventsBase<T> where T : MiniDLAlarmOrEventBase
    {
        public List<T> Records { get; set; }
        public DateTime DownloadTimeStamp { get; set; }

        public MiniDLAlarmsOrEventsBase()
            : this(DateTime.Now, new List<T>())
        {
        }

        public MiniDLAlarmsOrEventsBase(DateTime downloadTimeStamp)
            : this(downloadTimeStamp, new List<T>())
        {
        }

        public MiniDLAlarmsOrEventsBase(DateTime downloadTimeStamp, List<T> records)
        {
            DownloadTimeStamp = downloadTimeStamp;
            Records = records;
        }
    }
}