using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace PersistentStore
{
    [DataContract]
    public class DisconnectionProfile
    {
        [DataContract]
        class TimeIntervals
        {
            [DataMember]
            Tuple<TimeSpan,TimeSpan>[] Intervals;

            public TimeIntervals(string s)
            {
                List<Tuple<TimeSpan, TimeSpan>> TempIntervals = new List<Tuple<TimeSpan, TimeSpan>>();
                if (!string.IsNullOrEmpty(s))
                {
                    string[] i = s.Split(',');
                    foreach (string item in i.Where(t => !string.IsNullOrEmpty(t)))
                    {
                        string[] ii = item.Split('-');
                        string[] orario;
                        orario = ii[0].Split(':');
                        TimeSpan a = new TimeSpan(int.Parse(orario[0]), int.Parse(orario[1]), 0);
                        orario = ii[1].Split(':');
                        TimeSpan b = new TimeSpan(int.Parse(orario[0]), int.Parse(orario[1]), 0);
                        Tuple<TimeSpan, TimeSpan> ti = new Tuple<TimeSpan, TimeSpan>(a, b);
                        TempIntervals.Add(ti);
                    }
                }
                if (TempIntervals.Count == 0)
                    TempIntervals.Add(new Tuple<TimeSpan, TimeSpan>(TimeSpan.Zero, TimeSpan.FromDays(1)));
                Intervals = TempIntervals.OrderBy(t => t.Item1).ToArray();
            }

            public override string ToString()
            {
                return string.Join(",", Intervals.Select(t => t.Item1.ToString(@"hh\:mm") + "-" + t.Item2.ToString(@"hh\:mm")));
            }

            public bool IsValidTime(TimeSpan t)
            {
                return Intervals.LastOrDefault(k => k.Item1 <= t)?.Item2 > t;
            }

            public TimeSpan GetFirstBeginAfter(TimeSpan t)
            {
                Tuple<TimeSpan, TimeSpan> ti = Intervals.FirstOrDefault(k => k.Item1 > t);
                return ti?.Item1 ?? MinValue;
            }

            public TimeSpan MinValue { get { return Intervals?.First().Item1 ?? TimeSpan.Zero; } }
        }

        [DataMember]
        private readonly string DaysR; //Forbidden Recursive Days nel formato MMDD{,MMDD}
        [DataMember]
        private readonly string DaysF; //Forbidden Fixed Days nel formato YYMMDD{,YYMMDD}
        [DataMember]
        private readonly string DaysW; //Forbidden Days of week nel formato ------- (indice 0: Domenica... 6: Sabato)
        [DataMember]
        private readonly TimeIntervals TimeHandler; //Orari in cui è consentita la chiusura nel formato HH:MM-HH:MM{,HH:MM-HH:MM} evitando di accavallare la mezzanotte

        public DisconnectionProfile(string rd, string fd, string wd, string vt)
        {
            DaysR = rd ?? string.Empty;
            DaysF = fd ?? string.Empty;
            DaysW = (wd ?? "-------").PadRight(7, '-').Substring(0, 7);
            TimeHandler = new TimeIntervals(vt);
        }

        public override string ToString()
        {
            return $"{DaysR};{DaysF};{DaysW};{TimeHandler}";
        }

        public DateTime GetFirstAvailable()
        {
            return GetFirstAvailable(DateTime.Now);
        }

        public DateTime GetFirstAvailable(DateTime timestamp)
        {
            DateTime adesso = DateTime.Now;
            DateTime maggiore = (adesso > timestamp) ? adesso : timestamp;

            //Se il giorno è sbagliato esamino l'orario altrimenti passo a cercarne il primo disponibile
            if (IsValidDay(maggiore))
            {
                //Se l'orario è giusto ho finito
                if (IsValidTime(maggiore))
                {
                    return timestamp;
                }
                //Se è sbagliato cerco un orario disponibile nel giorno
                TimeSpan NewTime = TimeHandler.GetFirstBeginAfter(maggiore.TimeOfDay);
                if (NewTime > maggiore.TimeOfDay)
                    return maggiore.Date + NewTime;
                //altrimenti non resta che cambiare giorno
            }
            return GetFirstValidDayAfter(maggiore);
        }

        private DateTime GetFirstValidDayAfter(DateTime x)
        {
            x = x.AddDays(1).Date + TimeHandler.MinValue;
            for (int i = 0; i < 1000; i++)      //Evito il possibile loop infinito: while(!IsValid(day)){day++}
            {
                if (IsValidDay(x))
                    return x;
                x += TimeSpan.FromDays(1);
            }
            //se passo di qui sono problemi!!!
            return x;
        }

        private bool IsValidTime(DateTime timestamp)
        {
            return TimeHandler.IsValidTime(timestamp.TimeOfDay);
        }

        private bool IsValidDay(DateTime timestamp)
        {
            if (DaysW[(int)timestamp.DayOfWeek] != '-')
                return false;
            string st = timestamp.ToString("yyMMdd");
            if (DaysF.Contains(st))
                return false;
            if (DaysR.Contains(st.Substring(2)))
                return false;
            return true;
        }
    }
}
