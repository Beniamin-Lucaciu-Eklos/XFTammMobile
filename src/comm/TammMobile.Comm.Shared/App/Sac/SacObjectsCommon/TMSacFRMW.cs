using PersistentStore;
using SharedDataStore;
using System;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacFRMW : IFRMW
{
    public string FLN { get; set; }

    public string CIA { get; set; }

    public string VF { get; set; }

    public string FID { get; set; }

    public Byte[] DAT { get; set; }

    public DateTime UPD { get; set; }

    public Costruttore COST { get; set; }

    public string SGN { get; set; }

    public InvioComando SENTNM { get; set; }
}