using SharedDataStore;
using System;

namespace PersistentStore
{
    public interface ILastKnownValueTimestamp
    {
        int _valore { get; set; }
        OutType Grandezza { get; set; }
        string KPDR { get; set; }
        DateTime UtcTimestamp { get; set; }
    }
}