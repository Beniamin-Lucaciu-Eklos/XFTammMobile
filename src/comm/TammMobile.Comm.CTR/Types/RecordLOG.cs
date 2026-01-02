using System;
using System.Collections.Generic;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Types
{
    public class RecordLOG
    {
        public int Channel { get; set; }
        public DateTime Timestamp { get; set; }   //Attenzione: deve essere riferito alla TimeZoneInfo in cui si trova il meter (comprensivo dell'eventuale ora legale)
        public List<RecordMeasure> Measure { get; set; }
        public RecordLOG()
        {
            Measure = new List<RecordMeasure>();
        }
    }
    public class RecordMeasure
    {
        public OutType Grandezza { get; set; }
        public double? Valore { get; set; }     //Un valore null implica l'assenza del dato dal log
    }
}
