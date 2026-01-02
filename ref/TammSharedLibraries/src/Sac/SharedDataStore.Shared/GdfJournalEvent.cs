using System;

namespace SharedDataStore
{
    public class GdfJournalEvent
    {
        public readonly DateTime Timestamp;
        public readonly ushort EventId;
        public readonly ushort Type;
        public readonly ushort ParameterID;
        public readonly string Campo1;
        public readonly string Campo2;
        public readonly string Campo3;

        public GdfJournalEvent(GdfJournalEventData tempEvent)
        {
            Timestamp = tempEvent.Timestamp;
            EventId = tempEvent.EventId;
            Type = tempEvent.Type;
            ParameterID = tempEvent.ParameterID;
            Campo1 = tempEvent.Campo1;
            Campo2 = tempEvent.Campo2;
            Campo3 = tempEvent.Campo3;
        }

        public override bool Equals(object other)
        {
            // Check whether the compared object is null.
            if (Object.ReferenceEquals(other, null)) return false;

            // Check whether the compared object references the same data.
            if (Object.ReferenceEquals(this, other)) return true;

            // Check whether the objects’ properties are equal.
            //.... in questo caso:
            GdfJournalEvent tmp = (other as GdfJournalEvent);
            bool b1 = (EventId == tmp.EventId && Timestamp == tmp.Timestamp && ParameterID == tmp.ParameterID);

            bool Campo1Null = (Campo1 == null && tmp.Campo1 == null);
            bool Campo1Equal = (Campo1 != null && tmp.Campo1 != null) && string.Compare(Campo1, tmp.Campo1) == 0;
            bool Campo1Bool = Campo1Null || Campo1Equal;

            bool Campo2Null = (Campo2 == null && tmp.Campo2 == null);
            bool Campo2Equal = (Campo2 != null && tmp.Campo2 != null) && string.Compare(Campo2, tmp.Campo2) == 0;
            bool Campo2Bool = Campo2Null || Campo2Equal;

            return b1 && Campo1Bool && Campo2Bool;
        }

        public override int GetHashCode()
        {
            return (Timestamp.ToString() + EventId.ToString() + ParameterID.ToString() + Campo1 + Campo2).GetHashCode();
        }

        public override string ToString()
        {
            return string.Format("Timestamp: \"{0}\", EventId: \"{1}\", Type: \"{2}\", ParameterID: \"{3}\", Campo1: \"{4}\", Campo2: \"{5}\", Campo3: \"{6}\"", Timestamp, EventId, Type, ParameterID, Campo1, Campo2, Campo3);
        }

    }
}

