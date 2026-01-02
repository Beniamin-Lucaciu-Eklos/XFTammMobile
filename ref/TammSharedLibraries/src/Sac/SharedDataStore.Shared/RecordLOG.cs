using System;
using System.Collections.Generic;

namespace SharedDataStore
{
    public class RecordLOG : IEquatable<RecordLOG>
    {
        // public int Channel { get; set; }
        public DateTime Timestamp { get; set; }   //Attenzione: deve essere riferito alla TimeZoneInfo in cui si trova il meter (comprensivo dell'eventuale ora legale)
        public List<RecordMeasure> Measure { get; set; }
        
        public RecordLOG()
        {
            Measure = new List<RecordMeasure>();
        }

        public bool Equals(RecordLOG other)
        {
            return Timestamp == other.Timestamp;
        }
    }

    public class RecordLogEqualityComparer : IEqualityComparer<RecordLOG>
    {
        public bool Equals(RecordLOG x, RecordLOG y)
        {
            return (x.Timestamp == y.Timestamp);
        }

        public int GetHashCode(RecordLOG obj)
        {
            //rl.Timestamp.Ticks.GetHashCode();
            uint hCode = (uint)obj.Timestamp.Ticks;
            return hCode.GetHashCode();
        }
    }

    public class RecordMeasure
    {
        public OutType Grandezza { get; set; }
        public double? Valore { get; set; }     //Un valore null implica l'assenza del dato dal log
    }
}
