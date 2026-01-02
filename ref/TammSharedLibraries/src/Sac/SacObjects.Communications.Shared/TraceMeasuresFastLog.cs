using PersistentStore.FileStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications
{
    public class TraceMeasuresFastLog
    {
        private class LastTimestampReadFromLog
        {
            public DateTime MainLine;
            public DateTime ReserveLine;
        }

        private static Dictionary<string, LastTimestampReadFromLog> LastReadFromLog;

        //private object _syncRoot = new object();
        static System.Timers.Timer TimeToSave;

        static TraceMeasuresFastLog()
        {
            Load();
        }
        private static void SaveRequest()
        {
            if (TimeToSave == null)
            {
                TimeToSave = new System.Timers.Timer();
                TimeToSave.AutoReset = false;
                TimeToSave.Interval = TimeSpan.FromMinutes(15).TotalMilliseconds;
                TimeToSave.Elapsed += new System.Timers.ElapsedEventHandler((sender, e) => OnTimeToSaveEvent(sender, e));
                TimeToSave.Start();
            }
        }

        private static void OnTimeToSaveEvent(object source, System.Timers.ElapsedEventArgs e)
        {
            Save();
            TimeToSave = null;
        }

        private static void Load()
        {
            LastReadFromLog = FileOperations.Gotcha<Dictionary<string, LastTimestampReadFromLog>>("LastReadTimestampFromLog.xml");
        }
        private static void Save()
        {
            FileOperations.Setcha<Dictionary<string, LastTimestampReadFromLog>>(LastReadFromLog, "LastReadTimestampFromLog.xml");
        }

        public static DateTime GetLastTimestampReadFromLog(string Id, bool MainLine)
        {
            LastTimestampReadFromLog tmp;
            if (LastReadFromLog.TryGetValue(Id, out tmp))
                return (MainLine) ? tmp.MainLine : tmp.ReserveLine;
            return DateTime.MinValue;
        }

        public static void SetLastTimestampReadFromLog(string Id, DateTime Timestamp, bool MainLine)
        {
            LastTimestampReadFromLog tmp;
            if (!LastReadFromLog.TryGetValue(Id, out tmp))
            {
                tmp = new LastTimestampReadFromLog();
                LastReadFromLog.Add(Id, tmp);
            }
            if (MainLine)
                tmp.MainLine = Timestamp;
            else
                tmp.ReserveLine = Timestamp;
            SaveRequest();
        }
    }
}
