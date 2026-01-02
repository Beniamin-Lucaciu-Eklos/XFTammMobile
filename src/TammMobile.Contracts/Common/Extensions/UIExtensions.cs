using System;
using System.Globalization;

namespace TammMobile.Common.Extensions
{
    public static class UIExtensions
    {
        public static string FormatAsUIVolume(this double value)
        {
            return FormatAsUIVolume(value, CultureInfo.CurrentUICulture);
        }

        public static string FormatAsUIVolume(this double value, CultureInfo culture)
        {
            return !double.IsNaN(value) ? string.Format(culture, "{0:0000000.000}", value) : null;
        }

        public static string FormatAsUIVolumeIntegerOnly(this double value)
        {
            return FormatAsUIVolumeIntegerOnly(value, CultureInfo.CurrentUICulture);
        }

        public static string FormatAsUIVolumeIntegerOnly(this double value, CultureInfo culture)
        {
            return !double.IsNaN(value) ? string.Format(culture, "{0:0000000}", value) : null;
        }

        public static string FormatAsUINumeric(this float value)
        {
            return !float.IsNaN(value) ? string.Format(CultureInfo.CurrentUICulture, "{0:0.###}", value) : null;
        }

        public static string FormatAsUINumeric(this double value)
        {
            return !double.IsNaN(value) ? string.Format(CultureInfo.CurrentUICulture, "{0:0.###}", value) : null;
        }

        public static string FormatAsUINumeric(this int value)
        {
            return string.Format(CultureInfo.CurrentUICulture, "{0}", value);
        }

        //public static string FormatAsUIDateTime(this DateTime? value)
        //{
        //    return value != null ? value.Value.ToString(@"dd/MM/yyyy HH:mm") : null;
        //}

        //public static string FormatAsUITime(this TimeSpan? value)
        //{
        //    return value != null ? value.Value.ToString(@"hh\:mm") : null;
        //}

        public static string FormatAsDlmsDisco(this ushort? disco)
        {
            return FormatAsDlmsDisco(disco != null ? disco.Value : (ushort)0);
        }

        public static string FormatAsDlmsDisco(this ushort disco)
        {
            return FormatAsDlmsDisco(disco.ToStringNullIfZero());
        }

        public static string FormatAsDlmsDisco(this string disco)
        {
            const int maxLength = 5;

            if (!disco.IsNullOrWhiteSpace())
                disco = disco.Trim().PadLeft(maxLength, '0');
            else
                disco = null;

            return disco;
        }

        public static string FormatAsUIPin(this uint pin)
        {
            return FormatAsUIPin(pin.ToStringNullIfZero());
        }

        public static string FormatAsUIPin(this ushort pin)
        {
            return FormatAsUIPin(pin.ToStringNullIfZero());
        }

        public static string FormatAsUINotNullablePin(this ushort pin)
        {
            return FormatAsUIPin(pin.ToString(CultureInfo.InvariantCulture));
        }

        public static string FormatAsUIPin(this string pin)
        {
            const int maxLength = 4;

            if (!pin.IsNullOrWhiteSpace())
                pin = pin.Trim().PadLeft(maxLength, '0');
            else
                pin = null;

            return pin;
        }

        public static string FormatAsUISensor(this float? value)
        {
            return string.Format(CultureInfo.CurrentUICulture, "{0:0.#######}", value);
        }
    }
}
