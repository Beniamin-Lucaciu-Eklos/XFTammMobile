using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Layers
{
    public class DLMSSettings : CommLayerSettings
    {
        public const int DefaultRetries = 3;
        public const bool DefaultSendBreakOnDisconnect = true;
        public const ushort DefaultMaxPDU = ushort.MaxValue;

        public DLMSSettings()
            : this(Array.Empty<byte>(), DeviceAssociationKind.Public,
            DefaultOpenTimeout, DefaultResponseTimeout, DefaultCloseTimeout,
            DefaultRetries)
        {
        }

        public DLMSSettings(IEnumerable<byte> key, DeviceAssociationKind associationKind,
                            TimeSpan openTimeout, TimeSpan responseTimeout, TimeSpan closeTimeout, int retries)
            : base(openTimeout, responseTimeout, closeTimeout, retries,
                    DefaultSendBreakOnDisconnect, keepConnectionOpened: false)
        {
            Key = new List<byte>(key);

            Hdlc = new HDLCSettings
            {
                AssociationKind = associationKind,
                OpenTimeout = openTimeout,
                ResponseTimeout = responseTimeout,
                CloseTimeout = closeTimeout,
                Retries = retries
            };

            SessionDataQueryOmitted = false;
        }

        public DLMSSettings Acquire(DLMSSettings other)
        {
            if (other is not null && other != this)
            {
                base.Acquire(other);

                Hdlc.Acquire(other.Hdlc);

                Key = new List<byte>(other.Key);

                SessionDataQueryOmitted = other.SessionDataQueryOmitted;
            }

            return this;
        }

        public HDLCSettings Hdlc { get; private set; }

        private List<byte> _key;
        public IEnumerable<byte> Key
        {
            get => _key;
            set
            {
                _key = value?.Count() >= 0 ? new List<byte>(value) : new List<byte>();
            }
        }

        public bool SessionDataQueryOmitted { get; set; }
    }
}