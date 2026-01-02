using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SharedDataStore;

namespace PersistentStore
{
    public interface ITraceMeasureWriter
    {
        bool RenewTraceMeasure(Dictionary<string, List<string>> sd);            //TODO (Simone) Trsformare le List in Array

        bool RenewTraceMeasureLastTime(Dictionary<string, List<string>> sd);
    }
}
