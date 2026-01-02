using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.Protocols.Iec.Iec62056
{
    public static class Iec62056Helper
    {
        public static bool IsErrorValue(string rawValue)
        {
            bool isError = !rawValue.IsNullOrWhiteSpace()
                            && (
                                    rawValue.Contains("ER(", StringComparison.InvariantCulture)
                                    || rawValue.Contains("(ER", StringComparison.InvariantCulture)
                               );

            return isError;
        }

        public static bool IsErrorDueToAbsentReadings(string rawValue)
        {
            bool isAbsentReadings = !rawValue.IsNullOrWhiteSpace()
                                    && (
                                        rawValue.Contains("ER(08)", StringComparison.InvariantCulture)
                                        || rawValue.Contains("(ERROR)", StringComparison.InvariantCulture)
                                        || rawValue.Contains("(ER38)", StringComparison.InvariantCulture)
                                       );
            return isAbsentReadings;
        }

        public static DateTime ParseRawDate(string rawValue)
        {
            try
            {
                int year = int.Parse(rawValue.Substring(0, 2));
                int month = int.Parse(rawValue.Substring(2, 2));
                int day = int.Parse(rawValue.Substring(4, 2));

                return new DateTime(year + 2000, month, day);
            }
            catch
            {
                throw new ArgumentException(nameof(rawValue));
            }
        }

        public static TimeSpan ParseRawTime(string rawValue)
        {
            try
            {
                int hour = int.Parse(rawValue.Substring(0, 2));
                int minute = int.Parse(rawValue.Substring(2, 2));
                int second = int.Parse(rawValue.Substring(4, 2));

                return new TimeSpan(hour, minute, second);
            }
            catch
            {
                throw new ArgumentException(nameof(rawValue));
            }
        }
    }
}