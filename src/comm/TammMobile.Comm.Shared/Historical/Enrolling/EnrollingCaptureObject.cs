using System;

namespace TammMobile.Comm.Shared.Historical.Enrolling
{
    public abstract class EnrollingCaptureObject : CaptureObject
    {
        public EnrollingCaptureObject()
        {
        }

        public DateTime FirstDetectedUnixTime { get; protected set; }
        public DateTime LastDetectedUnixTime { get; protected set; }
        public string PeerLdn { get; protected set; }
    }
}
