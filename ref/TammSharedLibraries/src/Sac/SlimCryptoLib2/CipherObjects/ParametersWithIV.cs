using System;

namespace SlimCryptoLib2.CipherObjects
{
    public class ParametersWithIV
    {
        private readonly object m_parameters;
        private readonly byte[] m_iv;

        public ParametersWithIV(object parameters, byte[] iv) : this(parameters, iv, 0, iv.Length)
        {
            // NOTE: 'parameters' may be null to imply key re-use
            if (iv == null)
                throw new ArgumentNullException(nameof(iv));

            m_parameters = parameters;
            m_iv = (byte[])iv.Clone();
        }

        public ParametersWithIV(object parameters, byte[] iv, int ivOff, int ivLen)
        {
            // NOTE: 'parameters' may be null to imply key re-use
            if (iv == null)
                throw new ArgumentNullException(nameof(iv));

            m_parameters = parameters;
            m_iv = new byte[ivLen];
            Array.Copy(iv, ivOff, m_iv, 0, ivLen);
        }

        public void CopyIVTo(byte[] buf, int off, int len)
        {
            if (m_iv.Length != len)
                throw new ArgumentOutOfRangeException(nameof(len));

            Array.Copy(m_iv, 0, buf, off, len);
        }

        public byte[] GetIV()
        {
            return (byte[])m_iv.Clone();
        }

        public int IVLength => m_iv.Length;

        public object Parameters => m_parameters;

    }
}
