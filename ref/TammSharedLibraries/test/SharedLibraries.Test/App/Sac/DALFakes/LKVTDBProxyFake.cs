using PersistentStore;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class LKVTDBProxyFake : ILKVTDB
{
    public Dictionary<OutType, DateTime> GetLastValues(string kpdr) => null;

    public bool SetLastValues(string kpdr, Dictionary<OutType, DateTime> diz) => false;

    public bool SetLastValues(IEnumerable<ILastKnownValueTimestamp> elenco) => false;
}
