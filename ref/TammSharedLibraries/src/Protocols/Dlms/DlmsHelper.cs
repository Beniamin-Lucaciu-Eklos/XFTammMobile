using System;
using System.Globalization;
using System.Text;

namespace Terranova.Tamm.Protocols.Dlms
{
    /// <summary>
    /// Conversion methods from SAC
    /// </summary>
    public static class DlmsHelper
    {
        public const short NOT_SPECIFIED_DLMS_DEVIATION = -32768;
        public const sbyte NOT_SPECIFIED_GMT_DEVIATION = -127;
        public const short NOT_SPECIFIED_DLMS_DEVIATION_NOT_STANDARD = -1; //0xFFFF

        public static string DateTimeToCosemString(DateTime dt)
        {
            return DateTimeToCosemString
            (
                (short)dt.Year, (byte)dt.Month, (byte)dt.Day,
                0,
                (byte)dt.Hour, (byte)dt.Minute, (byte)dt.Second,
                NOT_SPECIFIED_GMT_DEVIATION, false
             );
        }

        /// <summary>
        /// Conversione in stringa DLMS dell'orario passato dai parametri. In caso di singoli parametri invalidi vengono inseriti i corrispondenti indicatori
        /// </summary>
        /// <param name="year">Valido se maggiore di 0</param>
        /// <param name="month">Valido se compreso tra 1 e 12</param>
        /// <param name="day">Valido se maggiore di 0</param>
        /// <param name="day_of_week">Valido se compreso tra 1 e 12</param>
        /// <param name="hour">Valido se minore di 24</param>
        /// <param name="minute">Valido se minore di 60</param>
        /// <param name="second">Valido se minore di 60</param>
        /// <param name="sGmtDeviation">Sempre valido (cmq il valore -32768 implica invalidità)</param>
        /// <returns></returns>
        public static string DateTimeToCosemString(short year, byte month, byte day, byte day_of_week, byte hour, byte minute, byte second, sbyte sbGmt, bool bDST)
        {
            StringBuilder sb = new StringBuilder(24);
            //DATE  -------------------------------------------------------------
            sb.Append(DateToCosemString(year, month, day, day_of_week));
            //TIME  -------------------------------------------------------------
            if (hour < 24)
                sb.Append(hour.ToString("X2", CultureInfo.InvariantCulture));    // hour
            else
                sb.Append("FF");
            if (minute < 60)
                sb.Append(minute.ToString("X2", CultureInfo.InvariantCulture));  // minute
            else
                sb.Append("FF");
            if (second < 60)
                sb.Append(second.ToString("X2", CultureInfo.InvariantCulture));  // second
            else
                sb.Append("FF");
            sb.Append("FF");                                                     //hundreds
            //GMT   -------------------------------------------------------------
            short sGmtDeviation = (short)((sbGmt == NOT_SPECIFIED_GMT_DEVIATION) ? NOT_SPECIFIED_DLMS_DEVIATION : (sbGmt + (bDST ? 1 : 0)) * 60); //Introdotto il DST per conformità al DLMS
            sb.Append(sGmtDeviation.ToString("X4", CultureInfo.InvariantCulture));// deviation
            //DST   -------------------------------------------------------------
            if (bDST)
                sb.Append("80");                                                 // clock status with DST ON
            else
                sb.Append("00");                                                 // clock status with DST OFF
            return sb.ToString();
        }

        //Potrebbe essere utili mantenere una struttura completa per gestire date particolari tipo 'ultima domenica di febbraio', etc
        public static string DateToCosemString(int year, int month, int day, byte day_of_week)
        {
            StringBuilder sb = new StringBuilder(10);
            //DATE  -------------------------------------------------------------
            if (year > 0)                                                        // year
                sb.Append(year.ToString("X4", CultureInfo.InvariantCulture));
            else
                sb.Append("FFFF");
            if (month > 0 && month < 13)                                         // month
                sb.Append(month.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (day > 0)                                                         // day
                sb.Append(day.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (day_of_week > 0 && day_of_week < 8)                              // day_of_week
                sb.Append(day_of_week.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            return sb.ToString();
        }
    }
}
