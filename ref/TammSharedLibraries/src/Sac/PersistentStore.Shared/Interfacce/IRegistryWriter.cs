using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SharedDataStore;

namespace PersistentStore
{
    public interface IRegistryWriter
    {        
        bool RenewPDRStore(Dictionary<string, DeviceRegistry> sd);

        bool RenewDTMStore(Dictionary<string, Parameters> sd);
    }
}
