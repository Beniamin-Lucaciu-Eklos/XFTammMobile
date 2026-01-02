using System;

namespace TammMobile.Core.Devices
{
    public class EnigmaGprsCommunication : IEquatable<EnigmaGprsCommunication>
    {
        public string IpAddress { get; set; }

        public string Port { get; set; }

        public NetworkCommunicationProtocols Protocol { get; set; }

        public bool Equals(EnigmaGprsCommunication other)
        {
            if (other is null)
                return false;

            return IpAddress == other.IpAddress
                && Port == other.Port
                && Protocol == other.Protocol;
        }

        public override bool Equals(object obj)
        {
            if (obj is null)
                return false;

            EnigmaGprsCommunication egc = obj as EnigmaGprsCommunication;

            return egc is not null ? Equals(egc) : false;
        }

        public override int GetHashCode()
        {
            int hashCode = 0;

            if (!string.IsNullOrEmpty(IpAddress))
                hashCode ^= IpAddress.GetHashCode();

            if (!string.IsNullOrEmpty(Port))
                hashCode ^= Port.GetHashCode();

            hashCode ^= Protocol.GetHashCode();

            return hashCode;
        }

        public static bool operator ==(EnigmaGprsCommunication item1, EnigmaGprsCommunication item2)
        {
            if ((object)item1 is null || (object)item2 is null)
                return object.Equals(item1, item2);

            return item1.Equals(item2);
        }

        public static bool operator !=(EnigmaGprsCommunication item1, EnigmaGprsCommunication item2)
        {
            if (item1 is null || item2 is null)
                return !object.Equals(item1, item2);
            else
                return !(item1.Equals(item2));
        }
    }
}
