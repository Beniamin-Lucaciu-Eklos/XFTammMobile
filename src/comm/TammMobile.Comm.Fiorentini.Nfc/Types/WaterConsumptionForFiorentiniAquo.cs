using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Comm.Fiorentini.Nfc.Types
{
    public class WaterConsumptionForFiorentiniAquo
    {
        public ushort HourlyConsumptionThreshold { get; set; }
        public ushort ZeroConsumptionThreshold { get; set; }
        public ushort ZeroConsumptionDays {  get; set; }
    }
}
