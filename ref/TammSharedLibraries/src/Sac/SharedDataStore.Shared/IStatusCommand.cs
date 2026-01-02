using System;

namespace SharedDataStore
{
    public interface IStatusCommand
    {
        string CNCID { get; set; }
        DateTime DTC { get; set; }
        FSAType FSA { get; set; }
        StatoComando FST { get; set; }
        string IDTLT { get; set; }
        MacAddress mID { get; set; }
        bool SENT { get; set; }
        bool Success { get; set; }
    }
}