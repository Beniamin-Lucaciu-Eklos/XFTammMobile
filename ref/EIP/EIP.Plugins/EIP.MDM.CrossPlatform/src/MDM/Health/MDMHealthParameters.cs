using DBEnum;

namespace Terranova.EIP.Plugin.MDM.Health
{
    public static class MDMHealthParameters
    {
        public enum HealthTag
        {
            [DBDescription("Telemanagement")]
            Telemanagement,
            [DBDescription("Measurements")]
            Measurements,
            [DBDescription("RetiEnergiaConnector")]
            RetiEnergiaConnector,
            [DBDescription("MCDMConnector")]
            MCDMConnector,
            [DBDescription("EnelTBConnector")]
            EnelTBConnector,
            [DBDescription("AtlanticaConnector")]
            AtlanticaConnector,
            [DBDescription("ZeccaConnector")]
            ZeccaConnector,
            [DBDescription("IBMConnector")]
            IBMConnector,
        }
    }
}