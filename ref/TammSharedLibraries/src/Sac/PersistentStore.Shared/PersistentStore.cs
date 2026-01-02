using SharedDataStore;
using System.Collections.Generic;

namespace PersistentStore
{
    public delegate void PDRAddedEventHandler(StrategyRegistry s, ref bool processed);
    public delegate void StationsRenewEventHandler();
    public delegate void PDRStoreRenewEventHandler();
    public delegate void ResultAddedEventHandler(string pathfilename);
    public delegate void CommunicationAddedEventHandler(StrategyCommunication sc, string pathFileName);
    public delegate bool DirectiveAddedEventHandler(List<StrategyCommand> c, string path);
    public delegate void TraceMeasuresRenewEventHandler();
}
