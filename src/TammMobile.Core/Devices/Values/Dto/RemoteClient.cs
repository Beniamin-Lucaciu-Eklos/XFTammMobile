using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public class RemoteClient : ITrnAcquireService<RemoteClient>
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

        public RemoteClient Acquire(RemoteClient other)
        {
            if (other is not null && other != this)
            {
                Type = other.Type;
                IPAddress = other.IPAddress;
                Port = other.Port;
                Telephone = other.Telephone;
            }

            return this;
        }

        public CommunicationType Type { get; set; }
        public string IPAddress { get; set; }
        public string Port { get; set; }
        public string Telephone { get; set; }

        public static bool operator ==(RemoteClient a, RemoteClient b)
        {
            if (System.Object.ReferenceEquals(a, b))
                return true;

            if (((object)a is null) || ((object)b is null))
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
            if (obj is null)
                return false;

            RemoteClient cr = obj as RemoteClient;
            if ((object)cr is null)
                return false;

            return Equals(cr);
        }

        public bool Equals(RemoteClient cr)
        {
            if ((object)cr is null)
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