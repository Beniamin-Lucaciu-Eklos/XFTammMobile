using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Events
{
    public class CtrDownloadedMeterEvents
    {
        public CtrDownloadedMeterEvents(DateTime downloadTimeStamp, List<MeterEvent> records)
        {
            DownloadTimeStamp = downloadTimeStamp;
            Records = records;
        }

        public List<MeterEvent> Records { get; private set; }

        public DateTime DownloadTimeStamp { get; private set; }

        public int Count { get { return Records != null ? Records.Count : 0; } }
    }
}