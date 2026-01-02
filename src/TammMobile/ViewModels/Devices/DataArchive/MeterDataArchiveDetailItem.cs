using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.ViewModels.Devices.DataArchive
{
    public class MeterDataArchiveDetailItem
    {
        public string RawDataContentFormatted { get; set; }

        public DateTime Timestamp { get; set; }

        public string TimestampAsString
        {
            get
            {
                string searchTimestamp = Timestamp.AsFormattedDateTimeString();
                return searchTimestamp;
            }
        }

        public DateTime? SentDate { get; set; }

        public bool HasSentDate { get { return SentDate is not null; } }
    }
}
