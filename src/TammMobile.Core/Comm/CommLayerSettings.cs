using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Comm
{
    public abstract class CommLayerSettings : ICommLayerSettings, ITrnAcquireService<CommLayerSettings>
    {
        public static readonly TimeSpan DefaultOpenTimeout = TimeSpan.FromMilliseconds(8000);
        public static readonly TimeSpan DefaultResponseTimeout = TimeSpan.FromMilliseconds(15000);
        public static readonly TimeSpan DefaultLongOperationResponseTimeout = TimeSpan.FromMilliseconds(30000);
        public static readonly TimeSpan DefaultCloseTimeout = TimeSpan.FromMilliseconds(8000);

        public CommLayerSettings(TimeSpan openTimeout, TimeSpan responseTimeout, TimeSpan closeTimeout, int retries,
                                    bool sendBreakOnDisconnect, bool keepConnectionOpened)
        {
            OpenTimeout = openTimeout;
            ResponseTimeout = responseTimeout;
            CloseTimeout = closeTimeout;
            Retries = retries;
            SendBreakOnDisconnect = sendBreakOnDisconnect;
            KeepConnectionOpened = keepConnectionOpened;
        }

        public TimeSpan OpenTimeout { get; set; }

        public TimeSpan ResponseTimeout { get; set; }

        public TimeSpan CloseTimeout { get; set; }

        public int Retries { get; set; }

        public bool SendBreakOnDisconnect { get; set; }

        public bool KeepConnectionOpened { get; set; }

        public CommLayerSettings Acquire(CommLayerSettings other)
        {
            if (other is not null && other != this)
            {
                OpenTimeout = other.OpenTimeout;
                ResponseTimeout = other.ResponseTimeout;
                CloseTimeout = other.CloseTimeout;
                Retries = other.Retries;
                SendBreakOnDisconnect = other.SendBreakOnDisconnect;
                KeepConnectionOpened = other.KeepConnectionOpened;
            }

            return this;
        }
    }
}