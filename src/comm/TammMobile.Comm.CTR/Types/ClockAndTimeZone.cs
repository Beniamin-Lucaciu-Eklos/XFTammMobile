using SharedDataStore;
using TammMobile.Core;

namespace TammMobile.Comm.Ctr.Types
{
    public class ClockAndTimeZone
    {
        public ClockAndTimeZone()
        {
            Clock = new ClockValue();
        }

        public ClockValue Clock { get; set; }
        public KnownTimeZoneValue? TimeZone { get; set; }
    }
}
