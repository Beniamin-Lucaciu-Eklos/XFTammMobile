namespace SACObjects.Abstractions.SharedHelpers
{
    public static class UintHelper
    {
        public static ushort SwapUshort(ushort n)
        {
            return (ushort)((n & 0xff) << 8 | n >> 8 & 0xff);
        }

        public static uint SwapUint(uint n)
        {
            return (n & 0xff) << 24 | (n & 0xff00) << 8 | (n & 0xff0000) >> 8 | (n & 0xff000000) >> 24;
        }

        /// <summary>
        /// Converte una sequenza di byte big endian nel corrispondente valore
        /// </summary>
        /// <param name="b">Byte array contenente i byte da convertire
        /// <param name="off">Indice del byte piu' significativo</param>
        /// <param name="nByte">Numero di byte da convertire (N.B. devono essere contenuti in b</param>
        /// <returns>Valore convertito</returns>
        public static uint ByteArrToUInt(byte[] b, uint off, uint nByte)
        {
            uint i, val = 0;

            for (i = off; i < off + nByte; i++)
            {
                val *= 256;
                val += b[i];
            }
            return val;
        }

        /// <summary>
        ///// Converte una sequenza di byte little endian nel corrispondente valore
        ///// </summary>
        ///// <param name="b">Byte array contenente i byte da convertire
        ///// <param name="off">Indice del byte meno significativo</param>
        ///// <param name="nByte">Numero di byte da convertire (N.B. devono essere contenuti in b</param>
        ///// <returns>Valore convertito</returns>
        //public static uint ByteArrToUIntAndSwap(byte[] b, uint off, uint nByte)
        //{
        //    int i = 0; 
        //    uint val = 0;

        //    for (i = (int)(off + nByte) - 1; i >= off; i--)
        //    {
        //        val *= 256;
        //        val += b[i];
        //    }
        //    return val;
        //}

        //Spostare in un helper di conversione


        /// <summary>
        /// Converte un UInt32 in una sequenza di byte (in formato big endian)
        /// </summary>
        /// <param name="x">Valore da convertire</param>
        /// <returns>Valore convertito</returns>
        public static byte[] UIntToBigEndian(uint x)
        {
            byte[] result = new byte[4];
            result[3] = (byte)x;
            x >>= 8;
            result[2] = (byte)x;
            x >>= 8;
            result[1] = (byte)x;
            x >>= 8;
            result[0] = (byte)x;
            return result;
        }

        /// <summary>
        /// Converte una sequenza di byte big endian nel corrispondente valore
        /// </summary>
        /// <param name="x">Byte array da cui estrarre il valore</param>
        /// <param name="offset">Indice del byte piu' significativo</param>
        /// <returns>Valore convertito</returns>
        public static uint BigEndianToUInt(byte[] x, int offset = 0)
        {
            return (uint)(x[offset] << 24 | x[offset + 1] << 16 | x[offset + 2] << 8 | x[offset + 3]);
        }
    }
}
