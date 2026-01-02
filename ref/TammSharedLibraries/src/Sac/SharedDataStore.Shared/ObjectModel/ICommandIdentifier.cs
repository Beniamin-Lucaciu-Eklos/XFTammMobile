using System;

namespace SharedDataStore
{
    public interface ICommandIdentifier
    {
        string ARGS { get; set; }
        string CMDK { get; set; }
        int IFC { get; set; }
        Guid TKT { get; set; }
        TipoComando TYP { get; set; }
    }
}