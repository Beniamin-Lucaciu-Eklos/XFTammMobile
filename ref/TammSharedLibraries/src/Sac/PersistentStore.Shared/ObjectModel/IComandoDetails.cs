using PersistentStore;
using SharedDataStore;
using System;

namespace PersistentStore
{
    public interface IComandoDetails
    {
        string ARGS { get; set; }
        string CMDK { get; set; }
        byte[] DAT { get; set; }
        DateTime DTC { get; set; }
        DateTime? DTS { get; set; }
        StatoComando FST { get; set; }
        int IFC { get; set; }
        InvioComando SENT { get; set; }
        InvioComando SENTNM { get; set; }
        Guid TKT { get; set; }
    }
}