using SharedDataStore;
using System;
using System.Collections.Generic;

namespace TammMobile.Core.Devices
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

        public int Count { get { return Records is not null ? Records.Count : 0; } }
    }
}
