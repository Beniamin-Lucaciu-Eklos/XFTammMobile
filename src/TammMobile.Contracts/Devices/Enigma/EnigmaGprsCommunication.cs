using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices.Enigma
{
    public class EnigmaGprsCommunication : IEquatable<EnigmaGprsCommunication>
    {
        public string IpAddress { get; set; }

        public string Port { get; set; }

        public NetworkCommunicationProtocols Protocol { get; set; }

        public bool Equals(EnigmaGprsCommunication other)
        {
            if (other == null)
                return false;

            return IpAddress == other.IpAddress
                && Port == other.Port
                && Protocol == other.Protocol;
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            EnigmaGprsCommunication egc = obj as EnigmaGprsCommunication;

            return egc != null ? Equals(egc) : false;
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
            if ((object)item1 == null || (object)item2 == null)
                return object.Equals(item1, item2);

            return item1.Equals(item2);
        }

        public static bool operator !=(EnigmaGprsCommunication item1, EnigmaGprsCommunication item2)
        {
            if (item1 == null || item2 == null)
                return !object.Equals(item1, item2);
            else
                return !(item1.Equals(item2));
        }
    }
}
