using System;
using System.Collections.Generic;

namespace SharedDataStore
{
    public class MeasureDescriptor : IEqualityComparer<MeasureDescriptor>, IEquatable<MeasureDescriptor>
    {
        public DateTime Timestamp_R { get; set; }
        public DateTime FirstTimeRead { get; set; } //Data e ora della prima volta che la misura è stata letta, determina il TTL su Redis
        public OutType Grandezza { get; set; }
        public double Valore { get; set; }          //Per tranquillità potrei usare un 'decimal' invece di un 'double': conterrebbe con esattezza gli interi a 64 bit
        public ValidityCheck Check { get; set; }
        public int Fascia { get; set; }             //Inserita il 12/12/2017 per gli elettrici

        public MeasureDescriptor() { }
        public MeasureDescriptor(DateTime timestamp, OutType grandezza, double value, ValidityCheck validity, DateTime comStartTime)
        {
            Timestamp_R = timestamp;
            FirstTimeRead = comStartTime;
            Grandezza = grandezza;
            Valore = value;
            Check = validity;
        }

        public string Dump()
        {
            return $"Timestamp_R ={Timestamp_R}, PhysicalQuantity ={Grandezza}, Valore ={Valore}, Check ={Check}";
        }

        #region Interfaccia IEqualityComparer

        public bool Equals(MeasureDescriptor b1, MeasureDescriptor b2)
        {
            //Check whether the compared object is null.
            if (b1 == null || b2 == null) return false;
            //Check whether the compared object references the same data.
            if (Object.ReferenceEquals(b1, b2)) return true;
            //Check whether the products' properties are equal.
            return (b1.Timestamp_R == b2.Timestamp_R &&
                    b1.Grandezza == b2.Grandezza &&
                    b1.Fascia == b2.Fascia);
        }

        public int GetHashCode(MeasureDescriptor bx)
        {
            DateTime hhCode = bx.Timestamp_R + TimeSpan.FromDays(1000 + (int)bx.Grandezza) + TimeSpan.FromDays(2000 + bx.Fascia);
            return hhCode.GetHashCode();
        }

        #endregion

        #region Interfaccia IEquatable

        public bool Equals(MeasureDescriptor other)
        {
            //Check whether the compared object is null.
            if (Object.ReferenceEquals(other, null)) return false;
            //Check whether the compared object references the same data.
            if (Object.ReferenceEquals(this, other)) return true;
            //Check whether the products' properties are equal.
            return Equals(this, other);
        }

        public override int GetHashCode()
        {
            return GetHashCode(this);
        }

        public override bool Equals(object obj)
        {
            MeasureDescriptor md = obj as MeasureDescriptor;
            if (md != null)
            {
                return Equals(md);
            }
            else
            {
                return false;
            }
        }

        #endregion
    }
}
