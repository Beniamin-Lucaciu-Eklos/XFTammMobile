using System;
using System.Globalization;

namespace Terranova.Tamm.Protocols.Abstractions.Iec
{
    public static class P01Extensions
    {
        public const string IecP01Prefix = "P.01";

        public static string IecP01Normalize(this string p01)
        {
            var normalized = p01.Replace("\n", string.Empty)
                                .Replace("\t", string.Empty)
                                .Replace("\r", string.Empty)
                                .Replace(" ", string.Empty);
            return normalized;
        }

        public static string BuildIecP01QuarterHoursIntervalRegisterArgument(this DateTime from, DateTime to)
        {
            string buildDate(DateTime dt)
            {
                return dt.ToString("yyMMddHHmm", CultureInfo.InvariantCulture);
            }

            var p01 = $"1{buildDate(from)};1{buildDate(to)};12";

            return p01;
        }
    }
}