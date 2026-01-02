using System;

namespace SlimCryptoLib2.CipherObjects
{
    public class KeyParameter
    {
        private readonly byte[] m_key;

        public KeyParameter(byte[] key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            m_key = (byte[])key.Clone();
        }

        public byte[] GetKey()
        {
            return (byte[])m_key.Clone();
        }

        internal bool FixedTimeEquals(byte[] data)
        {
            return Arrays.FixedTimeEquals(m_key, data);
        }

    }

    public static class Check
    {
        internal static void DataLength(byte[] buf, int off, int len, string message)
        {
            if (off > (buf.Length - len))
                throw new ArgumentException($"Buffer Length Exception {message}");
        }

        internal static void OutputLength(byte[] buf, int off, int len, string message)
        {
            if (off > (buf.Length - len))
                throw new ArgumentException($"Output Length Exception {message}");
        }
    }
}
