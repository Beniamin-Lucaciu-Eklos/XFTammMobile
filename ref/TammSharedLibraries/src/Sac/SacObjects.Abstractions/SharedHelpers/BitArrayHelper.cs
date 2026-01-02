using System.Collections;
using System.Text;

namespace SACObjects.Abstractions.SharedHelpers
{
    public static class BitArrayHelper
    {
        public static byte[] BitArrayToByteArray(BitArray bitArray)
        {
            if (bitArray == null)
                return null;

            if (bitArray.Length == 0)
                return new byte[0];

            int biaLength = bitArray.Length;
            //Istruzioni equivlenti dalla meno performante alla più performante:
            //int baLength = Math.Ceiling(biaLength / 8.0);
            //int baLength = biaLength / 8 + (biaLength % 8 > 0 ? 1 : 0);
            //int baLength = (biaLength + 7) / 8;
            int baLength = (biaLength + 7) >> 3;

            byte[] result = new byte[baLength];

            int byteIndex = 0;
            int bitIndexInByte = 0;
            byte mask = 0x0001;
            for (int i = 0; i < biaLength; i++)
            {
                if (bitArray[i])
                    result[byteIndex] = (byte)(result[byteIndex] | mask << bitIndexInByte);

                bitIndexInByte++;
                if ((i + 1) % 8 == 0)
                {
                    byteIndex++;
                    bitIndexInByte = 0;
                }
            }
            return result;
        }

        public static string BitArrayToString(BitArray bitArray)
        {
            StringBuilder sb = new StringBuilder();
            foreach (bool bit in bitArray)
                sb.Append(bit ? "1" : "0");
            return sb.ToString();
        }

        /// <summary>
        /// Converte una stringa di 0 e 1 in un BitArray
        /// </summary>
        public static BitArray StringToBitArray(string bitString)
        {
            bool[] Bits = new bool[bitString.Length];
            for (int i = 0; i < bitString.Length; i++)
            {
                if (bitString[i] != '0' && bitString[i] != '1')
                    return new BitArray(0);
                Bits[i] = bitString[i] == '1';
            }
            return new BitArray(Bits);
        }
    }
}
