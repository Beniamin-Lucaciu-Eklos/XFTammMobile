using System;

namespace TammMobile.Core.Devices.Values.Historical.Enrolling
{
    public class DeviceDetection : DeviceHistorical
    {
        public DeviceDetection() { }

        public DateTime FirstDetectedUnixTime { get; set; }
        public DateTime LastDetectedUnixTime { get; set; }
        public string PeerLdn { get; set; }
    }
}
