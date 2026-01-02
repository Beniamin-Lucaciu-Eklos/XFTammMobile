using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SharedDataStore;

namespace PersistentStore
{
    public interface IRegistryReader
    {
        bool AddPDRAddedHandler(PDRAddedEventHandler handler);
        void RemovePDRAddedHandler(PDRAddedEventHandler handler);
        bool AddStationsRenewHandler(StationsRenewEventHandler handler);
        bool AddStoreRenewHandler(PDRStoreRenewEventHandler handler);
        void RemoveStoreRenewHandler(PDRStoreRenewEventHandler handler);

        Dictionary<string, DeviceRegistry> GetPDRStore();

        Dictionary<string, DeviceRegistry> GetPDRCsv();

        Dictionary<string, Parameters> GetDTMStore();
    }
}
