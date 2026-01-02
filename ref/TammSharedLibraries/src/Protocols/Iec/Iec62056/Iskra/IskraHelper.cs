using System;
using System.Globalization;
using System.Linq;

namespace Terranova.Tamm.Protocols.Iec.Iec62056.Iskra
{
    public static class IskraHelper
    {
        public static DateTime ParseRawDateTime(string rawValue)
        {
            const int MT851RawValueLength = 17;

            try
            {
                if (rawValue.Length == MT851RawValueLength)
                {
                    rawValue = new string(rawValue.Where(x => char.IsLetterOrDigit(x)).ToArray());
                }

                string rawDate = rawValue.Substring(0, 6);
                string rawTime = rawValue.Substring(6);

                DateTime date = Iec62056Helper.ParseRawDate(rawDate);
                TimeSpan time = Iec62056Helper.ParseRawTime(rawTime);

                return date + time;
            }
            catch
            {
                throw new ArgumentException(nameof(rawValue));
            }
        }

        public static string BuildRawDateTime(DateTime value)
        {
            string rawValue = value.ToString("yyMMddHHmmss", CultureInfo.InvariantCulture);
            return rawValue;
        }
    }
}
