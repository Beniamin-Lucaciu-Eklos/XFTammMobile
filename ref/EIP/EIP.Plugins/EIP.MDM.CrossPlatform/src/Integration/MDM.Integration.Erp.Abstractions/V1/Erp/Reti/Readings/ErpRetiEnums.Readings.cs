using DBEnum;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.Readings
{
    public enum Esito
    {
        [DBValue("P")]
        LetturaEseguita,
        [DBValue("N")]
        TentativoFallito
    }
}
