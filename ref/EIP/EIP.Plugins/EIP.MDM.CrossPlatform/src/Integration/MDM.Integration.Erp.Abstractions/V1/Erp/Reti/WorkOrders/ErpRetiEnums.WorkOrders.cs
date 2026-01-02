using DBEnum;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders
{
    public enum Esito
    {
        [DBValue("P")]
        Positivo,
        [DBValue("N")]
        Negativo,
        [DBValue("A")]
        Annullato
    }

    public enum StatoMisuratore
    {
        [DBValue("A")]
        Attivo,
        [DBValue("D")]
        Disattivo
    }

    public enum MeterStatus
    {
        [DBValue("A")]
        Available,

        [DBValue("I")]
        Installed,

        [DBValue("V")]
        Verify,

        [DBValue("N")]
        Dismissed
    }

    public enum TipoLettura
    {
        [DBValue("P")]
        Prelievo,
        [DBValue("I")]
        Immesso
    }
}
