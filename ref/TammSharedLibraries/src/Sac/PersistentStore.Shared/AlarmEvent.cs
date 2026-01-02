using System;
using SharedDataStore;

namespace PersistentStore
{
    public class AlarmEvent
    {
        public DateTime Date { get; set; }
        public bool SummerTime { get; set; }
        public bool OnShift { get; set; }
        public ushort ProgressiveNumber { get; set; }
        public byte Channel { get; set; }
        public EventStartEnd StartEnd { get; set; }
        public byte Code { get; set; }
        public uint AddField1 { get; set; }
        public uint AddField3 { get; set; }
    }
}
