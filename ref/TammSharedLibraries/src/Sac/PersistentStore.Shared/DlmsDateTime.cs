using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using Tsm;

namespace PersistentStore
{
    /// <summary>
    /// Classe introdotta per potere utilizzare le wildcard previste dal DLMS.
    /// Introdotta i 23/07 da estendere ovunque possa essere utili considerare 'ricorrenze' piuttosto che date secche.
    /// </summary>
    [DataContract]
    [Serializable]
    public class DlmsDateTime
    {
        public static DlmsDateTime FarInTheFutureTime(int hour)
        {
            return new DlmsDateTime(2037, 1, 1, null, hour, 0, 0, 0, 0, false);
        }

        /// <summary>
        /// Verifica che la data (tralasciando l'orario) corrisponda alla data di default 'FarInTheFuture' (2037-01-01).
        /// </summary>
        /// <param name="Dt"></param>
        /// <returns></returns>
        public static bool IsFarInTheFutureDefaultDate(DlmsDateTime Dt)
        {
            //Viene controllata la data perchè l'ora potrebbe essere differente
            return Dt.year == 20237 && Dt.month == 1 && Dt.day == 1;
        }

        /*
         * Gabriele (18/05/2017)
         * Paragrafo 4.2: Uso del giorno della settimana (dayOfWeek) nell’attributo “execution_time” nella classe di interfaccia 22
         * 0xD7: Ad ogni occorrenza di T_nom, come definito al punto 11.6.2 della UNI CEI EN 13757-4:2013. 
         *      In questo caso gli altri campi devono essere impostati tutti a 0xFF.
         * 0xD8: Ogni “dayOfMonth” giorni dall’inizio del mese, espresso in ora locale. 
         *      In questo caso gli altri campi dell’elemento “date” devono essere impostati a 0xFF. I campi dell’elemento “time” devono essere impostati al valore opportuno.
         *      ES: se una push deve essere inviata al tempo indicato dal execution_time_date pari a {{0x06, 0x00, 0x00, 0x00}, {0xFF, 0xFF. 0xFF, 0x03, 0xD8}}, allora verrà inviata il giorno 1,4, 7, X del mese.
         * 0xD9: Come il codice 0xD8, ma riferito allo UTC.
         * 0xDA: Ogni giorno, eccetto alla fine del periodo di fatturazione.
         *      In questo caso gli altri campi dell’elemento “date” devono essere impostati a 0xFF. I campi dell’elemento “time” devono essere impostati al valore opportuno.
         * 0xDB: Come il codice 0xDA, ma riferito allo UTC.
         * 0xDC: Alla fine del periodo di fatturazione, espresso in ora locale. In questo caso gli altri campi dell’elemento “date” devono essere impostati a 0xFF. 
         *      I campi dell’elemento “time” devono essere impostati al valore opportuno.
         * 0xDD: Come il codice 0xDC, ma riferito allo UTC.
         * 0xDE: “Periodo di Intercorrenza”, ovvero da cinque giorni prima a cinque giorni dopo la chiusura di un periodo di fatturazione.
         *      In questo caso gli altri campi dell’elemento “date” devono essere impostati a 0xFF. I campi dell’elemento “time” devono essere impostati al valore opportuno.
         * 0xDF: Come il codice 0xDE, ma riferito allo UTC.
        */
        public enum UniTSDayOfWeek
        {
            Monday = 1,
            Tuesday = 2,
            Wednesday = 3,
            Thursday = 4,
            Friday = 5,
            Saturday = 6,
            Sunday = 7,
            EveryTNom = 215,
            EveryXDaysFromMonthBeginning = 216,
            EveryXDaysFromMonthBeginning_UTC = 217,
            EveryXDaysFromMonthBeginningExceptEndOfBilling = 218,
            EveryXDaysFromMonthBeginningExceptEndOfBilling_UTC = 219,
            OnlyAtEndOfBilling = 220,
            OnlyAtEndOfBilling_UTC = 221,
            Plus5Minus5AroundEndOfBilling = 222,
            Plus5Minus5AroundEndOfBilling_UTC = 223,
        }

        #region Costanti
        private const int YEAR_UNSPECIFIED = 0xFFFF;
        private const int MONTH_UNSPECIFIED = 0xFF;
        private const int DAY_UNSPECIFIED = 0xFF;
        private const int LAST_DAY_OF_MONTH = 0XFE;
        private const int LAST2_DAY_OF_MONTH = 0XFD;
        private const int DAY_OF_WEEK_UNSPECIFIED = 0xFF;
        private const int HOUR_UNSPECIFIED = 0xFF;
        private const int MINUTE_UNSPECIFIED = 0xFF;
        private const int SECOND_UNSPECIFIED = 0xFF;
        private const int HUNDREDTHS_UNSPECIFIED = 0xFF;
        private const int UTCOFFSET_UNSPECIFIED = 0x8000;
        #endregion

        #region Campi pubblici
        [DataMember]
        public int year { get; set; }
        [DataMember]
        public int month { get; set; }
        [DataMember]
        public int day { get; set; }
        [DataMember]
        public int dayofweek { get; set; }
        [DataMember]
        public int hour { get; set; }
        [DataMember]
        public int minute { get; set; }
        [DataMember]
        public int second { get; set; }
        [DataMember]
        public int hundredths { get; set; }
        [DataMember]
        public int UTCoffset { get; set; } //in minuti
        [DataMember]
        public bool DST { get; set; }
        #endregion

        #region Costruttori
        public DlmsDateTime()
        {
            this.year = YEAR_UNSPECIFIED;
            this.month = MONTH_UNSPECIFIED;
            this.day = DAY_UNSPECIFIED;
            this.dayofweek = DAY_OF_WEEK_UNSPECIFIED;
            this.hour = HOUR_UNSPECIFIED;
            this.minute = MINUTE_UNSPECIFIED;
            this.second = SECOND_UNSPECIFIED;
            this.hundredths = HUNDREDTHS_UNSPECIFIED;
            this.UTCoffset = UTCOFFSET_UNSPECIFIED;
            //this.DST = ?
        }
        public DlmsDateTime(TimeSpan ts)
        {
            this.year = YEAR_UNSPECIFIED;
            this.month = MONTH_UNSPECIFIED;
            this.day = DAY_UNSPECIFIED;
            this.dayofweek = DAY_OF_WEEK_UNSPECIFIED;
            this.hour = ts.Hours;
            this.minute = ts.Minutes;
            this.second = ts.Seconds;
            this.hundredths = 0;
            this.UTCoffset = UTCOFFSET_UNSPECIFIED;
            //this.DST = ?
        }
        public DlmsDateTime(int year, int month, int day, UniTSDayOfWeek? dayofweek, int hour, int minute, int second, int hundredths, int UTCoffset, bool DST)
        {
            this.year = year;
            this.month = CheckValidInteger(month, 1, 12, MONTH_UNSPECIFIED);
            this.day = CheckValidInteger(day, 1, 31, DAY_UNSPECIFIED);
            if (dayofweek.HasValue)
                this.dayofweek = (int)dayofweek.Value;
            else
                this.dayofweek = DAY_OF_WEEK_UNSPECIFIED;
            this.hour = CheckValidInteger(hour, 0, 23, HOUR_UNSPECIFIED);
            this.minute = CheckValidInteger(minute, 0, 59, MINUTE_UNSPECIFIED);
            this.second = CheckValidInteger(second, 0, 59, SECOND_UNSPECIFIED);
            this.hundredths = CheckValidInteger(hundredths, 0, 99, HUNDREDTHS_UNSPECIFIED);
            this.UTCoffset = UTCoffset;
            this.DST = DST;
        }
        public DlmsDateTime(DateTime timestamp)
        {
            this.year = timestamp.Year;
            this.month = timestamp.Month;
            this.day = timestamp.Day;
            this.dayofweek = DAY_OF_WEEK_UNSPECIFIED;
            this.hour = timestamp.Hour;
            this.minute = timestamp.Minute;
            this.second = timestamp.Second;
            this.hundredths = 0;
            this.UTCoffset = UTCOFFSET_UNSPECIFIED;
        }
        public DlmsDateTime(byte[] timestamp)   //Array di BYTE come da DLMS
        {
            if (timestamp.Length == 12)
            {
                ExtractDate(timestamp.Take(5));
                ExtractTime(timestamp.Skip(5).Take(4));
                this.UTCoffset = timestamp.ElementAt(9) * 256 + timestamp.ElementAt(10);
                this.DST = ((timestamp.ElementAt(11) & 0x80) != 0);
            }
            else if (timestamp.Length == 5)
            {
                ExtractDate(timestamp);
                this.hour = HOUR_UNSPECIFIED;
                this.minute = MINUTE_UNSPECIFIED;
                this.second = SECOND_UNSPECIFIED;
                this.hundredths = HUNDREDTHS_UNSPECIFIED;
                this.UTCoffset = UTCOFFSET_UNSPECIFIED;
            }
            else if (timestamp.Length == 4)
            {
                ExtractTime(timestamp.Skip(5));
                this.year = YEAR_UNSPECIFIED;
                this.month = MONTH_UNSPECIFIED;
                this.day = DAY_UNSPECIFIED;
                this.dayofweek = DAY_OF_WEEK_UNSPECIFIED;
                this.UTCoffset = UTCOFFSET_UNSPECIFIED;
            }
            else if (timestamp.Length == 6)         //Formato ridotto terranova nato per essere UTC (ma non sempre lo è!)
            {
                this.year = timestamp.ElementAt(0) == 255 ? YEAR_UNSPECIFIED : timestamp.ElementAt(0) + 2000;
                this.month = timestamp.ElementAt(1);
                this.day = timestamp.ElementAt(2);
                this.dayofweek = DAY_OF_WEEK_UNSPECIFIED;
                this.hour = timestamp.ElementAt(3);
                this.minute = timestamp.ElementAt(4);
                this.second = timestamp.ElementAt(5);
                this.hundredths = 0;
                this.dayofweek = DAY_OF_WEEK_UNSPECIFIED;
                this.UTCoffset = UTCOFFSET_UNSPECIFIED;
            }

            else
                throw new ArgumentException("Invalid array length");
        }
        public DlmsDateTime(byte[] onlydate, byte[] onlytime)   //Due Array di BYTE come da DLMS, il primo per il Date, il secondo per il Time
        {
            if (onlydate.Length == 5 && onlytime.Length == 4)
            {
                ExtractDate(onlydate);
                ExtractTime(onlytime);
                this.UTCoffset = UTCOFFSET_UNSPECIFIED;
            }
            else
                throw new ArgumentException("Invalid array length");
        }
        public DlmsDateTime(string command_timestamp) //anno;mese;giorno;giornosettimana;ora;minuto;secondo
        {
            string[] sValues = command_timestamp.Split(';');
            if (sValues.Length != 7)
                throw new ArgumentException($"Invalid parameters number: it sould be 7, not {sValues.Length}");

            year = GetValidInteger(sValues[0], int.MinValue, int.MaxValue, YEAR_UNSPECIFIED);
            month = GetValidInteger(sValues[1], 1, 12, MONTH_UNSPECIFIED);
            day = GetValidInteger(sValues[2], 1, 31, DAY_UNSPECIFIED);
            dayofweek = GetValidInteger(sValues[3], 1, 222, DAY_OF_WEEK_UNSPECIFIED);//Potrebbe contenere una wild card
            hour = GetValidInteger(sValues[4], 0, 23, HOUR_UNSPECIFIED);
            minute = GetValidInteger(sValues[5], 0, 59, MINUTE_UNSPECIFIED);
            second = GetValidInteger(sValues[6], 0, 59, SECOND_UNSPECIFIED);

            UTCoffset = UTCOFFSET_UNSPECIFIED;
            //DST = ?
        }
        #endregion
        #region Metodi pubblici
        public DateTime? AsDateTime
        {
            get
            {
                if ((year < 2) || (year > 9998) ||
                    (month < 1) || (month > 12) ||
                    (day < 1) || day > DateTime.DaysInMonth(year, month) ||
                    (hour < 0) || (hour > 23) ||
                    (minute < 0) || (minute > 59) ||
                    (second < 0) || (second > 59) ||
                    (hundredths < 0) || (hundredths > 59))
                    return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Unspecified);
                else
                    return null;
            }
        }
        public List<byte> AsValueForDateTimeString
        {
            get
            {
                List<byte> Result = new List<byte>(13);
                Result.Add(12);
                SerializeDate(Result);
                SerializeTime(Result);
                Result.AddRange(BitConverter.GetBytes((Int16)UTCoffset).Reverse());
                Result.Add((byte)(DST ? 0x80 : 0x00));
                return Result;
            }
        }
        public List<byte> AsValueForDateString
        {
            get
            {
                List<byte> Result = new List<byte>(6);
                Result.Add(5);
                SerializeDate(Result);
                return Result;
            }
        }
        public List<byte> AsValueForTimeString
        {
            get
            {
                List<byte> Result = new List<byte>(5);
                Result.Add(4);
                SerializeTime(Result);
                return Result;
            }
        }
        public byte[] AsValueForDateType
        {
            get
            {
                List<byte> Result = new List<byte>(5);
                SerializeDate(Result);
                return Result.ToArray();
            }
        }
        public byte[] AsValueForTimeType
        {
            get
            {
                List<byte> Result = new List<byte>(4);
                SerializeTime(Result);
                return Result.ToArray();
            }
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append((year == YEAR_UNSPECIFIED) ? "FFFF" : year.ToString());
            sb.Append('/');
            sb.Append((month == MONTH_UNSPECIFIED) ? "FF" : month.ToString("00"));
            sb.Append('/');
            sb.Append((day == DAY_UNSPECIFIED) ? "FF" : day.ToString("00"));
            sb.Append('(');
            if (dayofweek == DAY_OF_WEEK_UNSPECIFIED)
                sb.Append("FF");
            else if (dayofweek == 7)
                sb.Append(((DayOfWeek)0).ToString());
            else
                sb.Append(((DayOfWeek)dayofweek).ToString());
            sb.Append(") ");
            sb.Append((hour == HOUR_UNSPECIFIED) ? "FF" : hour.ToString("00"));
            sb.Append(':');
            sb.Append((minute == MINUTE_UNSPECIFIED) ? "FF" : minute.ToString("00"));
            sb.Append(':');
            sb.Append((second == SECOND_UNSPECIFIED) ? "FF" : second.ToString("00"));
            return sb.ToString();
        }
        public byte[] ToByteArray()
        {
            List<byte> buffer = new List<byte>(12);
            SerializeDate(buffer);
            SerializeTime(buffer);
            buffer.Add((byte)(UTCoffset >> 8));
            buffer.Add((byte)UTCoffset);
            buffer.Add((byte)(DST ? 0x80 : 0));
            return buffer.ToArray();
        }

        #endregion
        #region Metodi privati

        private int GetValidInteger(string txt, int MinValue, int MaxValue, int DefaultValue)
        {
            return (int.TryParse(txt, out int tmp) && tmp >= MinValue && tmp <= MaxValue) ? tmp : DefaultValue;
        }
        private int CheckValidInteger(int v, int MinValue, int MaxValue, int DefaultValue)
        {
            return (v >= MinValue && v <= MaxValue) ? v : DefaultValue;
        }

        private void ExtractDate(IEnumerable<byte> buffer)
        {
            this.year = buffer.ElementAt(0) * 256 + buffer.ElementAt(1);
            this.month = CheckValidInteger(buffer.ElementAt(2), 1, 12, MONTH_UNSPECIFIED);
            this.day = CheckValidInteger(buffer.ElementAt(3), 1, 31, DAY_UNSPECIFIED);
            this.dayofweek = buffer.ElementAt(4);
        }
        private void ExtractTime(IEnumerable<byte> buffer)
        {
            
            this.hour = CheckValidInteger(buffer.ElementAt(0), 0, 23, HOUR_UNSPECIFIED);
            this.minute = CheckValidInteger(buffer.ElementAt(1), 0, 59, MINUTE_UNSPECIFIED);
            this.second = CheckValidInteger(buffer.ElementAt(2), 0, 59, SECOND_UNSPECIFIED);
            this.hundredths = CheckValidInteger(buffer.ElementAt(3), 0, 99, HUNDREDTHS_UNSPECIFIED);
        }
        private void SerializeDate(List<byte> buffer)
        {
            buffer.AddRange(BitConverter.GetBytes((Int16)year).Reverse());
            buffer.Add((byte)month);
            buffer.Add((byte)day);
            buffer.Add((byte)dayofweek);
        }
        private void SerializeTime(List<byte> buffer)
        {
            buffer.Add((byte)hour);
            buffer.Add((byte)minute);
            buffer.Add((byte)second);
            buffer.Add((byte)hundredths);
        }
        #endregion
    }
}
