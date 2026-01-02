using System;

namespace TammMobile.Core.Devices
{
    public class EnigmaDisco : IEquatable<EnigmaDisco>
    {
        public EnigmaDisco()
        {
        }

        public EnigmaDisco(string measurePointAttribute, string internalShunt, string externalShunt)
        {
            MeasurePointAttribute = measurePointAttribute;
            InternalShunt = internalShunt;
            ExternalShunt = externalShunt;
        }

        public string MeasurePointAttribute { get; set; }
        public string InternalShunt { get; set; }
        public string ExternalShunt { get; set; }

        public static bool operator ==(EnigmaDisco a, EnigmaDisco b)
        {
            if (System.Object.ReferenceEquals(a, b))
                return true;

            if (((object)a is null) || ((object)b is null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(EnigmaDisco a, EnigmaDisco b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is null)
                return false;

            EnigmaDisco disco = obj as EnigmaDisco;
            if ((object)disco is null)
                return false;

            return Equals(disco);
        }

        public bool Equals(EnigmaDisco other)
        {
            if ((object)other is null)
                return false;

            return MeasurePointAttribute == other.MeasurePointAttribute
                    && InternalShunt == other.InternalShunt
                    && ExternalShunt == other.ExternalShunt;
        }

        public override int GetHashCode()
        {
            int hashCode = MeasurePointAttribute.GetHashCode()
                            ^ InternalShunt.GetHashCode()
                            ^ ExternalShunt.GetHashCode();


            return hashCode;
        }

        public override string ToString()
        {
            return string.Format("{0}{1}{2}", MeasurePointAttribute, InternalShunt, ExternalShunt);
        }
    }
}
