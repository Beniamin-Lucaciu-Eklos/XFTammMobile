using System;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public static class UintHelper
    {

        public static ushort SwapUshort(ushort n)
        {
            return (ushort)(((n & 0xff) << 8) | ((n >> 8) & 0xff));
        }

        public static uint SwapUint(uint n)
        {
            return (uint)(((n & 0xff) << 24) | ((n & 0xff00) << 8) | ((n & 0xff0000) >> 8) | ((n & 0xff000000) >> 24));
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

        public static byte[] SwapBytes(byte[] bytes)
        {
            byte[] swapped = new byte[bytes.Length];
            for (int i = 0; i < bytes.Length; i++)
            {
                swapped[i] = bytes[bytes.Length - 1 - i];
            }
            return swapped;
        }
    }
}
