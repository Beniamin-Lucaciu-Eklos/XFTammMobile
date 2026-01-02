using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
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

    public static byte SetBit(this byte b, int bitIndex, bool value)
    {
        if (value)
            b |= (byte)(1 << bitIndex);
        else
            b &= (byte)~(1 << bitIndex);

        return b;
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

    public static byte[] Append(this byte[] data, byte[] dataToAppend)
    {
        var ret = new byte[data.Length + dataToAppend.Length];

        Buffer.BlockCopy(data, 0, ret, 0, data.Length);
        Buffer.BlockCopy(dataToAppend, 0, ret, data.Length, dataToAppend.Length);

        return ret;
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

        if (value is not null && value.Length > 0)
            Buffer.BlockCopy(value, 0, content, 0, value.Length);

        return content;
    }

    /// <summary>
    /// Converte una sequenza di byte big endian nel corrispondente valore
    /// </summary>
    /// <param name="bytes">Byte array contenente i byte da convertire</param>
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

    public static string ToASCIIDecodedStringNullIfEmpty(this byte[] data)
    {
        string asciiDecoded = data.ToASCIIDecodedStringEmptyIfNull();
        return !asciiDecoded.IsEmpty() ? asciiDecoded : null;
    }

    public static string ToASCIIDecodedStringEmptyIfNull(this byte[] data)
    {
        string asciiDecoded = data is not null ? ASCIIEncoding.ASCII.GetString(data).RemoveNullTerminator() : string.Empty;
        return asciiDecoded;
    }

    public static string ToASCIIDecodedStringEmptyIfNull(this byte data)
    {
        return new byte[] { data }.ToASCIIDecodedStringEmptyIfNull();
    }

    public static byte[] ToByteArrayWithZerosIfNull(this string value)
    {
        return value.ToByteArrayWithZerosIfNull(!value.IsNullOrWhiteSpace() ? value.Length : 1);
    }

    public static byte[] ToByteArrayWithZerosIfNull(this string value, int length)
    {
        byte[] byValue = !value.IsNullOrWhiteSpace() ? Encoding.ASCII.GetBytes(value).Expand(length) : new byte[length];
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

    public static bool AreEqual(this byte[] a, byte[] b)
    {
        if (a is null || b is null)
            return false;

        if (a.Length != b.Length)
            return false;

        for (int i = 0; i < a.Length; ++i)
        {
            if (a[i] != b[i]) return false;
        }

        return true;
    }
}