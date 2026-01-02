using PersistentStore;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class ComandiDBProxyFake : IComandiDB
{
    public int AbortBroadcastFrom(string cncid) => 0;

    public List<IComando> GetComandi(string kpdr, string idtlt, List<StatoComando> s) => null;

    public List<ICommandIdentifier> GetFullTKT(string subtkt, string idtlt) => null;

    public List<ICommandIdentifier> GetWaitingCommands(string gateway) => null;

    public bool UpdateArgsCMDD(string tkt, string args, DateTime dataInvio) => false;

    public bool UpdateStatoComandi(IEnumerable<string> listGuid, DateTime timestamp, string CncId, StatoComando? stCMD, StatoComando? stCMDD, string failure_reason) => false;
}