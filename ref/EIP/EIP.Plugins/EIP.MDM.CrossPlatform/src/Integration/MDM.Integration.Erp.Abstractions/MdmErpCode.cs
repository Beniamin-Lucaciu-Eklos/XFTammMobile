using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmErpCode
    {
        public const string ErpTerranovaReti = "R";
        public const string Tamm = "M";
        public const string TerranovaWorkForce = "W";
        public const string TerranovaReadings = "D";
        public const string TerranovaLoadProfile = "C";

        public const string ResourcePrefix = "MdmWorkOrderSoftware";
    }
}
