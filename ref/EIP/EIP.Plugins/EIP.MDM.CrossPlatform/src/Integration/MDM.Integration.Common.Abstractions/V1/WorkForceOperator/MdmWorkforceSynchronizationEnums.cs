using DBEnum;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator
{
    public static class MdmWorkforceSynchronizationEnums
    {
        public enum ProviderKind
        {
            Unknown,

            [DBValue("M")]
            RawMaterialShipper,

            [DBValue("A")]
            Ascertainer,

            [DBValue("I")]
            Installator,

            [DBValue("O")]
            Operator,

            [DBValue("T")]
            Carrier,

            [DBValue("D")]
            Distributor,

            [DBValue("R")]
            ResponsibilityCenter,

            [DBValue("X")]
            ExternalServiceProvider,

            [DBValue("G")]
            Wholesaler
        }
    }
}
