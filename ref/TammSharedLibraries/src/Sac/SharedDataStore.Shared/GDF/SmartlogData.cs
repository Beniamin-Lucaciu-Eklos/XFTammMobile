using System.Collections.Generic;

namespace SharedDataStore
{
    public class SmartlogHistoricalData
    {
        public string Zone;
        public string StationID;
        public List<RecordLOG> DifferenceReadings; // { get; set; }
        public List<MeterEvent> DifferenceEvents; // { get; set; }
        public List<RecordLOG> HistoricalReadings; // { get; set; }
        public List<MeterEvent> HistoricalEvents; // { get; set; }
        public List<GdfJournalEvent> HistoricalJournalEvents; // { get; set; }
        public List<MeterEvent> HistoricalJournalEventsAsMeterEvents; // { get; set; }
        public List<MeterEvent> Alarms;

        public SmartlogHistoricalData()
        {
            DifferenceReadings = new List<RecordLOG>();
            DifferenceEvents = new List<MeterEvent>();
            HistoricalReadings = new List<RecordLOG>();
            HistoricalEvents = new List<MeterEvent>();
            HistoricalJournalEvents = new List<GdfJournalEvent>();
            HistoricalJournalEventsAsMeterEvents = new List<MeterEvent>();
            Alarms = new List<MeterEvent>();
        }
    }
}
