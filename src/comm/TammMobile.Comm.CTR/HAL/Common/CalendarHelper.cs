using System;
using System.Collections.Generic;
using System.Globalization;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public static class CalendarHelper
    {
        [Obsolete]
        public static DateTime GetStartOfDaylightSaving(int year)
        {
            try
            {
                return TimeZone.CurrentTimeZone.GetDaylightChanges(year).Start;
            }
            catch
            {
                return DateTime.MinValue;
            }
        }

        [Obsolete]
        public static DateTime GetEndOfDaylightSaving(int year)
        {
            try
            {
                return TimeZone.CurrentTimeZone.GetDaylightChanges(year).End;
            }
            catch
            {
                return DateTime.MinValue;
            }
        }

        //Determina se la prima ora del giorno (convenzionale) indicato è in DST
        [Obsolete]
        public static bool DstDay(DateTime convdate, TimeSpan ofg)
        {
            if (ofg <= new TimeSpan(2, 0, 0))
                return (convdate > CalendarHelper.GetStartOfDaylightSaving(convdate.Year) && convdate <= CalendarHelper.GetEndOfDaylightSaving(convdate.Year)); //Elettrico
            else
                return (convdate >= CalendarHelper.GetStartOfDaylightSaving(convdate.Year) && convdate < CalendarHelper.GetEndOfDaylightSaving(convdate.Year)); //GAS
        }

        /// <summary>
        /// Calcola l'intervallo di tempo da introdurre come DST per l'anno indicato
        /// </summary>
        /// <param name="year">Anno in cui calcolare il DST</param>
        /// <returns>Quantitativo di DST per l'anno indicato</returns>
        [Obsolete]
        public static TimeSpan GetIntervalOfDaylightSaving(int year)
        {
            try
            {
                return TimeZone.CurrentTimeZone.GetDaylightChanges(year).Delta;
            }
            catch
            {
                return TimeSpan.Zero;
            }
        }

        /// <summary>
        /// Verifica se al momento del timestamp sarebbe da applicare il DST
        /// </summary>
        /// <param name="dtWithoutDST"></param>
        /// <returns></returns>
        [Obsolete]
        public static bool TimeStampInDstRange(DateTime dtWithoutDST)
        {
            return (dtWithoutDST > GetStartOfDaylightSaving(dtWithoutDST.Year) && dtWithoutDST < GetEndOfDaylightSaving(dtWithoutDST.Year));
        }

        /// <summary>
        /// Se il timestamp è in fascia di DST riporta il quantitativo di tempo di cui andrebbe modificato, 0 altrimenti
        /// </summary>
        /// <param name="timestamp">Ora da verificare</param>
        /// <returns>Quantitativo di tempo da applicare al timestamp per portarlo in regime di DST</returns>
        [Obsolete]
        public static TimeSpan GetOffsetDST(DateTime timestamp)
        {
            return (TimeStampInDstRange(timestamp)) ? GetIntervalOfDaylightSaving(timestamp.Year) : TimeSpan.Zero;
        }

        /// <summary>
        /// Ritorna l'ora attuale nel fuso passato come parametro. Viene mantenuta l'ora legale ipotizzando che valga ugualmente.
        /// </summary>
        /// <param name="timezoneOffset">Fuso orario destinazione</param>
        /// <returns>Ora attuale nel fuso destinazione </returns>
        [Obsolete]
        public static DateTime GetNowTranslatedToSite(sbyte timezoneOffset)
        {
            DateTime now = DateTime.Now;
            double localTimezoneOffset = TimeZone.CurrentTimeZone.GetUtcOffset(now).TotalHours;
            if (now.IsDaylightSavingTime())        //se in regime di ora legale ....
                localTimezoneOffset--;             //... devo ridurre di uno la differenza tra la mia ora ed il GMT
            return now.AddHours(timezoneOffset - localTimezoneOffset); //Applico la differenza di fusi all'ora attuale. L'eventuale ora legale si ripercuote sull'ora finale
        }

        /// <summary>
        /// Metodo di validazione di una data/ora senza ricorrere alle gestione delle eccezioni
        /// </summary>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="day"></param>
        /// <param name="hour"></param>
        /// <param name="minute"></param>
        /// <param name="second"></param>
        /// <returns>True se i parametri passati formano una data/ora valida (a prescindere da considerazioni di DST)</returns>
        public static bool isAValidDate(int year, int month, int day, int hour, int minute, int second)
        {
            //Il costruttore della date dime lancia due eccezioni: la ArgumentOutOfRangeException e la 
            //ArgumentException. tutto il controllo sulle date che segue è fatto per impedire che un costruttore 
            //chiamato con questi parametri lanci la ArgumentOutOfRangeException.
            //La ArgumentException invece viene lanciata quando la data costruita ha un numero di ticks pari a
            //DateTime.MinValue o a DateTime.MaxValue. Non sono in grado di calcolare questi due valori di numero
            //di tick ma so che il DateTime.MinValue corrisponde alla data 00:00:00.0000000, January 1, 0001.
            //mentre il DateTime.MaxValue corrisponde alla data  23:59:59.9999999, December 31, 9999. 
            //Quindi se faccio in modo che i numeri relativi a queste due date non passino il controllo avro'
            //evitato anche i casi che lanciano la ArgumentException. Per questo motivo giudico non valide le
            //date aventi anno 1 e anno 9999. Tanto non avro' mai date interessanti con questi anni

            //if (((year < 1) || (year > 9999)) ||
            if (((year < 2) || (year > 9998)) ||
                ((month < 1) || (month > 12)) ||
                (day < 1) || (day > DateTime.DaysInMonth(year, month)) ||
                ((hour < 0) || (hour > 23)) ||
                ((minute < 0) || (minute > 59)) ||
                ((second < 0) || (second > 59)))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Metodo di conversione tra unix Time (numero di secondi dall'1-1-1970) e DateTime in orario locale
        /// </summary>
        public static DateTime unixTimeToDateTime(int seconds)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(seconds);
        }


        /// <summary>
        /// Metodo di conversione tra DateTime in orario locale e unix Time (numero di secondi dall'1-1-1970)
        /// </summary>
        public static double DateTimeToUnixTime(DateTime date)
        {
            return date.Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
        }
    }

    public static class MillenniumTime
    {
        public static readonly DateTime START = new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        public static DateTime ToDateTime(uint mtime)
        {
            return START + TimeSpan.FromSeconds(mtime);
        }
        public static uint FromDateTime(DateTime timestamp)
        {
            //return (uint)(timestamp - START).TotalSeconds;
            return timestamp >= START ? (uint)(timestamp - START).TotalSeconds : 0;
        }
    }

    //public class TimeHelper
    //{
    //    /// <summary>
    //    /// Costruttore per la classe helper di conversione degli orari
    //    /// </summary>
    //    /// <param name="OFG">Ora fine giornata convenzionale</param>
    //    /// <param name="TMZ">Fuso orario</param>
    //    /// <param name="DST">Tipo di gestione del DST</param>
    //    public TimeHelper(TimeSpan OFG, sbyte TMZ, PersistentStore.DSTValue DST)
    //    {
    //        this.OFG = OFG;
    //        this.DST = DST;
    //        this.TMZ = TMZ;
    //        UpdateConventionalIntervalDST();
    //    }

    //    /// <summary>
    //    /// Costruttore per la classe helper di conversione degli orari
    //    /// </summary>
    //    protected TimeHelper()
    //    {
    //    }

    //    public TimeSpan OFG;
    //    //public char DST;
    //    public PersistentStore.DSTValue DST;
    //    public sbyte TMZ;

    //    /// <summary>
    //    /// Conversione da orario Standard a orario Convenzionale
    //    /// </summary>
    //    /// <param name="dtTimeStamp">Orario standard da convertire</param>
    //    /// <returns>Orario convertito in convenzionale</returns>
    //    public DateTime ConventionalTime(DateTime timestamp)
    //    {
    //        return timestamp - OFG;
    //    }

    //    /// <summary>
    //    /// Conversione da orario Convenzionale a orario Standard
    //    /// </summary>
    //    /// <param name="dtTimeStamp">Orario Convenzionale da convertire</param>
    //    /// <returns>Orario convertito in standard</returns>
    //    public DateTime StandardTime(DateTime timestamp)
    //    {
    //        return timestamp + OFG;
    //    }

    //    /// <summary>
    //    /// Orario convenzionale della fine del periodo di applicazione del DST
    //    /// </summary>
    //    public DateTime dtConventionalEndDST { get; private set; }
    //    public DateTime dtConventionalBeginGasDST { get; private set; }
    //    public DateTime dtFirstDSTShift { get; private set; }   //Questo campo è utilizzato per assegnare il corretto slot alla prima trace con ora legale
    //    private void UpdateConventionalIntervalDST()
    //    {
    //        switch (DST)
    //        {
    //            case PersistentStore.DSTValue.Europe:
    //                dtConventionalBeginGasDST = CalendarHelper.GetStartOfDaylightSaving(DateTime.Today.Year) - OFG;
    //                dtConventionalEndDST = CalendarHelper.GetEndOfDaylightSaving(DateTime.Today.Year) - OFG;
    //                dtFirstDSTShift = CalendarHelper.GetStartOfDaylightSaving(DateTime.Today.Year) + CalendarHelper.GetIntervalOfDaylightSaving(DateTime.Today.Year);
    //                break;
    //            default:
    //                dtConventionalBeginGasDST = DateTime.MaxValue;
    //                dtConventionalEndDST = DateTime.MaxValue;
    //                dtFirstDSTShift = DateTime.MaxValue;
    //                break;
    //        }
    //    }

    //    /// <summary>
    //    /// Orario con eventuale shift dovuto al DST
    //    /// </summary>
    //    /// <param name="dtTimeStamp">Orario privo di DST</param>
    //    /// <returns>Orario con DST</returns>
    //    /// <remarks>Usato solo nel FIO</remarks>
    //    public DateTime TimeWithDST(DateTime dtTimeStamp)
    //    {
    //        return dtTimeStamp + DstForDevice(dtTimeStamp);
    //    }

    //    /// <summary>
    //    /// Determina lo shift orario da applicare (se dovuto) per il passaggio al DST. Tiene in considerazione il tipo di gestione di DST.
    //    /// </summary>
    //    /// <param name="timestamp">Orario privo di DST</param>
    //    /// <returns>Shift da applicare</returns>
    //    public TimeSpan DstForDevice(DateTime timestamp) //[DST]
    //    {
    //        switch (DST)
    //        {
    //            case PersistentStore.DSTValue.Europe:
    //                return CalendarHelper.GetOffsetDST(timestamp);
    //            default:
    //                return TimeSpan.Zero;
    //        }
    //    }

    //    /// <summary>
    //    /// Determina se il giorno convenzionale indicato comincia in regime di DST
    //    /// </summary>
    //    /// <param name="timestamp">Data da verificare</param>
    //    /// <returns>True se in regime di DST</returns>
    //    public bool DstDay(DateTime convdate)
    //    {
    //        return IsDST(convdate.Date);
    //    }

    //    /// <summary>
    //    /// Determina se l'orario convenzionale indicato è in DST
    //    /// </summary>
    //    /// <param name="timestamp">Orario da verificare</param>
    //    /// <returns>True se in regime di DST</returns>
    //    public bool IsDST(DateTime convTimestamp)
    //    {
    //        return (convTimestamp > dtConventionalBeginGasDST && convTimestamp < (dtConventionalEndDST - TimeSpan.FromHours(1))); //L'EndDST è riportato alle 03.00 ma, in ora CET standard (non DST), finisce alle 02.00
    //    }

    //    /// <summary>
    //    /// Conversione dell'ora del SAC in orario del dispositivo. Tiene conto dell'eventuale DST in vigore sul dispositivo
    //    /// </summary>
    //    /// <param name="dtTimeStampSAC">Orario del SAC</param>
    //    /// <returns>Orario del dispositivo</returns>
    //    public DateTime ConvertToDeviceTime(DateTime dtTimeStampSAC)
    //    {
    //        //Questa versione tiene conto del DST sul dispositivo
    //        DateTime dtOrarioDevice = dtTimeStampSAC.ToUniversalTime().AddHours(TMZ);
    //        return dtOrarioDevice + DstForDevice(dtOrarioDevice);
    //        //La seguente vecchia versione non ne teneva conto
    //        //return dtTimeStampSAC.ToUniversalTime().AddHours(TMZ);
    //    }
    //    //Non usato: servirebbe solo per sincronizzare l'orologio
    //    //public DateTime ConvertToSacTime(DateTime dtTimeStampDevice)
    //    //{
    //    //    DateTime dtUtcTime = new DateTime((dtTimeStampDevice - TimeSpan.FromHours(TMZ)).Ticks, DateTimeKind.Utc);
    //    //    return System.TimeZone.CurrentTimeZone.ToLocalTime(dtUtcTime);
    //    //}

    //    /// <summary>
    //    /// Determinazione orario UTC del dispositivo
    //    /// </summary>
    //    /// <param name="timestamp">Orario riportato dal dispositivo</param>
    //    /// <returns>tesso orario in formato UTC</returns>
    //    public DateTime GetUTC(DateTime timestamp)
    //    {
    //        return timestamp - TimeSpan.FromHours(TMZ) - DstForDevice(timestamp);
    //    }
    //}
    public class TimeZoneHelper
    {
        public readonly static TimeSpan OFG_STANDARD_GAS = new TimeSpan(6, 0, 0);
        public readonly static TimeSpan OFG_STANDARD_ELE = new TimeSpan(0, 0, 0);

        readonly List<string> ZONE = new List<string>() {
                "Morocco Standard Time",             //0	 (UTC) Casablanca
                "UTC",                               //1	 (UTC) Coordinated Universal Time
                "GMT Standard Time",                 //2	 (UTC) Dublin, Edinburgh, Lisbon, London
                "Greenwich Standard Time",           //3	 (UTC) Monrovia, Reykjavik
                "W. Europe Standard Time",           //4	 (UTC+01:00) Amsterdam, Berlin, Bern, Rome, Stockholm, Vienna
                "Central Europe Standard Time",      //5	 (UTC+01:00) Belgrade, Bratislava, Budapest, Ljubljana, Prague
                "Romance Standard Time",             //6	 (UTC+01:00) Brussels, Copenhagen, Madrid, Paris
                "Central European Standard Time",    //7	 (UTC+01:00) Sarajevo, Skopje, Warsaw, Zagreb
                "W. Central Africa Standard Time",   //8	 (UTC+01:00) West Central Africa
                "Namibia Standard Time",             //9	 (UTC+01:00) Windhoek
                "Jordan Standard Time",              //10	 (UTC+02:00) Amman
                "GTB Standard Time",                 //11	 (UTC+02:00) Athens, Bucharest
                "Middle East Standard Time",         //12	 (UTC+02:00) Beirut
                "Egypt Standard Time",               //13	 (UTC+02:00) Cairo
                "Syria Standard Time",               //14	 (UTC+02:00) Damascus
                "E. Europe Standard Time",           //15	 (UTC+02:00) E. Europe
                "South Africa Standard Time",        //16	 (UTC+02:00) Harare, Pretoria
                "FLE Standard Time",                 //17	 (UTC+02:00) Helsinki, Kyiv, Riga, Sofia, Tallinn, Vilnius
                "Turkey Standard Time",              //18	 (UTC+02:00) Istanbul
                "Israel Standard Time",              //19	 (UTC+02:00) Jerusalem
                "Kaliningrad Standard Time",         //20	 (UTC+02:00) Kaliningrad (RTZ 1)
                "Libya Standard Time",               //21	 (UTC+02:00) Tripoli
                "Arabic Standard Time",              //22	 (UTC+03:00) Baghdad
                "Arab Standard Time",                //23	 (UTC+03:00) Kuwait, Riyadh
                "Belarus Standard Time",             //24	 (UTC+03:00) Minsk
                "Russian Standard Time",             //25	 (UTC+03:00) Moscow, St. Petersburg, Volgograd (RTZ 2)
                "E. Africa Standard Time",           //26	 (UTC+03:00) Nairobi
                "Iran Standard Time",                //27	 (UTC+03:30) Tehran
                "Arabian Standard Time",             //28	 (UTC+04:00) Abu Dhabi, Muscat
                "Azerbaijan Standard Time",          //29	 (UTC+04:00) Baku
                "Russia Time Zone 3",                //30	 (UTC+04:00) Izhevsk, Samara (RTZ 3)
                "Mauritius Standard Time",           //31	 (UTC+04:00) Port Louis
                "Georgian Standard Time",            //32	 (UTC+04:00) Tbilisi
                "Caucasus Standard Time",            //33	 (UTC+04:00) Yerevan
                "Afghanistan Standard Time",         //34	 (UTC+04:30) Kabul
                "West Asia Standard Time",           //35	 (UTC+05:00) Ashgabat, Tashkent
                "Ekaterinburg Standard Time",        //36	 (UTC+05:00) Ekaterinburg (RTZ 4)
                "Pakistan Standard Time",            //37	 (UTC+05:00) Islamabad, Karachi
                "India Standard Time",               //38	 (UTC+05:30) Chennai, Kolkata, Mumbai, New Delhi
                "Sri Lanka Standard Time",           //39	 (UTC+05:30) Sri Jayawardenepura
                "Nepal Standard Time",               //40	 (UTC+05:45) Kathmandu
                "Central Asia Standard Time",        //41	 (UTC+06:00) Astana
                "Bangladesh Standard Time",          //42	 (UTC+06:00) Dhaka
                "N. Central Asia Standard Time",     //43	 (UTC+06:00) Novosibirsk (RTZ 5)
                "Myanmar Standard Time",             //44	 (UTC+06:30) Yangon (Rangoon)
                "SE Asia Standard Time",             //45	 (UTC+07:00) Bangkok, Hanoi, Jakarta
                "North Asia Standard Time",          //46	 (UTC+07:00) Krasnoyarsk (RTZ 6)
                "China Standard Time",               //47	 (UTC+08:00) Beijing, Chongqing, Hong Kong, Urumqi
                "North Asia East Standard Time",     //48	 (UTC+08:00) Irkutsk (RTZ 7)
                "Singapore Standard Time",           //49	 (UTC+08:00) Kuala Lumpur, Singapore
                "W. Australia Standard Time",        //50	 (UTC+08:00) Perth
                "Taipei Standard Time",              //51	 (UTC+08:00) Taipei
                "Ulaanbaatar Standard Time",         //52	 (UTC+08:00) Ulaanbaatar
                "Tokyo Standard Time",               //53	 (UTC+09:00) Osaka, Sapporo, Tokyo
                "Korea Standard Time",               //54	 (UTC+09:00) Seoul
                "Yakutsk Standard Time",             //55	 (UTC+09:00) Yakutsk (RTZ 8)
                "Cen. Australia Standard Time",      //56	 (UTC+09:30) Adelaide
                "AUS Central Standard Time",         //57	 (UTC+09:30) Darwin
                "E. Australia Standard Time",        //58	 (UTC+10:00) Brisbane
                "AUS Eastern Standard Time",         //59	 (UTC+10:00) Canberra, Melbourne, Sydney
                "West Pacific Standard Time",        //60	 (UTC+10:00) Guam, Port Moresby
                "Tasmania Standard Time",            //61	 (UTC+10:00) Hobart
                "Magadan Standard Time",             //62	 (UTC+10:00) Magadan
                "Vladivostok Standard Time",         //63	 (UTC+10:00) Vladivostok, Magadan (RTZ 9)
                "Russia Time Zone 10",               //64	 (UTC+11:00) Chokurdakh (RTZ 10)
                "Central Pacific Standard Time",     //65	 (UTC+11:00) Solomon Is., New Caledonia
                "Russia Time Zone 11",               //66	 (UTC+12:00) Anadyr, Petropavlovsk-Kamchatsky (RTZ 11)
                "New Zealand Standard Time",         //67	 (UTC+12:00) Auckland, Wellington
                "UTC+12",                            //68	 (UTC+12:00) Coordinated Universal Time+12
                "Fiji Standard Time",                //69	 (UTC+12:00) Fiji
                "Kamchatka Standard Time",           //70	 (UTC+12:00) Petropavlovsk-Kamchatsky - Old
                "Tonga Standard Time",               //71	 (UTC+13:00) Nuku'alofa
                "Samoa Standard Time",               //72	 (UTC+13:00) Samoa
                "Line Islands Standard Time",        //73	 (UTC+14:00) Kiritimati Island
                "Azores Standard Time",              //74	 (UTC-01:00) Azores
                "Cape Verde Standard Time",          //75	 (UTC-01:00) Cabo Verde Is.
                "UTC-02",                            //76	 (UTC-02:00) Coordinated Universal Time-02
                "Mid-Atlantic Standard Time",        //77	 (UTC-02:00) Mid-Atlantic - Old
                "E. South America Standard Time",    //78	 (UTC-03:00) Brasilia
                "Argentina Standard Time",           //79	 (UTC-03:00) Buenos Aires
                "SA Eastern Standard Time",          //80	 (UTC-03:00) Cayenne, Fortaleza
                "Greenland Standard Time",           //81	 (UTC-03:00) Greenland
                "Montevideo Standard Time",          //82	 (UTC-03:00) Montevideo
                "Bahia Standard Time",               //83	 (UTC-03:00) Salvador
                "Newfoundland Standard Time",        //84	 (UTC-03:30) Newfoundland
                "Paraguay Standard Time",            //85	 (UTC-04:00) Asuncion
                "Atlantic Standard Time",            //86	 (UTC-04:00) Atlantic Time (Canada)
                "Central Brazilian Standard Time",   //87	 (UTC-04:00) Cuiaba
                "SA Western Standard Time",          //88	 (UTC-04:00) Georgetown, La Paz, Manaus, San Juan
                "Pacific SA Standard Time",          //89	 (UTC-04:00) Santiago
                "Venezuela Standard Time",           //90	 (UTC-04:30) Caracas
                "SA Pacific Standard Time",          //91	 (UTC-05:00) Bogota, Lima, Quito, Rio Branco
                "Eastern Standard Time",             //92	 (UTC-05:00) Eastern Time (US & Canada)
                "US Eastern Standard Time",          //93	 (UTC-05:00) Indiana (East)
                "Central America Standard Time",     //94	 (UTC-06:00) Central America
                "Central Standard Time",             //95	 (UTC-06:00) Central Time (US & Canada)
                "Central Standard Time (Mexico)",    //96	 (UTC-06:00) Guadalajara, Mexico City, Monterrey
                "Canada Central Standard Time",      //97	 (UTC-06:00) Saskatchewan
                "US Mountain Standard Time",         //98	 (UTC-07:00) Arizona
                "Mountain Standard Time (Mexico)",   //99	 (UTC-07:00) Chihuahua, La Paz, Mazatlan
                "Mountain Standard Time",            //100	 (UTC-07:00) Mountain Time (US & Canada)
                "Pacific Standard Time (Mexico)",    //101	 (UTC-08:00) Baja California
                "Pacific Standard Time",             //102	 (UTC-08:00) Pacific Time (US & Canada)
                "Alaskan Standard Time",             //103	 (UTC-09:00) Alaska
                "Hawaiian Standard Time",            //104	 (UTC-10:00) Hawaii
                "UTC-11",                            //105	 (UTC-11:00) Coordinated Universal Time-11
                "Dateline Standard Time",            //106	 (UTC-12:00) International Date Line West
        };

        public enum Zone
        {
            UTC = 1,
            Greenwich_Standard_Time = 3,
            West_Europe_Standard_Time = 4,
            Central_Europe_Standard_Time = 5,
            East_Europe_Standard_Time = 6,
            Libya_Standard_Time = 19,
            China_Standard_Time = 44,
        }

        public TimeZoneInfo Remote { get; protected set; }
        public TimeZoneInfo Device { get; protected set; }
        public TimeSpan OFG { get; protected set; }
        public Zone RemoteZoneCode { get; protected set; }
        public sbyte TMZ
        {
            get
            {
                return (sbyte)(Remote.BaseUtcOffset.Ticks / TimeSpan.FromHours(1).Ticks);
            }
        }

        /// <summary>
        /// Costruttore per la classe helper di conversione degli orari
        /// </summary>
        /// <param name="OFG">Ora fine giornata convenzionale</param>
        /// <param name="TMZ">Indice per identificare la ZoneId</param>
        /// <param name="DST">Tipo di gestione del DST da parte del dispositivo</param>
        public TimeZoneHelper()
        {
            SetParameters(OFG_STANDARD_GAS, Zone.West_Europe_Standard_Time, true);   //per default ora gas e timezonde dell'europa dell'ovest
        }

        public TimeZoneHelper(TimeSpan OFG, Zone ZoneCode, bool DSTAutomaticHandling)
        {
            SetParameters(OFG, ZoneCode, DSTAutomaticHandling);
        }
        /// <summary>
        /// Parametri di configurazione per le conversioni orarie
        /// </summary>
        /// <param name="OFG">Ora fine giornata convenzionale</param>
        /// <param name="TMZ">Indicazione della TimeZoneInfo da seguire per il luogo in cui è posto il Meter(è un indice per recuperare la TimeZoneInfo)</param>
        /// <param name="DST">Indicazione se il Meter ha il DST disabilitato o se segue quello della TimeZoneInfo (per ora non prevedo ne possa seguire un altro)</param>
        /// <returns>False se il TMZ non ha permesso di identificare la TimeZoneInfo</returns>
        private bool SetParameters(TimeSpan OFG, Zone ZoneCode, bool AutomaticHandleOfDST)
        {
            this.OFG = OFG;
            this.RemoteZoneCode = ZoneCode;
            //string sZoneId = ElencoZone[ZoneCode]; //<-- Può generare eccezione nel caso che la zona non sia elencata, ma in fondo, va bene così
            string sZoneId = ZONE[(int)ZoneCode];

            Remote = TimeZoneInfo.FindSystemTimeZoneById(sZoneId);
            //RemoteConventional = TimeZoneInfo.CreateCustomTimeZone(Remote.Id + " Conventional", Remote.BaseUtcOffset - OFG, Remote.DisplayName + " Conventional", Remote.DisplayName + " Conventional", "", Remote.GetAdjustmentRules());
            //Device = TimeZoneInfo.CreateCustomTimeZone(Remote.Id + " Device", Remote.BaseUtcOffset, Remote.DisplayName + " Device", Remote.DisplayName + " Device", Remote.DisplayName + " Device DST", Remote.GetAdjustmentRules(), DST == PersistentStore.DSTValue.Disabled);
            Device = TimeZoneInfo.CreateCustomTimeZone(Remote.Id + " Device", Remote.BaseUtcOffset, Remote.DisplayName + " Device", Remote.StandardName + " Device", Remote.DaylightName + " Device", Remote.GetAdjustmentRules(), !AutomaticHandleOfDST);
            return true;
        }

        public void SetDeviceToUTC()
        {
            Device = TimeZoneInfo.FindSystemTimeZoneById("UTC");
        }

        public DateTimeOffset ConvertRemoteToConventionalTime(DateTimeOffset RemoteTimeStamp)
        {
            return new DateTimeOffset(RemoteTimeStamp.DateTime - OFG, Remote.GetUtcOffset(RemoteTimeStamp) - OFG);
        }
        public DateTimeOffset ConvertConventionalToRemoteTime(DateTimeOffset ConventionalTimeStamp)
        {
            return new DateTimeOffset(ConventionalTimeStamp.DateTime + OFG, Remote.GetUtcOffset(ConventionalTimeStamp) + OFG);
        }

        public DateTime ConvertRemoteToDeviceTime(DateTime RemoteTimeStamp)
        {
            try
            {
                return TimeZoneInfo.ConvertTime(new DateTime(RemoteTimeStamp.Ticks, DateTimeKind.Unspecified), Remote, Device);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }
        public DateTime ConvertRemoteToConventionalTime(DateTime RemoteTimeStamp)
        {
            return new DateTime(RemoteTimeStamp.Ticks, DateTimeKind.Unspecified) - OFG;
        }
        public DateTime ConvertConventionalToRemoteTime(DateTime ConventionalTimeStamp)
        {
            return new DateTime(ConventionalTimeStamp.Ticks, DateTimeKind.Unspecified) + OFG;
        }
        public DateTime ConvertConventionalToDeviceTime(DateTime ConventionalTimeStamp)
        {
            try
            {
                return TimeZoneInfo.ConvertTime(new DateTime(ConventionalTimeStamp.Ticks + OFG.Ticks, DateTimeKind.Unspecified), Remote, Device);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        //public DateTime ConventionalTime(DateTime timestamp)   -> ConvertRemoteToConventional §§

        //public DateTime StandardTime(DateTime timestamp)       -> ConvertConventionalToRemote §§

        /// <summary>
        /// Orario convenzionale della fine del periodo di applicazione del DST
        /// </summary>
        //public DateTime dtConventionalEndDST { get; private set; }
        /// <summary>
        /// Orario convenzionale dell'inizio del periodo di applicazione del DST
        /// </summary>
        //public DateTime dtConventionalBeginGasDST { get; private set; }
        /// <summary>
        /// Valore è utilizzato per assegnare il corretto slot alla prima trace con ora legale
        /// </summary>
        public DateTime dtFirstDSTShift { get; private set; }

        public bool IsRemoteDst(DateTime timeRemote)
        {
            return Remote.IsDaylightSavingTime(new DateTime(timeRemote.Ticks, DateTimeKind.Unspecified));
        }

        public bool IsDeviceDst(DateTime timeDevice)
        {
            return Device.IsDaylightSavingTime(new DateTime(timeDevice.Ticks, DateTimeKind.Unspecified));
        }

        //public bool IsDeviceAmbiguous(DateTime timeDevice)
        //{
        //    return Device.IsAmbiguousTime(timeDevice);
        //}
        //public bool IsDeviceInvalid(DateTime timeDevice)
        //{
        //    return Device.IsInvalidTime(timeDevice);
        //}

        //private void UpdateConventionalIntervalDST()
        //{
        //    //Spero dipotere fare a meno di queste grandezze §§
        //    int Year = DateTime.Now.Year;
        //    TimeZoneInfo.AdjustmentRule adjustmentRule = GetAdjustment(Remote.GetAdjustmentRules(), Year);
        //    dtConventionalBeginGasDST = adjustmentRule.DaylightTransitionStart.IsFixedDateRule
        //        ? new DateTime(Year, adjustmentRule.DaylightTransitionStart.Month, adjustmentRule.DaylightTransitionStart.Day)
        //        : GetTransitionInfo(adjustmentRule.DaylightTransitionStart, Year);
        //    dtConventionalBeginGasDST += adjustmentRule.DaylightTransitionStart.TimeOfDay.TimeOfDay - OFG;

        //    dtConventionalEndDST = adjustmentRule.DaylightTransitionEnd.IsFixedDateRule
        //         ? new DateTime(Year, adjustmentRule.DaylightTransitionEnd.Month, adjustmentRule.DaylightTransitionEnd.Day)
        //         : GetTransitionInfo(adjustmentRule.DaylightTransitionEnd, Year);
        //    dtConventionalEndDST += adjustmentRule.DaylightTransitionEnd.TimeOfDay.TimeOfDay - OFG;

        //    dtFirstDSTShift = dtConventionalBeginGasDST + OFG + adjustmentRule.DaylightDelta;
        //}

        //private static TimeZoneInfo.AdjustmentRule GetAdjustment(TimeZoneInfo.AdjustmentRule[] adjustments, int year)
        //{
        //    // Iterate adjustment rules for time zone 
        //    foreach (TimeZoneInfo.AdjustmentRule adjustment in adjustments)
        //    {
        //        // Determine if this adjustment rule covers year desired 
        //        if (adjustment.DateStart.Year <= year && adjustment.DateEnd.Year >= year)
        //            return adjustment;
        //    }
        //    return null;
        //}

        //private static DateTime GetTransitionInfo(TimeZoneInfo.TransitionTime transition, int year)
        //{
        //    // For non-fixed date rules, get local calendar
        //    Calendar cal = CultureInfo.CurrentCulture.Calendar;
        //    // Get first day of week for transition 
        //    // For example, the 3rd week starts no earlier than the 15th of the month 
        //    int startOfWeek = transition.Week * 7 - 6;
        //    // What day of the week does the month start on? 
        //    int firstDayOfWeek = (int)cal.GetDayOfWeek(new DateTime(year, transition.Month, 1));
        //    // Determine how much start date has to be adjusted 
        //    int transitionDay;
        //    int changeDayOfWeek = (int)transition.DayOfWeek;

        //    if (firstDayOfWeek <= changeDayOfWeek)
        //        transitionDay = startOfWeek + (changeDayOfWeek - firstDayOfWeek);
        //    else
        //        transitionDay = startOfWeek + (7 - firstDayOfWeek + changeDayOfWeek);

        //    // Adjust for months with no fifth week 
        //    if (transitionDay > cal.GetDaysInMonth(year, transition.Month))
        //        transitionDay -= 7;

        //    return new DateTime(year, transition.Month, transitionDay);
        //}

        /// <summary>
        /// Determina se il giorno convenzionale indicato comincia in regime di DST
        /// </summary>
        /// <param name="timestamp">Data da verificare</param>
        /// <returns>True se in regime di DST</returns>
        public bool DstRemoteDay(DateTime convdate)
        {
            return Remote.IsDaylightSavingTime(new DateTime(convdate.Date.Ticks, DateTimeKind.Unspecified));
        }

        /// <summary>
        /// Determina se il giorno convenzionale indicato comincia in regime di DST
        /// </summary>
        /// <param name="timestamp">Data da verificare</param>
        /// <returns>True se in regime di DST</returns>
        public bool DstConventionalDay(DateTime convdate)
        {
            DateTime remoteTime = ConvertConventionalToRemoteTime(convdate.Date);
            return Remote.IsDaylightSavingTime(remoteTime);
        }

        ///// <summary>
        ///// Determina se l'orario convenzionale indicato è in DST
        ///// </summary>
        ///// <param name="timestamp">Orario da verificare</param>
        ///// <returns>True se in regime di DST</returns>
        //public bool IsDST(DateTime convTimestamp)
        //{
        //    return (convTimestamp > dtConventionalBeginGasDST && convTimestamp < (dtConventionalEndDST - TimeSpan.FromHours(1))); //L'EndDST è riportato alle 03.00 ma, in ora CET standard (non DST), finisce alle 02.00
        //}

        public DateTime ConventionalNow
        {
            get
            {
                return ConvertRemoteToConventionalTime(ConvertLocalToRemoteTime(DateTime.Now));
            }
        }

        /// <summary>
        /// Conversione dell'ora del SAC in orario del dispositivo. Tiene conto dell'eventuale DST in vigore sul dispositivo
        /// </summary>
        /// <param name="dtTimeStampSAC">Orario del SAC</param>
        /// <returns>Orario del dispositivo</returns>
        public DateTime ConvertLocalToDeviceTime(DateTime dtTimeStampSAC)
        {
            try
            {
                return TimeZoneInfo.ConvertTime(dtTimeStampSAC, Device);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Conversione dell'ora del SAC in orario del dispositivo. Tiene conto dell'eventuale DST in vigore sul dispositivo
        /// </summary>
        /// <param name="dtTimeStampSAC">Orario del SAC</param>
        /// <returns>Orario del dispositivo</returns>
        public DateTime ConvertLocalToRemoteTime(DateTime dtTimeStampSAC)
        {
            try
            {
                return TimeZoneInfo.ConvertTime(dtTimeStampSAC, Remote);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Determinazione orario UTC del dispositivo
        /// </summary>
        /// <param name="timestamp">Orario riportato dal dispositivo</param>
        /// <returns>tesso orario in formato UTC</returns>
        public DateTime ConvertDeviceToUTC(DateTime timestamp)
        {
            try
            {
                return TimeZoneInfo.ConvertTimeToUtc(new DateTime(timestamp.Ticks, DateTimeKind.Unspecified), Device);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Determinazione orario UTC del remoto
        /// </summary>
        /// <param name="timestamp">Orario in formato remoto</param>
        /// <returns>Stesso orario in formato UTC</returns>
        public DateTime ConvertRemoteToUTC(DateTime timestamp)
        {
            try
            {
                return TimeZoneInfo.ConvertTimeToUtc(new DateTime(timestamp.Ticks, DateTimeKind.Unspecified), Remote);
            }
            catch (Exception ex)
            {
                //Gabriele 30/03/2015: gestione "brutale" dell'errore nella conversione ad UTC di un orario che non esiste. 
                //Errore provocato dal cambio a ora legale, con ricezione di un evento con data compresa fra le 2 e le 3 AM del giorno 29/03/2015
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Determinazione orario UTC del dispositivo
        /// </summary>
        /// <param name="timestamp">Orario riportato dal dispositivo</param>
        /// <returns>tesso orario in formato UTC</returns>
        public DateTime ConvertUTCToRemoteTime(DateTime timestamp)
        {
            try
            {
                return TimeZoneInfo.ConvertTimeFromUtc(new DateTime(timestamp.Ticks, DateTimeKind.Utc), Remote);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Conversione ora del dispositivo in orario Remoto (aggiustamento dell'eventuale diversa gestione dell'ora legale)
        /// </summary>
        /// <param name="timestamp">Orario riportato dal dispositivo</param>
        /// <returns>Stesso orario in formato Remoto</returns>
        public DateTime ConvertDeviceToRemoteTime(DateTime timestamp_D)
        {
            try
            {
                return TimeZoneInfo.ConvertTime(new DateTime(timestamp_D.Ticks, DateTimeKind.Unspecified), Device, Remote);
            }
            catch (Exception ex)
            {
                // vedi commento nel metodo ConvertRemoteToUTC
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Conversione ora del dispositivo in orario convenzionale Remoto
        /// </summary>
        /// <param name="timestamp">Orario riportato dal dispositivo</param>
        /// <returns>Stesso orario in formato Convenzionale Remoto</returns>
        public DateTime ConvertDeviceToConventionalTime(DateTime timestamp_D)
        {
            return ConvertRemoteToConventionalTime(ConvertDeviceToRemoteTime(timestamp_D));
        }
    }

    public static class TimeZoneExtensions
    {
        /// <summary>
        /// Gets the Daylight Savings Time start date for the given year.
        /// </summary>
        /// <param name="adjustmentRule"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public static DateTime GetDaylightTransitionStartForYear(this TimeZoneInfo timeZoneInfo, int year)
        {
            TimeZoneInfo.AdjustmentRule adjustmentRule = timeZoneInfo.GetAdjustmentRuleForYear(year);
            return adjustmentRule.GetDaylightTransitionStartForYear(year);
        }


        /// <summary>
        /// Gets the TimeZoneInfo.AdjustmentRule in effect for the given year.
        /// </summary>
        /// <param name="timeZoneInfo"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public static TimeZoneInfo.AdjustmentRule GetAdjustmentRuleForYear(this TimeZoneInfo timeZoneInfo, int year)
        {
            TimeZoneInfo.AdjustmentRule[] adjustments = timeZoneInfo.GetAdjustmentRules();
            foreach (TimeZoneInfo.AdjustmentRule adjustment in adjustments)
            {
                // Determine if this adjustment rule covers year desired 
                if (adjustment.DateStart.Year <= year && adjustment.DateEnd.Year >= year)
                {
                    return adjustment;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the Daylight Savings Time start date for the given year.
        /// </summary>
        /// <param name="adjustmentRule"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public static DateTime GetDaylightTransitionStartForYear(this TimeZoneInfo.AdjustmentRule adjustmentRule, int year)
        {
            return adjustmentRule.DaylightTransitionStart.GetDateForYear(year);
        }

        /// <summary>
        /// Gets the Daylight Savings Time end date for the given year.
        /// </summary>
        /// <param name="adjustmentRule"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public static DateTime GetDaylightTransitionEndForYear(this TimeZoneInfo.AdjustmentRule adjustmentRule, int year)
        {
            return adjustmentRule.DaylightTransitionEnd.GetDateForYear(year);
        }

        /// <summary>
        /// Gets the date of the transition for the given year.
        /// </summary>
        /// <param name="transitionTime"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public static DateTime GetDateForYear(this TimeZoneInfo.TransitionTime transitionTime, int year)
        {
            if (transitionTime.IsFixedDateRule)
            {
                return GetFixedDateRuleDate(transitionTime, year);
            }
            else
            {
                return GetFloatingDateRuleDate(transitionTime, year);
            }
        }

        private static DateTime GetFixedDateRuleDate(TimeZoneInfo.TransitionTime transitionTime, int year)
        {
            return new DateTime(year,
                               transitionTime.Month,
                               transitionTime.Day,
                               transitionTime.TimeOfDay.Hour,
                               transitionTime.TimeOfDay.Minute,
                               transitionTime.TimeOfDay.Second,
                               DateTimeKind.Unspecified);
        }

        private static DateTime GetFloatingDateRuleDate(TimeZoneInfo.TransitionTime transitionTime, int year)
        {
            // For non-fixed date rules, get local calendar
            Calendar localCalendar = CultureInfo.CurrentCulture.Calendar;

            // Get first day of week for transition
            // For example, the 3rd week starts no earlier than the 15th of the month
            int startOfWeek = transitionTime.Week * 7 - 6;

            // What day of the week does the month start on?
            int firstWeedayOfMonth = (int)localCalendar.GetDayOfWeek(new DateTime(year, transitionTime.Month, 1));

            // Determine how much start date has to be adjusted
            int transitionDay;
            int changeDayOfWeek = (int)transitionTime.DayOfWeek;
            if (firstWeedayOfMonth <= changeDayOfWeek)
                transitionDay = startOfWeek + (changeDayOfWeek - firstWeedayOfMonth);
            else
                transitionDay = startOfWeek + (7 - firstWeedayOfMonth + changeDayOfWeek);

            // Adjust for months with no fifth week
            if (transitionDay > localCalendar.GetDaysInMonth(year, transitionTime.Month))
                transitionDay -= 7;

            return new DateTime(year,
                       transitionTime.Month,
                       transitionDay,
                       transitionTime.TimeOfDay.Hour,
                       transitionTime.TimeOfDay.Minute,
                       transitionTime.TimeOfDay.Second,
                       DateTimeKind.Unspecified);
        }
    }
}
