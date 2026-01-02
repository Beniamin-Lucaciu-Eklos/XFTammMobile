using System;

namespace SACObjects.Abstractions.SharedHelpers
{
    public class NibbleHelper
    {
        public static byte[] nibblesToBytesLowNibbleFirst(byte[] source, int nibbleStartIndex, int numbOfNibbles)
        {
            return nibblesToBytes(source, nibbleStartIndex, numbOfNibbles, true);
        }

        public static byte[] nibblesToBytesHighNibbleFirst(byte[] source, int nibbleStartIndex, int numbOfNibbles)
        {
            return nibblesToBytes(source, nibbleStartIndex, numbOfNibbles, false);
        }

        private static byte[] nibblesToBytes(byte[] source, int nibbleStartIndex, int numbOfNibbles, bool lowNibbleFirst)
        {
            if (nibbleStartIndex + numbOfNibbles > source.Length * 2)
                throw new IndexOutOfRangeException("Index over limit of source array");

            int srcByteIndex;
            int dstByteIndex;
            byte[] retVal = new byte[numbOfNibbles];

            for (int nibbleIndex = nibbleStartIndex; nibbleIndex < nibbleStartIndex + numbOfNibbles; nibbleIndex++)
            {
                srcByteIndex = nibbleIndex / 2;
                dstByteIndex = nibbleIndex - nibbleStartIndex;

                if (nibbleIndex % 2 == 0)
                    retVal[dstByteIndex] = lowNibbleFirst ? (byte)(source[srcByteIndex] & 0x0F) : (byte)((source[srcByteIndex] & 0xF0) >> 4);
                else
                    retVal[dstByteIndex] = lowNibbleFirst ? (byte)((source[srcByteIndex] & 0xF0) >> 4) : (byte)(source[srcByteIndex] & 0x0F);
            }
            return retVal;
        }

        public static void leftShift(byte[] source)
        {
            //byte tmp;
            for (int i = 0; i < source.Length - 1; i++)
            {
                source[i] = (byte)(source[i] << 4 | source[i + 1] >> 4);
            }
            source[source.Length - 1] = (byte)(source[source.Length - 1] << 4);
        }

        public static void leftShift(byte[] source, int nibbles)
        {
            //Se shifto a sx per un numero di volte superiore al numero di nibbles svuoto l'array e non serve andare avanti
            int nibbleShift = Math.Min(nibbles, source.Length * 2);
            for (int i = 0; i < nibbleShift; i++)
                leftShift(source);
        }

        public static void swapNibble(byte b)
        {
            b = (byte)(b >> 4 | b << 4);
        }

        public static void swapNibblesInBytes(byte[] source)
        {
            for (int i = 0; i < source.Length; i++)
            {
                source[i] = (byte)(source[i] >> 4 | source[i] << 4);
            }
        }

        public static void swapNibbles(byte[] source)
        {
            Array.Reverse(source);
            for (int i = 0; i < source.Length; i++)
            {
                source[i] = (byte)(source[i] >> 4 | source[i] << 4);
            }
        }
    }
}
