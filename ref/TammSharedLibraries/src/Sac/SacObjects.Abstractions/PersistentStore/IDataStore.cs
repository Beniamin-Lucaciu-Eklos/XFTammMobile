using SharedDataStore;
using System.Collections.Generic;

namespace PersistentStore
{
    public interface IDataStore
    {
        bool WriteStore(string Idtlt, List<MeasureDescriptor> Readings);

        List<MeasureDescriptor> ReadStore(string Idtlt);

        void DelStore(string Idtlt);
    }
}
