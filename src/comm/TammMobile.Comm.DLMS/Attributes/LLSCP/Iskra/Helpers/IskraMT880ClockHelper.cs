using System;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Helpers
{
    public class IskraMT880ClockHelper
    {
        public static byte[] convertStringDateTimeToTSMDateTime(string dateTime, TrnTimeZone tzone)
        {

            DateTime dtParsed;
            DateTime.TryParseExact(dateTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dtParsed);

            return setDeviationWithIskraRule(dtParsed, tzone);
        }

        public static byte[] setDeviationWithIskraRule(DateTime dt, TrnTimeZone tzone)
        {
            byte[] bytes = { (byte)dt.Year, (byte)dt.Month, (byte)dt.Day, (byte)dt.Hour, (byte)dt.Minute, (byte)dt.Second };

            return setDeviationWithIskraRule(bytes, tzone);
        }

        public static byte[] setDeviationWithIskraRule(byte[] bytes, TrnTimeZone tzone)
        {
            if (tzone == TrnTimeZone.Undefined)
                tzone = TrnTimeZone.WestEuropeStandardTime;

            if (tzone == TrnTimeZone.WestEuropeStandardTime)
            {
                bytes[9] = (byte)0xff;
                bytes[10] = (byte)0xc4;
            }
            else if (tzone == TrnTimeZone.WestEuropeStandardTime)
            {
                bytes[9] = (byte)0x0;
                bytes[10] = (byte)0x0;
            }
            else if (tzone == TrnTimeZone.FLEStandardTime)
            {
                bytes[9] = (byte)0xff;
                bytes[10] = (byte)0x88;
            }
            else if (tzone == TrnTimeZone.ChinaStandardTime)
            {
                bytes[9] = (byte)0xfe;
                bytes[10] = (byte)0x20;
            }
            else if (tzone == TrnTimeZone.PacificSAStandardTime)
            {
                bytes[9] = (byte)0x0f;
                bytes[10] = (byte)0x00;
            }
            else if (tzone == TrnTimeZone.IranStandardTime)
            {
                bytes[9] = (byte)0xff;
                bytes[10] = (byte)0x2e;
            }
            else if (tzone == TrnTimeZone.RussianStandardTime)
            {
                bytes[9] = (byte)0xff;
                bytes[10] = (byte)0x4c;
            }

            return bytes;
        }
    }
}

