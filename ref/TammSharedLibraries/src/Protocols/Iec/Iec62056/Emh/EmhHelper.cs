using System;
using System.Globalization;

namespace Terranova.Tamm.Protocols.Iec.Iec62056.Emh
{
    public static class EmhHelper
    {
        public static DateTime ParseRawDateTime(string rawValue)
        {
            try
            {
                //yyMMddhhmmsswwnz
                string rawDate = rawValue.Substring(0, 6);
                string rawTime = rawValue.Substring(6, 6);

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
            DateTime dtUtc = value.ToUniversalTime();

            string weekInfo = "000";
            string season = "2";
            string rawValue = $"{dtUtc.ToString("yyMMddHHmmss", CultureInfo.InvariantCulture)}{weekInfo}{season}";
            return rawValue;
        }
    }
}
