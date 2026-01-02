using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SharedDataStore;

namespace PersistentStore
{
    public interface ITraceMeasuresReader
    {
        Dictionary<string, List<string>> GetTraceMeasuresStore();
        bool AddTraceMeasuresRenewHandler(TraceMeasuresRenewEventHandler handler);
        void RemoveTraceMeasuresRenewHandler(TraceMeasuresRenewEventHandler handler);
    }
}
