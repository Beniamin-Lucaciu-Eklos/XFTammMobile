using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public class GeoCoordinate : IEquatable<GeoCoordinate>,
                                    ITrnAcquireService<GeoCoordinate>,
                                    ITrnAcquireService<double, GeoCoordinate>
    {
        public GeoCoordinate()
        {
        }

        public GeoCoordinate(GeoCoordinate other)
        {
            Acquire(other);
        }

        public GeoCoordinate(double decimalValue)
        {
            Acquire(decimalValue);
        }

        public GeoCoordinate(double degrees, double minutes, double seconds)
        {
            Acquire(degrees, minutes, seconds);
        }

        public GeoCoordinate Acquire(GeoCoordinate other)
        {
            if (other is not null && other != this)
                Acquire(other.Degrees, other.Minutes, other.Seconds);

            return this;
        }

        public GeoCoordinate Acquire(double decimalValue)
        {
            DecimalValue = decimalValue;

            double absoluteValue = Math.Abs(decimalValue);

            short degrees = (short)Math.Floor(absoluteValue);
            if (decimalValue < 0)
                degrees = (short)-degrees;

            Degrees = degrees;
            Minutes = ((int)Math.Floor(60 * absoluteValue)) % 60;
            Seconds = ((int)Math.Floor(60 * 60 * absoluteValue)) % 60;

            return this;
        }

        public GeoCoordinate Acquire(double degrees, double minutes, double seconds)
        {
            Degrees = degrees;
            Minutes = minutes;
            Seconds = seconds;
            DecimalValue = Math.Abs(Degrees) + (Minutes + (Seconds / 60d)) / 60d;
            DecimalValue = Degrees < 0 ? -DecimalValue : DecimalValue;

            return this;
        }

        public double DecimalValue { get; protected set; }

        public double Degrees { get; protected set; }

        public double Minutes { get; protected set; }

        public double Seconds { get; protected set; }

        public static bool operator ==(GeoCoordinate a, GeoCoordinate b)
        {
            if (System.Object.ReferenceEquals(a, b))
                return true;

            if (((object)a is null) || ((object)b is null))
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
            if (obj is null)
                return false;

            GeoCoordinate geoCoordinate = obj as GeoCoordinate;
            if ((object)geoCoordinate is null)
                return false;

            return Equals(geoCoordinate);
        }

        public bool Equals(GeoCoordinate other)
        {
            if ((object)other is null)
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

    public class GeoPosition : IEquatable<GeoPosition>, ITrnAcquireService<GeoPosition>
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
            Acquire(other);
        }

        public GeoPosition Acquire(GeoPosition other)
        {
            if (other is not null && other != this)
            {
                Latitude.Acquire(other.Latitude);
                Longitude.Acquire(other.Longitude);
            }

            return this;
        }

        public GeoCoordinate Latitude { get; set; }

        public GeoCoordinate Longitude { get; set; }

        public static bool operator ==(GeoPosition a, GeoPosition b)
        {
            if (System.Object.ReferenceEquals(a, b))
                return true;

            if (((object)a is null) || ((object)b is null))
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
            if (obj is null)
                return false;

            GeoPosition geoPosition = obj as GeoPosition;
            if ((object)geoPosition is null)
                return false;

            return Equals(geoPosition);
        }

        public bool Equals(GeoPosition other)
        {
            if ((object)other is null)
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
