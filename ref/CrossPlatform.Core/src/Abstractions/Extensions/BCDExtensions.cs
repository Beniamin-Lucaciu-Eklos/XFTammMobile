using System;

namespace Terranova.CrossPlatform.Core.Abstractions;

public static class BCDExtensions
{
    public static byte[] NumericStringToBCD(this string numericText)
    {
        byte[] result = new byte[numericText.Length / 2];

        for (int i = 0; i < result.Length; i++)
        {
            result[i] = (byte)((Convert.ToByte(numericText[2 * i]) - 0x30) << 4);
            result[i] |= (byte)(Convert.ToByte(numericText[2 * i + 1]) - 0x30);
        }

        return result;
    }
}
