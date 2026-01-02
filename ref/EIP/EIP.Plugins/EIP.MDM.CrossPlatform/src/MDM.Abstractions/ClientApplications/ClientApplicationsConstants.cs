using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.ClientApplications
{
    [ExcludeFromCodeCoverage]
    public static class ClientApplicationsConstants
    {
        public const string EipApplicationTamm = "@AMM";
        public const string EipApplicationTammMobile = "@AMMMOBILE";
        public const string EipApplicationTammSac = "@AMMSAC";

        public const string MmdClientKindHes = "Hes";
        public const string MmdClientKindErp = "Erp";
        public const string MmdClientKindGis = "Gis";
        public const string MmdClientKindMobile = "Mobile";
        public const string MmdClientKindWeb = "Web";

        public const string MmdClientApplicationTamm = "Tamm";
        public const string MmdClientApplicationTammMobile = "TammMobile";
        public const string MmdClientApplicationTammSac = "TammSac";
    }
}