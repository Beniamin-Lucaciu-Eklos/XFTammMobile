using System;
using TammMobile.Core.Comm;
using Tsm.Comm;

namespace TammMobile.Comm.IEC21.Layers
{
    public class IEC21Settings : CommLayerSettings
    {
        public const int DefaultRetries = 3;

        public const bool DefaultSendBreakOnDisconnect = true;

        public const int DefaultMetersitBaudRate = 9600;
        public const StopBits DefaultMetersitStopBits = StopBits.One;

        public const int DefaultCeweBaudRate = 9600;
        public const StopBits DefaultCeweStopBits = StopBits.One;
        public const Parity DefaultParity = Parity.Even;

        public const uint DefaultMaxPDU = uint.MaxValue;

        public IEC21Settings()
            : this(DefaultOpenTimeout, DefaultResponseTimeout, DefaultCloseTimeout, DefaultRetries)
        {
        }

        public IEC21Settings(TimeSpan openTimeout, TimeSpan responseTimeout, TimeSpan closeTimeout, int retries)
            : base(openTimeout, responseTimeout, closeTimeout, retries,
                  sendBreakOnDisconnect: DefaultSendBreakOnDisconnect, keepConnectionOpened: false)
        {
            MaxPDU = DefaultMaxPDU;
        }

        public IEC21Settings Acquire(IEC21Settings other)
        {
            if (other is not null && other != this)
            {
                base.Acquire(other);

                MaxPDU = other.MaxPDU;
                Password = other.Password;
                PasswordTypeId = other.PasswordTypeId;
            }

            return this;
        }

        public uint MaxPDU { get; protected set; }

        public string Password { get; set; }

        public char PasswordTypeId { get; set; }

        public bool WithAuthentication { get; set; }
    }
}