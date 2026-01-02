using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    [ExcludeFromCodeCoverage]
    public static class StandardHesIntegrationV1GenericErrors
    {
        public static Tuple<string, string> GE01Info = new Tuple<string, string>("GE01", "Non-compliant XML");
        public static Tuple<string, string> GE02Info = new Tuple<string, string>("GE02", "The item already exists");
        public static Tuple<string, string> GE03Info = new Tuple<string, string>("GE03", "Item not found");
    }

    [ExcludeFromCodeCoverage]
    public static class StandardHesIntegrationV1CommissioningErrors
    {
        public static Tuple<string, string> CO01Info = new Tuple<string, string>("CO01", "Commissioning Error. Commissioning Task on a not configured LVC.");
        public static Tuple<string, string> CO02Info = new Tuple<string, string>("CO02", "Commissioning Error. Unmanaged generic/system error while in admin mode.");
        public static Tuple<string, string> CO03Info = new Tuple<string, string>("CO03", "The contacted LVC is not the expected one");
        public static Tuple<string, string> CO04Info = new Tuple<string, string>("CO04", "Commissioning of the GIS failed. Wrong meter keys.");
        public static Tuple<string, string> CO05Info = new Tuple<string, string>("CO05", "Error decrypting GIS keys");
        public static Tuple<string, string> CO06Info = new Tuple<string, string>("CO06", "Commissioning error (although the password is correct)");
        public static Tuple<string, string> CO07Info = new Tuple<string, string>("CO07", "Commissioning of the GIS failed. Meter with SGR");
    }

    [ExcludeFromCodeCoverage]
    public static class StandardHesIntegrationV1LoadProfileErrors
    {
        public static Tuple<string, string> LP01Info = new Tuple<string, string>("LP01", "Info: No file was downloaded from the LVC");
    }

    [ExcludeFromCodeCoverage]
    public static class StandardHesIntegrationV1ReadingErrors
    {
        public static Tuple<string, string> RE01Info = new Tuple<string, string>("RE01", "General Publish Error");
    }
}
