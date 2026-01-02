using System;
using System.Collections.Generic;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Xunit.Runners.UI;

namespace TammMobile.Tests.Droid
{
    public class NfcActivity : RunnerActivity, IDisposable
    {
        protected TimeSpan DefaultOpenTimeout { get; set; }
        protected TimeSpan DefaultCloseTimeout { get; set; }
        protected TimeSpan DefaultTimeout { get; set; }

        public NfcActivity()
            : this(Timeout.InfiniteTimeSpan)
        {
        }

        public NfcActivity(TimeSpan defaultTimeout)
        {
            DefaultTimeout = defaultTimeout;
            DefaultOpenTimeout = TimeSpan.FromMilliseconds(5000);
            DefaultCloseTimeout = TimeSpan.FromMilliseconds(5000);
        }

        protected TrnTimedCancellationTokenSource BuildTimedCancellationTokenSource()
        {
            return BuildTimedCancellationTokenSource(DefaultTimeout);
        }

        protected TrnTimedCancellationTokenSource BuildTimedCancellationTokenSource(TimeSpan timeout)
        {
            return new TrnTimedCancellationTokenSource(timeout);
        }

        public new virtual void Dispose()
        {
        }

        public static byte[] StrToByteArray(string s)
        {
            int len = s.Length;
            byte[] raw = new byte[len];

            for (int idx = 0; idx < len; ++idx)
                raw[idx] = (byte)s[idx];
            return raw;
        }

        private class ByteArrayEC : IEqualityComparer<byte[]>
        {
            public static readonly ByteArrayEC Instance = new ByteArrayEC();

            public bool Equals(byte[] l, byte[] r)
            {
                if (l.Length != r.Length)
                    return false;

                for (int i = 0; i < l.Length; ++i)
                    if (l[i] != r[i])
                        return false;

                return true;
            }

            public int GetHashCode(byte[] src)
            {
                if (src is null)
                    throw new ArgumentNullException(nameof(src));

                int hash = 0;

                foreach (byte b in src)
                {
                    hash ^= (hash >> 29) & 0x07;
                    hash <<= 3;
                    hash ^= b;
                }

                return hash;
            }
        }
    }
}