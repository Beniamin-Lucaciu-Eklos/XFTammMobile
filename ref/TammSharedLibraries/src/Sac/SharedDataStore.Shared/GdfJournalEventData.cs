using System;

namespace SharedDataStore
{
    public class GdfJournalEventData
    {
        public DateTime Timestamp;
        public ushort EventId;
        public ushort Type;
        public ushort ParameterID;
        public string Campo1;
        public string Campo2;
        public string Campo3;

        public GdfJournalEventData()
        {
        }

        public GdfJournalEventData(GdfJournalEvent origin)
        {
            Timestamp = origin.Timestamp;
            EventId = origin.EventId;
            Type = origin.Type;
            ParameterID = origin.ParameterID;
            Campo1 = origin.Campo1;
            Campo2 = origin.Campo2;
            Campo3 = origin.Campo3;
        }
    }
}