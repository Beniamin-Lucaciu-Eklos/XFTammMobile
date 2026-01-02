using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public class GeoCoordinate : IEquatable<GeoCoordinate>
    {
        public GeoCoordinate()
        {
        }

        public GeoCoordinate(GeoCoordinate other)
        {
            GetValuesFrom(other);
        }

        public GeoCoordinate(double decimalValue)
        {
            GetValuesFrom(decimalValue);
        }

        public GeoCoordinate(double degrees, double minutes, double seconds)
        {
            GetValuesFrom(degrees, minutes, seconds);
        }

        public void GetValuesFrom(GeoCoordinate other)
        {
            if (other != null)
                GetValuesFrom(other.Degrees, other.Minutes, other.Seconds);
        }

        public void GetValuesFrom(double decimalValue)
        {
            DecimalValue = decimalValue;

            double absoluteValue = Math.Abs(decimalValue);

            short degrees = (short)Math.Floor(absoluteValue);
            if (decimalValue < 0)
                degrees = (short)-degrees;

            Degrees = degrees;
            Minutes = ((int)Math.Floor(60 * absoluteValue)) % 60;
            Seconds = ((int)Math.Floor(60 * 60 * absoluteValue)) % 60;
        }

        public void GetValuesFrom(double degrees, double minutes, double seconds)
        {
            Degrees = degrees;
            Minutes = minutes;
            Seconds = seconds;
            DecimalValue = Math.Abs(Degrees) + (Minutes + (Seconds / 60d)) / 60d;
            DecimalValue = Degrees < 0 ? -DecimalValue : DecimalValue;
        }

        public double DecimalValue { get; protected set; }

        public double Degrees { get; protected set; }

        public double Minutes { get; protected set; }

        public double Seconds { get; protected set; }

        public static bool operator ==(GeoCoordinate a, GeoCoordinate b)
        {
            if (System.Object.ReferenceEquals(a, b))
                return true;

            if (((object)a == null) || ((object)b == null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(GeoCoordinate a, GeoCoordinate b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            GeoCoordinate geoCoordinate = obj as GeoCoordinate;
            if ((object)geoCoordinate == null)
                return false;

            return Equals(geoCoordinate);
        }

        public bool Equals(GeoCoordinate other)
        {
            if ((object)other == null)
                return false;

            return Degrees == other.Degrees
                    && Minutes == other.Minutes
                    && Seconds == other.Seconds;
        }

        public override int GetHashCode()
        {
            int hashCode = Degrees.GetHashCode()
                            ^ Minutes.GetHashCode()
                            ^ Seconds.GetHashCode();

            return hashCode;
        }

        public override string ToString()
        {
            return string.Format("{0}° {1}' {2}''", Degrees, Minutes, Seconds);
        }
    }

    public class GeoPosition : IEquatable<GeoPosition>
    {
        public GeoPosition()
        {
            Latitude = new GeoCoordinate();
            Longitude = new GeoCoordinate();
        }

        public GeoPosition(double latitude, double longitude)
        {
            Latitude = new GeoCoordinate(latitude);
            Longitude = new GeoCoordinate(longitude);
        }

        public GeoPosition(GeoCoordinate latitude, GeoCoordinate longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }

        public GeoPosition(GeoPosition other)
            : this()
        {
            GetValuesFrom(other);
        }

        public void GetValuesFrom(GeoPosition other)
        {
            if (other != null)
            {
                Latitude.GetValuesFrom(other.Latitude);
                Longitude.GetValuesFrom(other.Longitude);
            }
        }

        public GeoCoordinate Latitude { get; set; }

        public GeoCoordinate Longitude { get; set; }

        public static bool operator ==(GeoPosition a, GeoPosition b)
        {
            if (System.Object.ReferenceEquals(a, b))
                return true;

            if (((object)a == null) || ((object)b == null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(GeoPosition a, GeoPosition b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            GeoPosition geoPosition = obj as GeoPosition;
            if ((object)geoPosition == null)
                return false;

            return Equals(geoPosition);
        }

        public bool Equals(GeoPosition other)
        {
            if ((object)other == null)
                return false;

            return Latitude == other.Latitude
                && Longitude == other.Longitude;
        }

        public override int GetHashCode()
        {
            int hashCode = Latitude.GetHashCode()
                            ^ Longitude.GetHashCode();

            return hashCode;
        }

        public override string ToString()
        {
            return string.Format("Lat:{0}, Lon:{1}", Latitude, Longitude);
        }
    }
}
