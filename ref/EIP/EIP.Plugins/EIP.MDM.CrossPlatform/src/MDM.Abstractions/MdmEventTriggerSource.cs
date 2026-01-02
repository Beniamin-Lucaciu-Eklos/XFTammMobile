using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class MdmEventTriggerSource
    {
        public const string ResourcePrefix = "MdmEventTriggerSource";

        public const string SupplyPoint = "UTE";
        public const string Meter = "MSE";
        public const string Installation = "MMU";

        public static readonly List<string> KnownEventTriggerSources = new List<string>
        {
            SupplyPoint,
            Meter,
            Installation,
        };
    }
}
