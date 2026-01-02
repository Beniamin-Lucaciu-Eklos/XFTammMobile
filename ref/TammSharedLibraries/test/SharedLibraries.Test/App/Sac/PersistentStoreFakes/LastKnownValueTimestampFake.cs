using PersistentStore;
using SharedDataStore;
using System;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class LastKnownValueTimestampFake : ILastKnownValueTimestamp
{
    public string KPDR { get; set; }

    public OutType Grandezza { get; set; }

    public int _valore
    {
        get
        {
            return (int)((UtcTimestamp - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds);
        }
        set
        {
            UtcTimestamp = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(value);
        }
    }

    public DateTime UtcTimestamp { get; set; }
}
