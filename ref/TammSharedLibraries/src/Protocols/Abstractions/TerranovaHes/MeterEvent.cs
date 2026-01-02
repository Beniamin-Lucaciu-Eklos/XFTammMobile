using System;

namespace Terranova.Tamm.Protocols.Abstractions.TerranovaHes
{
    public enum EventStartEnd
    {
        Inizio,
        Fine,
        NonDefinito,
        Errore
    }

    public interface IMeterEvent
    {
        DateTime DataEvento { get; set; }
        byte OperatoreEvento { get; set; }
        byte ProfiloEvento { get; set; }
        uint ProgressivoEvento { get; set; }
        string HexEvento { get; set; }
        int? GlobalID { get; set; }
        string Descrizione { get; set; }
        string InfoAggiuntive1 { get; set; }
        string InfoAggiuntive2 { get; set; }
        EventStartEnd InizioFine { get; set; }
        int SourceQueue { get; set; }
    }
}
