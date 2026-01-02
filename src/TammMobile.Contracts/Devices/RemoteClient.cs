using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices
{
    public class RemoteClient
    {
        public RemoteClient()
            : this(CommunicationType.None, null, null, null)
        {
        }

        public RemoteClient(string ip, string port)
            : this(CommunicationType.GPRS, ip, port, null)
        {
        }

        public RemoteClient(string telephone)
            : this(CommunicationType.GSM, null, null, telephone)
        {
        }

        private RemoteClient(CommunicationType type, string ip, string port, string telephone)
        {
            Type = type;
            IPAddress = ip;
            Port = port;
            Telephone = telephone;
        }

        public void GetValuesFrom(RemoteClient other)
        {
            if (other != null)
            {
                Type = other.Type;
                IPAddress = other.IPAddress;
                Port = other.Port;
                Telephone = other.Telephone;
            }
        }

        public CommunicationType Type { get; set; }
        public string IPAddress { get; set; }
        public string Port { get; set; }
        public string Telephone { get; set; }

        public static bool operator ==(RemoteClient a, RemoteClient b)
        {
            if (System.Object.ReferenceEquals(a, b))
                return true;

            if (((object)a == null) || ((object)b == null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(RemoteClient a, RemoteClient b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            RemoteClient cr = obj as RemoteClient;
            if ((object)cr == null)
                return false;

            return Equals(cr);
        }

        public bool Equals(RemoteClient cr)
        {
            if ((object)cr == null)
                return false;

            return Type == cr.Type
                    && IPAddress == cr.IPAddress
                    && Port == cr.Port
                    && Telephone == cr.Telephone;
        }

        public override int GetHashCode()
        {
            return Type.GetHashCode()
                    ^ IPAddress.GetHashCode()
                    ^ Port.GetHashCode()
                    ^ Telephone.GetHashCode();
        }

        public override string ToString()
        {
            return string.Format("{0}, {1}, {2}, {3}", Type, IPAddress, Port, Telephone);
        }
    }
}