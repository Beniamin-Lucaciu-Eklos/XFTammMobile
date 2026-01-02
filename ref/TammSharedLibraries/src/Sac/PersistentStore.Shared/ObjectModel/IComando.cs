using SharedDataStore;
using System;
using System.Collections.Generic;

namespace PersistentStore
{
    public interface IComando
    {
        string CNCID { get; set; }
        string COM { get; set; }
        List<IComandoDetails> Details { get; set; }
        DateTime DTC { get; set; }
        DateTime? DTE { get; set; }
        DateTime? DTS { get; set; }
        string FRE { get; set; }
        StatoComando FST { get; set; }
        string KPDR { get; set; }
        string PRI { get; set; }
        InvioComando SENT { get; set; }
        InvioComando SENTNM { get; set; }
        Guid TKT { get; set; }
        TipoComando TYP { get; set; }
    }
}