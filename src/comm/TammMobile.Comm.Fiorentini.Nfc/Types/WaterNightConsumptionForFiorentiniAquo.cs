using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Comm.Fiorentini.Nfc.Types
{
    public class WaterNightConsumptionForFiorentiniAquo
    {
        public byte Threshold { get; set; }
        public byte StartHour { get; set; }
        public byte EndHour { get; set; }
        public byte RemainingDaysOfLimitation { get; set; }
    }
}
