using System;
using TammMobile.Core.Comm;

namespace TammMobile.Comm.Fiorentini.Nfc.Settings
{
    public class FiorentiniNfcSettings : ICommLayerSettings
    {
        public static readonly TimeSpan DefaultOpenTimeout = TimeSpan.FromSeconds(20);

        public static readonly TimeSpan DefaultResponseTimeout = TimeSpan.FromMilliseconds(2500);

        public static readonly TimeSpan DefaultCloseTimeout = TimeSpan.FromSeconds(20);

        public static readonly TimeSpan DefaultAfterWritingDelay = TimeSpan.Zero;

        public static readonly TimeSpan DefaultAfterReadingDelay = TimeSpan.Zero;

        public static readonly int DefaultRetries = 10;

        public int Retries { get; set; }

        public TimeSpan OpenTimeout { get; set; }

        public TimeSpan ResponseTimeout { get; set; }

        public TimeSpan CloseTimeout { get; set; }

        public TimeSpan AfterWritingDelay { get; set; }

        public TimeSpan AfterReadingDelay { get; set; }

        public bool KeepConnectionOpened { get; set; }

        public FiorentiniNfcSettings()
            : this(DefaultRetries,
                  DefaultOpenTimeout,
                  DefaultResponseTimeout,
                  DefaultCloseTimeout,
                  DefaultAfterWritingDelay,
                  DefaultAfterReadingDelay,
                  true)
        {
        }

        public FiorentiniNfcSettings(
            int retries,
            TimeSpan openTimeout,
            TimeSpan responseTimeout,
            TimeSpan closeTimeout,
            TimeSpan afterWritingDelay,
            TimeSpan afterReadingDelay,
            bool keepConnectionOpened)
        {
            Retries = retries;
            OpenTimeout = openTimeout;
            ResponseTimeout = responseTimeout;
            CloseTimeout = closeTimeout;
            AfterWritingDelay = afterWritingDelay;
            AfterReadingDelay = afterReadingDelay;
            KeepConnectionOpened = keepConnectionOpened;
        }
    }
}