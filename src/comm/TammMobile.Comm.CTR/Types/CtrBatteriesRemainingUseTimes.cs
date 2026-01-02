using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Types
{
    public class CtrBatteriesRemainingUseTimes
    {
        public EstimatedSeconds M1 { get; private set; }
        public EstimatedSeconds M2 { get; private set; }
        public EstimatedSeconds M3 { get; private set; }
        public EstimatedSeconds M4 { get; private set; }

        public CtrBatteriesRemainingUseTimes(double? primary, double? secondary)
            : this(primary, secondary, null, null)
        {
        }

        public CtrBatteriesRemainingUseTimes(double? m1, double? m2, double? m3, double? m4)
        {
            if (m1 != null)
                M1 = new EstimatedSeconds(Convert.ToInt64(m1) * 3600);
            if (m2 != null)
                M2 = new EstimatedSeconds(Convert.ToInt64(m2) * 3600);
            if (m3 != null)
                M3 = new EstimatedSeconds(Convert.ToInt64(m3) * 3600);
            if (m4 != null)
                M4 = new EstimatedSeconds(Convert.ToInt64(m4) * 3600);
        }
    }
}
