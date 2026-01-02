using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace TammMobile.Common.Extensions
{
    public static class ByteExtensions
    {
        public static void SetBits(this byte b, byte bitMask, bool value)
        {
            b &= (byte)~bitMask;
            if (value)
                b |= bitMask;
            else
                b &= (byte)~bitMask;
        }

        public static bool GetBit(this uint value, int bit)
        {
            return (value & (1 << bit - 1)) != 0;
        }

        public static bool GetBit(this byte value, int bit)
        {
            return (value & (1 << bit - 1)) != 0;
        }

        public static short GetInt16(this byte[] data, int index)
        {
            short value = (short)(BitConverter.ToInt16(Swap(data, index, 2), 0) & 0xFFFF);
            return value;
        }

        public static ushort GetUInt16(this byte[] data, int index)
        {
            ushort value = (ushort)(BitConverter.ToUInt16(Swap(data, index, 2), 0) & 0xFFFF);
            return value;
        }

        public static List<byte> Append(this List<byte> data, ushort value)
        {
            data.AddRange(Swap(BitConverter.GetBytes(value), 0, 2));
            return data;
        }

        public static List<byte> Append(this List<byte> data, short value)
        {
            data.AddRange(Swap(BitConverter.GetBytes(value), 0, 2));
            return data;
        }

        /// <summary>
        /// Converte una sequenza di byte big endian nel corrispondente valore
        /// </summary>
        /// <param name="bytes">Byte array contenente i byte da convertire
        /// <param name="offset">Indice del byte piu' significativo</param>
        /// <param name="count">Numero di byte da convertire</param>
        /// <returns>Valore convertito</returns>
        public static uint BigEndianToUInt(this byte[] bytes, uint offset, uint count)
        {
            uint i, val = 0;

            for (i = offset; i < offset + count; i++)
            {
                val *= 256;
                val += bytes[i];
            }
            return val;
        }


        public static byte[] ReadBigEndian(this Stream s, int size)
        {
            byte[] buffer = new byte[size];

            s.Read(buffer, 0, size);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(buffer);

            return buffer;
        }

        public static void WriteBigEndian(this Stream s, byte[] data)
        {
            byte[] buffer = new byte[data.Length];

            Array.Copy(data, buffer, data.Length);

            if (BitConverter.IsLittleEndian)
                Array.Reverse(buffer);

            s.Write(buffer, 0, buffer.Length);
        }

        public static byte[] Swap(this byte[] data)
        {
            return data.Swap(0, data.Length);
        }

        public static byte[] Swap(this byte[] data, int index, int count)
        {
            byte[] buff = new byte[count];
            Array.Copy(data, index, buff, 0, count);
            Array.Reverse(buff);
            return buff;
        }

        public static byte[] Swap(this List<byte> data, int index, int count)
        {
            return Swap(data.ToArray(), index, count);
        }

        public static byte[] Expand(this byte[] value, int totalLength)
        {
            byte[] content = new byte[totalLength];

            if (value != null && value.Length > 0)
                Buffer.BlockCopy(value, 0, content, 0, value.Length);

            return content;
        }

        public static byte[] HexStringToByteArray(this string hex)
        {
            if (hex != null)
                return Enumerable.Range(0, hex.Length)
                                 .Where(x => x % 2 == 0)
                                 .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                                 .ToArray();
            else
                return new byte[] { };
        }

        public static string ToHexString(this byte[] data)
        {
            StringBuilder sbHex = new StringBuilder();

            foreach (byte b in data)
                sbHex.Append(b.ToString("x2"));

            return sbHex.ToString();
        }

        public static string ToHexString(this byte data)
        {
            StringBuilder sbHex = new StringBuilder();
            sbHex.Append(data.ToString("x2"));
            return sbHex.ToString();
        }

        public static string ToASCIIDecodedStringNullIfEmpty(this byte[] data)
        {
            string asciiDecoded = data.ToASCIIDecodedStringEmptyIfNull();
            return !asciiDecoded.IsEmpty() ? asciiDecoded : null;
        }

        public static string ToASCIIDecodedStringEmptyIfNull(this byte[] data)
        {
            string asciiDecoded = data != null ? ASCIIEncoding.ASCII.GetString(data).RemoveNullTerminator() : string.Empty;
            return asciiDecoded;
        }

        public static string ToASCIIDecodedStringEmptyIfNull(this byte data)
        {
            return new byte[] { data }.ToASCIIDecodedStringEmptyIfNull();
        }

        public static byte[] ToByteArrayWithZerosIfNull(this string value)
        {
            return value.ToByteArrayWithZerosIfNull(!value.IsNullOrEmpty() ? value.Length : 1);
        }

        public static byte[] ToByteArrayWithZerosIfNull(this string value, int length)
        {
            byte[] byValue = !value.IsNullOrEmpty() ? Encoding.ASCII.GetBytes(value).Expand(length) : new byte[length];
            return byValue;
        }

        public static byte? TryParseAsByte(this short value)
        {
            try
            {
                return Convert.ToByte(value);
            }
            catch
            {
                return null;
            }
        }

        public static byte[] ToTwoBigEndianBytes(this double value)
        {
            ushort usValue = (ushort)(short)value;
            byte[] byValues = new byte[] { (byte)(usValue & 0xFF), (byte)(usValue >> 8) };

            if (BitConverter.IsLittleEndian)
                Array.Reverse(byValues);

            return byValues;
        }
    }
}
