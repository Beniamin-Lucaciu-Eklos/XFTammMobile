using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Trace
{
    public class DownloadedMeterTrace
    {
        public DownloadedMeterTrace(DateTime downloadTimeStamp, List<MeterTrace> records)
        {
            DownloadTimeStamp = downloadTimeStamp;
            Records = records;
        }

        public List<MeterTrace> Records { get; private set; }

        public DateTime DownloadTimeStamp { get; private set; }

        public int Count { get { return Records != null ? Records.Count : 0; } }
    }
}