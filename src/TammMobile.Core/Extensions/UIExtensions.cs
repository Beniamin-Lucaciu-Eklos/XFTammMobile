using System;
using System.Globalization;
using TammMobile.Core.Devices.Models;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core
{
    public static class UIExtensions
    {
        public static string FormatAsUIEnergy(this double value)
        {
            return FormatAsUIVolume(value, null, null, CultureInfo.CurrentCulture);
        }

        public static string FormatAsUIEnergy(this double value, CultureInfo culture)
        {
            return !double.IsNaN(value) ? string.Format(culture, "{0:000000.000}", value) : null;
        }

        public static string FormatAsUIVolume(this double value)
        {
            return FormatAsUIVolume(value, null, null, CultureInfo.CurrentCulture);
        }

        public static string FormatAsUIVolume(this double value, int? integerDigits, int? fractionDigits)
        {
            return FormatAsUIVolume(value, integerDigits, fractionDigits, CultureInfo.CurrentCulture);
        }

        public static string FormatAsUIVolume(this double value, int? integerDigits, int? fractionDigits, CultureInfo culture)
        {
            integerDigits = integerDigits ?? 7;
            fractionDigits = fractionDigits ?? 3;
            return !double.IsNaN(value)
                ? string.Format(culture, GetVolumeNumberFormat(integerDigits.Value, fractionDigits.Value), value)
                : null;
        }

        private static string GetVolumeNumberFormat(int integerDigits, int fractionDigits)
        {
            var partInteger = new string('0', integerDigits);
            var partFraction = new string('0', fractionDigits);
            var volumeNumberFormat = "{0:" + $"{partInteger}.{partFraction}" + "}";
            return volumeNumberFormat;
        }

        public static string FormatAsUIVolumeIntegerOnly(this double value)
        {
            return FormatAsUIVolumeIntegerOnly(value, CultureInfo.CurrentCulture);
        }

        public static string FormatAsUIVolumeIntegerOnly(this double value, CultureInfo culture)
        {
            return !double.IsNaN(value) ? string.Format(culture, "{0:0000000}", value) : null;
        }

        public static string FormatAsUINumeric(this float value)
        {
            return !float.IsNaN(value) ? string.Format(CultureInfo.CurrentCulture, "{0:0.###}", value) : null;
        }

        public static string FormatAsUINumeric(this double value)
        {
            return !double.IsNaN(value) ? string.Format(CultureInfo.CurrentCulture, "{0:0.###}", value) : null;
        }

        public static string FormatAsUINumeric(this int value)
        {
            return string.Format(CultureInfo.CurrentCulture, "{0}", value);
        }

        public static string FormatAsUINumeric(this uint value)
        {
            return string.Format(CultureInfo.CurrentCulture, "{0}", value);
        }

        public static string FormatAsUINumeric(this short value)
        {
            return string.Format(CultureInfo.CurrentCulture, "{0}", value);
        }

        public static string FormatAsUINumeric(this ushort value)
        {
            return string.Format(CultureInfo.CurrentCulture, "{0}", value);
        }

        public static string FormatAsUINumeric(this byte value)
        {
            return string.Format(CultureInfo.CurrentCulture, "{0}", value);
        }

        public static string FormatAsUIDateTime(this DateTime? value)
        {
            var ci = CultureInfo.CurrentCulture;
            return value is not null ? value.Value.AsFormattedDateTimeString(ci.GetDateTimeWithoutSecondsFormat()) : null;
        }

        public static string FormatAsUITime(this TimeSpan? value)
        {
            return value is not null ? value.Value.ToString(@"hh\:mm") : null;
        }

        public static string FormatAsDlmsDisco(this ushort? disco)
        {
            return FormatAsDlmsDisco(disco is not null ? disco.Value : (ushort)0);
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

        public static string FormatAsUISensor(this float? value)
        {
            return string.Format(CultureInfo.CurrentCulture, "{0:0.#######}", value);
        }

        public static string FormatAsUIDate(this DateTime value)
        {
            return FormatAsUIDate((DateTime?)value);
        }

        public static string FormatAsUIDate(this DateTime? value, string nullValue = null)
        {
            return value is not null ? value.Value.AsFormattedDateString() : nullValue;
        }

        public static string FormatAsUIDateTime(this DateTime? value, string nullValue = null)
        {
            return value is not null ? FormatAsUIDateTime(value.Value) : nullValue;
        }

        public static string FormatAsUIDateTime(this DateTime value)
        {
            return value.AsFormattedDateTimeString();
        }

        public static string FormatAsLocalizedFlag(this bool value)
        {
            return value ? "General_Enabled".GetClientResource()
                         : "General_Disabled".GetClientResource();
        }

        public static string GetLocalizedDescription(this DeviceModelKind deviceModelKind)
        {
            return Resources.ResourcesHelper.GetLocalizedDBDescription(deviceModelKind);
        }
    }
}
