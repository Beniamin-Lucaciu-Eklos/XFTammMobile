using PersistentStore;
using SharedDataStore;
using System;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class FRMWFake : IFRMW
{
    public string FLN { get; set; }

    public string CIA { get; set; }

    public string VF { get; set; }

    public string FID { get; set; }

    public byte[] DAT { get; set; }

    public DateTime UPD { get; set; }

    public Costruttore COST { get; set; }

    public string SGN { get; set; }

    public InvioComando SENTNM { get; set; }
}