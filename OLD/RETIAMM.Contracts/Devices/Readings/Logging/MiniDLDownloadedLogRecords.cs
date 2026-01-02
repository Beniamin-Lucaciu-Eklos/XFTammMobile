using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Logging
{ 
    public class MiniDLDownloadedLogRecords
    {
        public MiniDLDownloadedLogRecords()
        {
        }

        public MiniDLDownloadedLogRecords(DateTime downloadTimeStamp)
            : this(downloadTimeStamp, new List<MiniDLLogRecord>())
        {
        }

        public MiniDLDownloadedLogRecords(DateTime downloadTimeStamp, List<MiniDLLogRecord> records)
        {
            DownloadTimeStamp = downloadTimeStamp;
            Records = records;
        }

        public DateTime DownloadTimeStamp { get; set; }

        public List<MiniDLLogRecord> Records { get; set; }

        public DateTime? LastUploadedDate { get; set; }
    }
}