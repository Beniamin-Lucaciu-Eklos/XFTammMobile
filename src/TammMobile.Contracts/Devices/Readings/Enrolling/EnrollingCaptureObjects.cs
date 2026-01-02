using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Enrolling
{
    public abstract class EnrollingCaptureObjects : CaptureObjects
    {
        public EnrollingCaptureObjects()
        {
        }

        public EnrollingCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }

        public DateTime FirstDetectedUnixTime { get; protected set; }
        public DateTime LastDetectedUnixTime { get; protected set; }
        public string PeerLdn { get; protected set; }

        //public List<PM1RSSIStatistics> RssiStatistics { get; protected set; }
    }
}