using DBEnum;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.StandAloneCommand
{
    public enum VIROPhase
    {
        [DBValue("L1")]
        [DBDescription("L1")]
        L1,
        [DBValue("L2")]
        [DBDescription("L2")]
        L2,
        [DBValue("L3")]
        [DBDescription("L3")]
        L3,
    }
}
