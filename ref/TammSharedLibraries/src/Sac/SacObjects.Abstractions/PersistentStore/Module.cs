using System;

namespace PersistentStore
{
    [Serializable]
    public class ModuleEntry
    {       
        public string Disco { get; set; }
        public string Val { get; set; }
        public string Des { get; set; }
        public DateTime Date { get; set; }
    }
}
