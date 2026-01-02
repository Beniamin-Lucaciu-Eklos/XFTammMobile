using ProtoBuf;
using System;
using System.Collections.Generic;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class SingleSample
    {
        //Istante di campionamento. Popola la DTV di SingleVariableMeasure
        //Attenzione: deve essere riferito alla TimeZoneInfo in cui si trova il meter (comprensivo dell'eventuale ora legale)
        public DateTime TimeStamp { get; set; } 

        public OutType PhysicalQuantity { get; set; }

        public double? Value { get; set; }

        public override string ToString()
        {
            return $"TimeStamp: {TimeStamp}, PhysicalQuantity: {PhysicalQuantity}, Value {Value}";
        }
    }

    public class SingleSampleComparer : IEqualityComparer<SingleSample>
    {
        public bool Equals(SingleSample x, SingleSample y)
        {
            //Check whether the compared objects reference the same data
            if (Object.ReferenceEquals(x, y))
                return true;

            //Check whether any of the compared objects is null
            if (x is null || y is null)
                return false;

            //Check whether the products' properties are equal          
            if (x.TimeStamp == y.TimeStamp && x.PhysicalQuantity == y.PhysicalQuantity)
            {
                //Attenzione due misure sono considerate uguali se sono dello stesso tipo alla stessa ora, a prescindere dal valore riportato
                return true;
            }
            return false;
        }

        public int GetHashCode(SingleSample obj)
        {
            if (obj is null)
                return 0;                         //Check whether the object is null
            return obj.TimeStamp.GetHashCode() ^ ((int)obj.PhysicalQuantity << 17);
        }
    }
}
