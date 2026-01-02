using System;
using System.Collections.Generic;
using TammMobile.Core.Comm;

namespace TammMobile.Comm.Enel.SMPR
{
    public class SMPRSettings : CommLayerSettings
    {
        public const int DefaultRetries = 3;
        public const bool DefaultSendBreakOnDisconnect = true;

        public SMPRSettings()
            : this(Array.Empty<byte>(), DefaultOpenTimeout, DefaultResponseTimeout, DefaultCloseTimeout, DefaultRetries)
        {
        }

        public SMPRSettings(IEnumerable<byte> key, TimeSpan openTimeout, TimeSpan responseTimeout, TimeSpan closeTimeout, int retries)
            : base(openTimeout, responseTimeout, closeTimeout, retries,
                    DefaultSendBreakOnDisconnect, keepConnectionOpened: false)
        {
            Key = new List<byte>(key);
        }

        public SMPRSettings Acquire(SMPRSettings other)
        {
            if (other is not null && other != this)
            {
                base.Acquire(other);

                Key = new List<byte>(other.Key);
            }

            return this;
        }

        private List<byte> _key;
        public IEnumerable<byte> Key { get => _key; set { _key = new List<byte>(value); } }
    }
}
