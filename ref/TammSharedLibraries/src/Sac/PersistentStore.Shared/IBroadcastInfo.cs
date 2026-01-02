using SharedDataStore;
using System;

namespace PersistentStore
{
    public interface IBroadcastInfo
    {
        string ARGS { get; set; }
        string CMDK { get; set; }
        string CNCID { get; set; }
        string DISCO { get; set; }
        DateTime DTC { get; set; }
        StatoComando FST { get; set; }
        string IDTLT { get; set; }
        string KPDR { get; set; }
        string TKT { get; set; }
    }
}