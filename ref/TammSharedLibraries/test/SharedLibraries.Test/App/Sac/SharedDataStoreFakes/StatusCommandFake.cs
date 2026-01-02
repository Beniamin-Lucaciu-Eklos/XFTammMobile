using SharedDataStore;
using System;
using TUFramework.TerranovaORM;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class StatusCommandFake : IStatusCommand
{
    public string CNCID { get; set; }

    public string IDTLT
    {
        get { return mID.AsIDTLT; }
        //set { mID = MacAddress.ConvertFromLDN(value); }
        //set { mID = new MacAddress(value); }
        set { mID = AnagraficaMeter.GetOrAdd(value); }
    }
    public MacAddress mID { get; set; }

    public DateTime DTC { get; set; }

    public FSAType FSA { get; set; }           //flag stato associazione (V = Visibile, A = Arruolato, B = Blacklisted)

    public StatoComando FST
    {
        get { return (Success ? StatoComando.Ok : StatoComando.Ko); }
        set { Success = (value == StatoComando.Ok ? true : false); }
    }
    public bool Success { get; set; }

    [StringBool()]
    public bool SENT { get; set; }
}