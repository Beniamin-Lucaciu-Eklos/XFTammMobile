using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class StringExtensions
{
    public static bool Contains(this string originalString, string value, StringComparison comparisonMode)
    {
        return (originalString.IndexOf(value, comparisonMode) != -1);
    }

    public static bool SafeEqualsIgnoreCase(this string item, string value)
    {
        bool areEqual = string.Compare(item, value, true) == 0;
        return areEqual;
    }

    public static bool IsEmpty([TrnValidatedNotNullAttribute] this string value)
    {
        return value == string.Empty;
    }

    public static bool IsNullOrEmpty([TrnValidatedNotNullAttribute] this string value)
    {
        return string.IsNullOrEmpty(value);
    }

    public static bool IsNullOrWhiteSpace([TrnValidatedNotNullAttribute] this string value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    public static string IfEmpty([TrnValidatedNotNullAttribute] this string value, Func<string> defaultValue)
    {
        return !value.IsEmpty() ? value : defaultValue();
    }

    public static string IfNullOrEmpty([TrnValidatedNotNullAttribute] this string value, Func<string> defaultValue)
    {
        return !value.IsNullOrEmpty() ? value : defaultValue();
    }

    public static string IfNullOrWhiteSpace([TrnValidatedNotNullAttribute] this string value, Func<string> defaultValue)
    {
        return !value.IsNullOrWhiteSpace() ? value : defaultValue();
    }

    /// <summary>
    /// If source is NotNullOrWhiteSpace performs action, otherwise do nothing
    /// </summary>
    public static void IfNotNullOrWhiteSpace([TrnValidatedNotNullAttribute] this string source, Action<string> action)
    {
        if (!source.IsNullOrWhiteSpace())
            action(source);
    }

    /// <summary>
    /// If source is NotNullOrWhiteSpace, returns valueIfNotNullOrWhiteSpace, otherwise null
    /// </summary>
    public static string IfNotNullOrWhiteSpace([TrnValidatedNotNullAttribute] this string source, Func<string> valueIfNotNullOrWhiteSpace)
    {
        return !source.IsNullOrWhiteSpace() ? valueIfNotNullOrWhiteSpace() : null;
    }

    /// <summary>
    /// If source is NotNullOrWhiteSpace, returns valueIfNotNullOrWhiteSpace, otherwise the default value of TResult
    /// </summary>
    public static TResult IfNotNullOrWhiteSpace<TResult>([TrnValidatedNotNullAttribute] this string source, Func<string, TResult> valueIfNotNullOrWhiteSpace)
    {
        return !source.IsNullOrWhiteSpace() ? valueIfNotNullOrWhiteSpace(source) : default(TResult);
    }

    /// <summary>
    /// If source is NotNullOrWhiteSpace, returns valueIfNotNullOrWhiteSpace, otherwise valueIfNullOrWhiteSpace
    /// </summary>
    public static string IfNotNullOrWhiteSpace([TrnValidatedNotNullAttribute] this string source, Func<string> valueIfNotNullOrWhiteSpace, Func<string> valueIfNullOrWhiteSpace)
    {
        return !source.IsNullOrWhiteSpace() ? valueIfNotNullOrWhiteSpace() : valueIfNullOrWhiteSpace();
    }

    /// <summary>
    /// Returns action if source is NotNullOrWhiteSpace, otherwise defaultValue
    /// </summary>
    public static TResult IfNotNull<TResult>([TrnValidatedNotNullAttribute] this string source, Func<string, TResult> action, Func<TResult> defaultValue)
    {
        return !source.IsNullOrWhiteSpace() ? action(source) : defaultValue();
    }

    public static bool IsHexadecimal(this string value)
    {
        if (value.IsNullOrWhiteSpace() || (value.Length % 2) != 0)
            return false;

        Regex hexRegex = new Regex(@"^[0-9A-Fa-f]+$");
        return hexRegex.Match(value).Success;
    }

    public static bool IsAlphaNumeric(this string value)
    {
        if (value.IsNullOrWhiteSpace())
            return false;

        Regex alphaNumericRegex = new Regex("^[a-zA-Z0-9]*$");
        return alphaNumericRegex.Match(value).Success;
    }

    public static string CleanString(this string value)
    {
        return (value ?? string.Empty).Trim();
    }

    public static string NullIfEmpty([TrnValidatedNotNullAttribute] this string value)
    {
        return !value.IsNullOrWhiteSpace() ? value : null;
    }

    public static IEnumerable<string> Split(string value, int chunkSize)
    {
        return Enumerable.Range(0, value.Length / chunkSize).Select(i => value.Substring(i * chunkSize, chunkSize));
    }

    public static string RemoveNullTerminator(this string value)
    {
        return value is not null ? value.Trim('\0') : null;
    }

    public static string ToStringNullIfZero(this float value)
    {
        return value != 0 ? value.ToString() : null;
    }

    public static string ToStringNullIfZero(this int value)
    {
        return value != 0 ? value.ToString() : null;
    }

    public static string ToStringNullIfZero(this ushort value)
    {
        return value != 0 ? value.ToString() : null;
    }

    public static string ToStringNullIfZero(this uint value)
    {
        return value != 0 ? value.ToString() : null;
    }

    public static string ToStringZeroIfNull(this string value)
    {
        return value.IsNullOrEmpty() || value.IsNullOrWhiteSpace() ? "0" : value;
    }

    public static string SubstringSafe(this string value, int startIndex)
    {
        return value.SubstringSafe(startIndex, (value ?? string.Empty).Length);
    }

    public static string SubstringSafe(this string value, int startIndex, int length)
    {
        return new string((value ?? string.Empty).Skip(startIndex).Take(length).ToArray());
    }

    public static string SubCharSafe(this string value, int index)
    {
        return value?.Length > index ? value[index].ToString() : string.Empty;
    }

    public static string[] SafeSplit(this string value, string separator)
    {
        const string NullString = null;
        string[] splitted;

        if (value is not null && separator is not null)
        {
            splitted = value.Split(separator.ToCharArray())
                            .Select(x => !x.IsNullOrEmpty() ? x : NullString)
                            .ToArray();
        }
        else
            splitted = null;

        return splitted;
    }

    public static string SafeJoin<T>(this IEnumerable<T> values)
    {
        return SafeJoin(values, null);
    }

    public static string SafeJoin<T>(this IEnumerable<T> values, string separator)
    {
        separator = separator ?? string.Empty;
        string joined = values is not null ? string.Join(separator, values) : null;
        return joined;
    }

    public static string SafeJoinNoNulls<T>(this string separator, params T[] values)
    {
        return values.SafeJoinNoNulls(separator);
    }

    public static string SafeJoinNoNulls<T>(this IEnumerable<T> values, string separator)
    {
        IEnumerable<T> noNulls = values is not null ? values.Where(x => x is not null) : new T[] { };
        return SafeJoin(noNulls, separator);
    }

    public static StringBuilder AppendWithSeparator(this StringBuilder sb, string value, string separator)
    {
        string formattedValue = !value.IsNullOrEmpty() ? (sb.Length > 0 ? separator + value : value) : string.Empty;
        return sb.Append(formattedValue);
    }

    public static byte? TryParseAsByte(this string value)
    {
        byte parsedValue;
        return !value.IsNullOrWhiteSpace() && byte.TryParse(value, out parsedValue) ? (byte?)parsedValue : null;
    }

    public static ushort? TryParseAsUshort(this string value)
    {
        return TryParseAsUshort(value, CultureInfo.CurrentCulture);
    }

    public static ushort? TryParseAsUshort(this string value, CultureInfo ci)
    {
        ushort parsedValue;
        return value.IsNullOrWhiteSpace() || (!ushort.TryParse(value, NumberStyles.Any, ci, out parsedValue)) ? null : (ushort?)parsedValue;
    }

    public static int? TryParseAsIntInvariant(this string value)
    {
        return value.TryParseAsInt(CultureInfo.InvariantCulture);
    }

    public static int? TryParseAsInt(this string value)
    {
        return value.TryParseAsInt(CultureInfo.CurrentCulture);
    }

    public static int? TryParseAsInt(this string value, CultureInfo ci)
    {
        int parsedValue;
        return !value.IsNullOrWhiteSpace() && int.TryParse(value, NumberStyles.Any, ci, out parsedValue) ? (int?)parsedValue : null;
    }

    public static uint? TryParseAsUIntInvariant(this string value)
    {
        return value.TryParseAsUInt(CultureInfo.InvariantCulture);
    }

    public static uint? TryParseAsUInt(this string value)
    {
        return value.TryParseAsUInt(CultureInfo.CurrentCulture);
    }

    public static uint? TryParseAsUInt(this string value, CultureInfo ci)
    {
        uint parsedValue;
        return value.IsNullOrWhiteSpace() || (!uint.TryParse(value, NumberStyles.Any, ci, out parsedValue)) ? null : (uint?)parsedValue;
    }

    public static float? TryParseAsFloatInvariant(this string value)
    {
        return value.TryParseAsFloat(CultureInfo.InvariantCulture);
    }

    public static float? TryParseAsFloat(this string value)
    {
        return value.TryParseAsFloat(CultureInfo.CurrentCulture);
    }

    public static float? TryParseAsFloat(this string value, CultureInfo ci)
    {
        float parsedValue;
        return value.IsNullOrWhiteSpace() || (!float.TryParse(value, NumberStyles.Any, ci, out parsedValue)) ? null : (float?)parsedValue;
    }

    public static double? TryParseAsDoubleInvariant(this string value)
    {
        return value.TryParseAsDouble(CultureInfo.InvariantCulture);
    }

    public static double? TryParseAsDouble(this string value)
    {
        return value.TryParseAsDouble(CultureInfo.CurrentCulture);
    }

    public static double? TryParseAsDouble(this string value, CultureInfo ci)
    {
        double parsedValue;
        return !value.IsNullOrWhiteSpace() && double.TryParse(value, NumberStyles.Any, ci, out parsedValue) ? (double?)parsedValue : null;
    }

    public static decimal? TryParseAsDecimalInvariant(this string value)
    {
        return value.TryParseAsDecimal(CultureInfo.InvariantCulture);
    }

    public static decimal? TryParseAsDecimal(this string value)
    {
        return value.TryParseAsDecimal(CultureInfo.CurrentCulture);
    }

    public static decimal? TryParseAsDecimal(this string value, CultureInfo ci)
    {
        decimal parsedValue;
        return value.IsNullOrWhiteSpace() || (!decimal.TryParse(value, NumberStyles.Any, ci, out parsedValue)) ? null : (decimal?)parsedValue;
    }

    public static bool? TryParseAsBoolean(this string value)
    {
        bool parsedValue;
        return value.IsNullOrWhiteSpace() || (!bool.TryParse(value, out parsedValue)) ? null : (bool?)parsedValue;
    }

    public static bool IsBetweenNumericRange(this string value, int minValue, int maxValue)
    {
        int? number = value.TryParseAsInt();
        return number is not null && (number >= minValue && number <= maxValue);
    }

    public static string ValueToString(this object value, string valuesSeparator = TrnSeparators.ValuesSeparator)
    {
        return value.ValueToString(false, valuesSeparator);
    }

    public static string ValueToString(this object value, bool bytesAsAscii, string valuesSeparator = TrnSeparators.ValuesSeparator)
    {
        StringBuilder sb = new StringBuilder();
        ValueToString(sb, value, bytesAsAscii, valuesSeparator);
        return sb.ToString();
    }

    private static void ValueToString(StringBuilder sb, object value, bool bytesAsAscii, string valuesSeparator)
    {
        if (value is null)
        {
            sb.Append("NULL");
        }
        else if (value is byte[])
        {
            if (bytesAsAscii)
                sb.Append(((byte[])value).ToASCIIDecodedStringEmptyIfNull());
            else
                sb.Append(((byte[])value).ToHexString());
        }
        else if (value is BitArray)
        {
            BitArray baValue = (BitArray)value;
            sb.Append("BitArray: ");
            for (int i = 0; i < baValue.Length; i++)
            {
                sb.Append($"{i}={(baValue.Get(i) ? "true" : "false")}");
            }
        }
        else if (value is string)
        {
            sb.Append(value);
        }
        else if (value is IEnumerable)
        {
            List<object> items = new List<object>();
            foreach (var item in (IEnumerable)value)
                items.Add(item);
            SequenceToString(sb, items.ToArray(), bytesAsAscii, valuesSeparator);
        }
        else
        {
            var toStringValue = value.ToString();
            if (toStringValue != value.GetType().FullName)
                sb.Append(toStringValue);
            else
                sb.Append(value.SerializeAsJson(TrnJsonSettings.Default));
        }
    }

    private static void SequenceToString(StringBuilder sb, object[] sequence, bool bytesAsAscii, string valuesSeparator)
    {
        sb.Append("{");

        if (sequence?.Length > 0)
        {
            foreach (object value in sequence)
            {
                ValueToString(sb, value, bytesAsAscii, valuesSeparator);
                sb.Append(valuesSeparator);
            }
            sb.Length -= valuesSeparator?.Length ?? 0;
        }

        sb.Append("}");
    }

    public static string ToHexIfNeeded(this string value)
    {
        if (!value.IsNullOrWhiteSpace() && !value.IsHexadecimal())
            value = Encoding.ASCII.GetBytes(value).ToHexString();

        return value;
    }

    public static string ToInvertedHexString(this string hexValue)
    {
        var invertedString = new StringBuilder();

        if (!hexValue.IsNullOrEmpty())
        {
            int index = hexValue.Length;

            while (true)
            {
                if (index - 2 >= 0)
                {
                    string byteText = hexValue.Substring(index - 2, 2);
                    invertedString.Append(byteText);
                    index -= 2;
                }
                else
                    break;
            }
        }

        return invertedString.ToString();
    }

    public static byte[] ParseHexStringAsByteArray(this string hexValue)
    {
        if (!hexValue.IsNullOrWhiteSpace())
        {
            return Enumerable.Range(0, hexValue.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hexValue.Substring(x, 2), 16))
                             .ToArray();
        }
        else
            return new byte[] { };
    }

    public static int ParseHexStringAsInt(this string hexValue)
    {
        return int.Parse(hexValue, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    }

    public static int? TryParseHexStringAsInt(this string hexValue)
    {
        if (!hexValue.IsNullOrEmpty())
        {
            try
            {
                return ParseHexStringAsInt(hexValue);
            }
            catch (Exception ex)
            {
                _ = ex;
            }
        }

        return null;
    }

    public static uint ParseHexStringAsUInt(this string hexValue)
    {
        return uint.Parse(hexValue, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    }

    public static uint? TryParseHexStringAsUInt(this string hexValue)
    {
        if (!hexValue.IsNullOrEmpty())
        {
            try
            {
                return ParseHexStringAsUInt(hexValue);
            }
            catch (Exception ex)
            {
                _ = ex;
            }
        }

        return null;
    }

    public static long ParseHexStringAsLong(this string hexValue)
    {
        return long.Parse(hexValue, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    }

    public static long? TryParseHexStringAsLong(this string hexValue)
    {
        if (!hexValue.IsNullOrEmpty())
        {
            try
            {
                return ParseHexStringAsLong(hexValue);
            }
            catch (Exception ex)
            {
                _ = ex;
            }
        }

        return null;
    }

    public static string ToHexString(this byte[] data)
    {
        return ToHexString((IEnumerable<byte>)data);
    }

    public static string ToHexString(this int data)
    {
        return data.ToString("X");
    }

    public static string ToHexString(this uint data)
    {
        return data.ToString("X");
    }

    public static string ToHexString(this IEnumerable<byte> data)
    {
        if (data is null || data.Count() == 0)
        {
            return null;
        }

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

    public static string HexStringtoBinaryString(this string hexString)
    {
        if (!hexString.IsNullOrWhiteSpace())
        {
            return string.Join(string.Empty, hexString.Select(c => Convert.ToString(Convert.ToInt32(c.ToString(), 16), 2).PadLeft(4, '0')));
        }
        else
            return null;
    }

    public static string BinaryStringtoHexString(this string binaryString)
    {
        if (!binaryString.IsNullOrWhiteSpace())
        {
            var binaries = Enumerable.Range(0, binaryString.Length / 8).Select(i => Convert.ToByte(binaryString.Substring(i * 8, 8), 2).ToString("X2"));
            return string.Join(string.Empty, binaries);
        }
        else
        {
            return null;
        }
    }

    public static string NormalizeNewLine(this string text)
    {
        var normalizeText = text?.Replace("\\r\\n", Environment.NewLine)
                            ?.Replace("\\r", Environment.NewLine)
                            ?.Replace("\\n", Environment.NewLine);
        return normalizeText;
    }

    public static string ToCamelCase(this string value)
    {
        value = !value.IsNullOrEmpty() && value.Length > 1 ? char.ToLowerInvariant(value[0]) + value.Substring(1) : value;
        return value;
    }
}
