using ProtoBuf;
using System;
using System.Collections.Generic;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class MeterReading
    {
        //public byte Channel { get; set; }
        public OutType PhysicalQuantity { get; set; }
        public double? Value { get; set; }
        public ValidityCheck Check { get; set; }
        public byte TariffId { get; set; }
        public DateTime Timestamp { get; set; }   //Attenzione: deve essere riferito alla TimeZoneInfo in cui si trova il meter (comprensivo dell'eventuale ora legale)

        public override string ToString()
        {
            return string.Format("TS: {0}, OT: {1}, CHK: {2}, Value {3}", Timestamp, PhysicalQuantity, Check, Value);
        }
    }

    public class MeterReadingComparer : IEqualityComparer<MeterReading>
    {
        public bool Equals(MeterReading x, MeterReading y)
        {
            if (Object.ReferenceEquals(x, y)) return true;                          //Check whether the compared objects reference the same data
            if (Object.ReferenceEquals(x, null) || Object.ReferenceEquals(y, null)) //Check whether any of the compared objects is null
                return false;
            //Check whether the products' properties are equal          
            if ((x.Timestamp == y.Timestamp && x.PhysicalQuantity == y.PhysicalQuantity && x.TariffId == y.TariffId))
            {
                //Attenzione due misure sono considerate uguali se sono dello stesso tipo alla stessa ora, a prescindere dal valore riportato
                return true;
            }
            return false;
        }

        public int GetHashCode(MeterReading obj)
        {
            if (Object.ReferenceEquals(obj, null))
                return 0;                         //Check whether the object is null
            return obj.Timestamp.GetHashCode() ^ ((int)obj.PhysicalQuantity << 17) ^ ((int)obj.TariffId << 7);
        }
    }
}
