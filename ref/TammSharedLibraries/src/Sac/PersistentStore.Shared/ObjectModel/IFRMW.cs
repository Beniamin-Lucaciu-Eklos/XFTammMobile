using SharedDataStore;
using System;

namespace PersistentStore
{
    //TODO [SAC_SHARED] to be registered
    public interface IFRMW
    {
        string CIA { get; set; }

        Costruttore COST { get; set; }

        byte[] DAT { get; set; }

        string FID { get; set; }

        string FLN { get; set; }

        InvioComando SENTNM { get; set; }

        string SGN { get; set; }

        DateTime UPD { get; set; }

        string VF { get; set; }
    }
}