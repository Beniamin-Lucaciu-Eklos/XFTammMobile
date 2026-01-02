using System;
using ProtoBuf;

namespace SharedDataStore
{
    //---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Singolo intervallo di giorni consecutivi
    /// </summary>
    [ProtoContract(SkipConstructor = true)]
    public class DaysInterval : System.Collections.IEnumerable
    {
        const string DATE_IN_STRING_FORMAT = "yyyyMMdd";
        const string DATE_IN_STRING_FORMAT_COMPACT = "yyMMdd";
        public const char BEGIN_END_SEPARATOR = '-';

        /*
         * Aggiunto [ProtoMember(i)] per evitare possibili problemi di ordinamento dei campi 
         * durante serializzazione/deserializzazione da compilazioni diverse
         */
        [ProtoMember(1)]
        private DateTime start;

        public DateTime Start
        {
            get { return start; }
            set
            {
                if (value > start.AddDays(Duration))
                    throw new ArgumentException("Data iniziale di un intervallo superiore a quella finale");
                Duration -= (ushort)((value - start).TotalDays);
                start = value;
            }
        }
        [ProtoMember(2)]
        public ushort Duration { get; set; }

        public DateTime End
        {
            get
            {
                return start.AddDays(Duration - 1);
            }
            set
            {
                if (value < start)
                    throw new ArgumentException("Data finale di un intervallo inferiore a quella iniziale");
                Duration = (ushort)((value - start).TotalDays + 1);
            }
        }

        public DaysInterval(DateTime dtStart, DateTime dtEnd)
        {
            dtStart = dtStart.Date;
            dtEnd = dtEnd.Date;
            if (dtStart <= dtEnd)
            {
                start = dtStart;
                Duration = (ushort)((dtEnd - dtStart).TotalDays + 1);
            }
            else
            {
                start = dtEnd;
                Duration = (ushort)((dtStart - dtEnd).TotalDays + 1);
            }
        }
        public DaysInterval(DateTime dtStart, ushort usDuration)
        {
            start = dtStart.Date;
            Duration = usDuration;
        }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            for (int i = 0; i <= Duration; i++)
            {
                yield return start + TimeSpan.FromDays(i);
            }
        }

        public override string ToString()
        {
            string sBeg = start.ToString(DATE_IN_STRING_FORMAT_COMPACT);
            string sEnd = End.ToString(DATE_IN_STRING_FORMAT_COMPACT);
            return sBeg + BEGIN_END_SEPARATOR + sEnd;
        }

        public static DaysInterval Parse(string txt)
        {
            //COMPACT DATE (2020-11-16 => 201116) non retroattivamente compatibile con il prossimo secolo, rivedere nel 2099.
            //STANDARD DATE (2020-11-16 => 20201116)
            string string_format = (txt.Length == 13) ? DATE_IN_STRING_FORMAT_COMPACT : DATE_IN_STRING_FORMAT;
            int size = string_format.Length;

            DateTime dayStart = DateTime.ParseExact(txt.Substring(0, size), string_format, System.Globalization.CultureInfo.InvariantCulture);
            DateTime dayEnd = DateTime.ParseExact(txt.Substring(size + 1, size), string_format, System.Globalization.CultureInfo.InvariantCulture);

            return new DaysInterval(dayStart, dayEnd);
        }
    }
}
