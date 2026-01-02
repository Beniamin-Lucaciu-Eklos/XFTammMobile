using CommResources = TammMobile.Resources.Comm.Resources;

namespace TammMobile.Core.Devices
{
    public class PM1RSSI : PM1PowerLevel
    {
        private const int NoRSSIValue = 0;
        private const int RSSIEqualOrBelowMinus128dBm = 1;
        private const int RSSIAboveMinus6dBm = 63;

        public PM1RSSI(byte content)
            : base(content)
        {
        }

        protected override int ComputePowerdBm()
        {
            int dBm = -130 + 2 * PowerLevel;
            return dBm;
        }

        public override string ToString()
        {
            switch (PowerLevel)
            {
                case NoRSSIValue:
                    return CommResources.PM1PowerLevelNoRSSI;

                case RSSIEqualOrBelowMinus128dBm:
                    return CommResources.PM1PowerLevelRSSIEqualOrBelowMinus128dBm;

                case RSSIAboveMinus6dBm:
                    return CommResources.PM1PowerLevelRSSIAboveMinus6dBm;

                default:
                    return PowerdBm.ToString();
            }
        }
    }
}
