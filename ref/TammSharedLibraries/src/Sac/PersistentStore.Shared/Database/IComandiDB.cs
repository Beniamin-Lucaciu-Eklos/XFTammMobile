using SharedDataStore;
using System;
using System.Collections.Generic;

namespace PersistentStore
{
    //TODO [SAC_SHARED] to be registered
    public interface IComandiDB
    {
        List<IComando> GetComandi(string kpdr, string idtlt, List<StatoComando> s);

        bool UpdateStatoComandi(IEnumerable<string> listGuid, DateTime timestamp, string CncId, StatoComando? stCMD, StatoComando? stCMDD, string failure_reason);

        int AbortBroadcastFrom(string cncid);

        bool UpdateArgsCMDD(string tkt, string args, DateTime dataInvio);

        List<ICommandIdentifier> GetWaitingCommands(string gateway);

        List<ICommandIdentifier> GetFullTKT(string subtkt, string idtlt);
    }
}
