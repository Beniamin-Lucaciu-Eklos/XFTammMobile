using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Text.RegularExpressions;
using DBEnum;

namespace TammMobile.Common.Extensions
{
    public static class StringExtensions
    {
        [DebuggerStepThrough()]
        public static bool IsEmpty(this string value)
        {
            return value == string.Empty;
        }

        [DebuggerStepThrough()]
        public static bool IsNullOrEmpty(this string value)
        {
            return string.IsNullOrEmpty(value);
        }

        [DebuggerStepThrough()]
        public static bool IsNullOrWhiteSpace(this string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        [DebuggerStepThrough()]
        public static bool IsNullOrWhiteSpace(this object value)
        {
            if (value is string)
                return string.IsNullOrWhiteSpace((string)value);
            else
                return value == null;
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

        [DebuggerStepThrough()]
        public static string CleanString(this string value)
        {
            return (value ?? string.Empty).Trim();
        }

        [DebuggerStepThrough()]
        public static string NullIfEmpty(this string value)
        {
            return !value.IsNullOrWhiteSpace() ? value : null;
        }

        public static IEnumerable<string> Split(string value, int chunkSize)
        {
            return Enumerable.Range(0, value.Length / chunkSize).Select(i => value.Substring(i * chunkSize, chunkSize));
        }

        public static string RemoveNullTerminator(this string value)
        {
            return value != null ? value.Trim('\0') : null;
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
            return value.With(x => x.Length > index) ? value[index].ToString() : string.Empty;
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
            return TryParseAsUshort(value, CultureInfo.CurrentUICulture);
        }

        public static ushort? TryParseAsUshort(this string value, CultureInfo ci)
        {
            ushort parsedValue;
            return value.IsNullOrWhiteSpace() || (!ushort.TryParse(value, NumberStyles.Any, ci, out parsedValue)) ? null : (ushort?)parsedValue;
        }

        public static string ParseUshortAsString(this ushort? value)
        {
            return value == null ? null : value.Value.ToString();
        }

        public static int? TryParseAsInt(this string value)
        {
            return value.TryParseAsInt(Thread.CurrentThread.CurrentCulture);
        }

        public static int? TryParseAsInt(this string value, CultureInfo ci)
        {
            int parsedValue;
            return !value.IsNullOrWhiteSpace() && int.TryParse(value, NumberStyles.Any, ci, out parsedValue) ? (int?)parsedValue : null;
        }

        public static uint? TryParseAsUInt(this string value)
        {
            uint parsedValue;
            return value.IsNullOrWhiteSpace() || (!uint.TryParse(value, out parsedValue)) ? null : (uint?)parsedValue;
        }

        public static float? TryParseAsFloat(this string value)
        {
            float parsedValue;
            return value.IsNullOrWhiteSpace() || (!float.TryParse(value, out parsedValue)) ? null : (float?)parsedValue;
        }

        public static double? TryParseAsDouble(this string value)
        {
            return value.TryParseAsDouble(Thread.CurrentThread.CurrentCulture);
        }

        public static double? TryParseAsDouble(this string value, CultureInfo ci)
        {
            double parsedValue;
            return !value.IsNullOrWhiteSpace() && double.TryParse(value, NumberStyles.Any, ci, out parsedValue) ? (double?)parsedValue : null;
        }

        public static decimal? TryParseAsDecimal(this string value)
        {
            decimal parsedValue;
            return value.IsNullOrWhiteSpace() || (!decimal.TryParse(value, out parsedValue)) ? null : (decimal?)parsedValue;
        }

        public static bool? TryParseAsBoolean(this string value)
        {
            bool parsedValue;
            return value.IsNullOrWhiteSpace() || (!bool.TryParse(value, out parsedValue)) ? null : (bool?)parsedValue;
        }

        public static string ParseDecimalAsString(this decimal? value)
        {
            return value == null ? null : value.Value.ToString();
        }

        public static T? TryParseAsEnum<T>(this string value) where T : struct
        {
            T parsed;
            return (!value.IsNullOrEmpty() && Enum.TryParse(value, out parsed) && Enum.IsDefined(typeof(T), parsed)) ? parsed : (T?)null;
        }

        public static T? TryParseAsEnumDBValue<T>(this string dbValue) where T : struct
        {
            T parsed;
            return (!dbValue.IsNullOrEmpty() && DBEnum<T>.TryParseDBValue(dbValue, out parsed) && Enum.IsDefined(typeof(T), parsed)) ? parsed : (T?)null;
        }

        public static bool IsBetweenNumericRange(this string value, int minValue, int maxValue)
        {
            int? number = value.TryParseAsInt();
            return number != null && (number >= minValue && number <= maxValue);
        }

        public static string ValueToString(this object value)
        {
            return value.ValueToString(false);
        }

        public static string ValueToString(this object value, bool bytesAsAscii)
        {
            StringBuilder sb = new StringBuilder();
            ValueToString(sb, value, bytesAsAscii);
            return sb.ToString();
        }

        private static void ValueToString(StringBuilder sb, object value, bool bytesAsAscii)
        {
            if (value == null)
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
                    sb.AppendFormat("{0}={1};", i, baValue.Get(i) ? "true" : "false");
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
                SequenceToString(sb, items.ToArray(), bytesAsAscii);
            }
            else
            {
                sb.Append(value);
            }
        }

        private static void SequenceToString(StringBuilder sb, object[] sequence, bool bytesAsAscii)
        {
            sb.Append("{");
            if (sequence.Length > 0)
            {
                foreach (object value in sequence)
                {
                    ValueToString(sb, value, bytesAsAscii);
                    sb.Append(", ");
                }
                sb.Length -= 2;
            }
            sb.Append("}");
        }

        public static string ToHexIfNeeded(this string value)
        {
            if (!value.IsNullOrWhiteSpace() && !value.IsHexadecimal())
                value = Encoding.ASCII.GetBytes(value).ToHexString();

            return value;
        }
    }
}
