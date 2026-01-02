using System;
using System.Collections.Generic;
using System.Linq;

namespace SACObjects.Abstractions.SharedHelpers
{
    public static class ByteArrayHelper
    {
        /// <summary>
        /// Ricerca la sequenza di bytes "sequence" all'interno dell'array sourceArray
        /// </summary>
        /// <param name="sourceArray">Array all'interno del quale si ricerca la sequenza</param>
        /// <param name="sequence">Sequenza di bytes da ricercare</param>
        /// <returns>Indice della prima occorrenza della sequenza. -1 se la sequenza non è presente</returns>
        public static int FirstIndexOf(byte[] sourceArray, byte[] sequence, int startIndex = 0)
        {
            if (sourceArray == null || sequence == null || sequence.Length > sourceArray.Length)
                return -1;

            int maxSearchIndex = sourceArray.Length - sequence.Length + 1;

            if (startIndex < 0 || startIndex > maxSearchIndex)
                return -1;

            for (int i = startIndex; i < maxSearchIndex; i++)
            {
                if (sourceArray[i] != sequence[0])
                    continue;

                if (CheckSequence(sourceArray, sequence, i))
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Ritorna l'array di partenza, tagliando gli ultimi x elementi indicati
        /// </summary>
        /// <param name="byteArray">Array da tagliare</param>
        /// <param name="toRemove">Numero di elementi da tagliare</param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static byte[] RemoveLastBytes(byte[] byteArray, int toRemove)
        {
            if (toRemove < 0 || toRemove > byteArray.Length)
                throw new ArgumentOutOfRangeException(nameof(toRemove), "'toRemove' must be non-negative and less than or equal to the length of the byte array.");

            byte[] resultArray = new byte[byteArray.Length - toRemove];
            Array.Copy(byteArray, resultArray, byteArray.Length - toRemove);
            return resultArray;
        }

        private static bool CheckSequence(byte[] sourceArray, byte[] sequence, int i)
        {
            for (int j = 0; j < sequence.Length; j++)
            {
                if (sequence[j] != sourceArray[i + j])
                    return false;
            }
            return true;
        }


        public static List<byte[]> SplitByteArray(byte[] byteArray, byte separator)
        {
            List<byte[]> segments = new List<byte[]>();
            int start = 0;

            for (int i = 0; i < byteArray.Length; i++)
            {
                if (byteArray[i] == separator)
                {
                    int length = i - start;
                    if (length > 0)
                    {
                        byte[] segment = new byte[length];
                        Array.Copy(byteArray, start, segment, 0, length);
                        segments.Add(segment);
                    }
                    start = i + 1;
                }
            }

            // Aggiungi l'ultimo segmento se ce n'è uno
            if (start < byteArray.Length)
            {
                int length = byteArray.Length - start;
                byte[] segment = new byte[length];
                Array.Copy(byteArray, start, segment, 0, length);
                segments.Add(segment);
            }

            return segments;
        }

        public static byte[] HeadInsert(byte x, byte[] byteArray)
        {
            return new byte[] { x }.Concat(byteArray).ToArray();
        }

        public static (byte, byte[]) HeadCut(byte[] byteArray)
        {
            return (byteArray[0], byteArray.Skip(1).ToArray());
        }
    }
}
