using ProtoBuf;
using System;
using System.Collections.Generic;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class MeterTrace
    {
        public DateTime ReferenceDate { get; set; }
        public DateTime TraceReadingTime { get; set; }
        public bool SummerTime { get; set; }
        public ushort Diag { get; set; }
        public byte Period { get; set; }
        public OutType PhysicalQuantity { get; set; }
        public double[] Values { get; set; }
        public ValidityCheck[] Check { get; set; }
        public byte[] TariffId { get; set; }
        public bool ForceWriting { get; set;}
    }

    public class MeterTraceComparer : IEqualityComparer<MeterTrace>
    {
        public bool Equals(MeterTrace x, MeterTrace y)
        {
            if (Object.ReferenceEquals(x, y)) return true;                          //Check whether the compared objects reference the same data
            if (x is null || y is null) //Check whether any of the compared objects is null
                return false;
            //Check whether the products' properties are equal          
            if ((x.ReferenceDate == y.ReferenceDate && x.PhysicalQuantity == y.PhysicalQuantity && x.TariffId == y.TariffId))
            {
                //Attenzione due misure sono considerate uguali se sono dello stesso tipo alla stessa ora, a prescindere dal valore riportato
                return true;
            }
            return false;
        }

        public int GetHashCode(MeterTrace obj)
        {
            return (obj is null) ? 0 : obj.ReferenceDate.GetHashCode() ^ ((int)obj.PhysicalQuantity << 17);
        }
    }
}
