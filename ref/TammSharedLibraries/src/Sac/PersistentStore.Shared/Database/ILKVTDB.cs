using SharedDataStore;
using System;
using System.Collections.Generic;

namespace PersistentStore
{
    //TODO [SAC_SHARED] to be registered
    public interface ILKVTDB
    {
        Dictionary<OutType, DateTime> GetLastValues(string kpdr);

        bool SetLastValues(string kpdr, Dictionary<OutType, DateTime> diz);

        bool SetLastValues(IEnumerable<ILastKnownValueTimestamp> elenco);
    }
}
