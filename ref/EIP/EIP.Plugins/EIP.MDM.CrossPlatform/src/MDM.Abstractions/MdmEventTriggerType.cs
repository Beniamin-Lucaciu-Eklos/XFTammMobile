using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class MdmEventTriggerType
    {
        public const string ResourcePrefix = "MdmEventTriggerType";

        public const string DeviceInstallation = "INS";
        public const string DeviceRemoval = "REM";
        public const string DeviceSubstitution = "SUB";
        public const string WakeUpConfiguration = "WUP";
        public const string ValveStateChange = "VALST";
        public const string OrphanStateChange = "ORPHST";
        public const string DeviceConfiguration = "DEVC";
        public const string HesConfiguration = "HESC";
        public const string SupplyPointChange = "SUPC";
        public const string WorkforceOperatorChange = "WOPC";
        public const string WorkforceOperationalUnitChange = "WOUC";

        public static readonly List<string> KnownEventTriggerTypes = new List<string>()
        {
            DeviceInstallation,
            DeviceRemoval,
            DeviceSubstitution,
            WakeUpConfiguration,
            ValveStateChange,
            OrphanStateChange,
            DeviceConfiguration,
            HesConfiguration,
            SupplyPointChange,
            WorkforceOperatorChange,
            WorkforceOperationalUnitChange
        };
    }

    public static class MdmEventTriggerTypeExtensions
    {
        public static string GetEventTriggerTypeResource(this string eventTriggerType, ITrnResourcesService manager, CultureInfo culture)
        {
            string eventTriggerTypeResource = manager.GetConstantResource(MdmEventTriggerType.ResourcePrefix, eventTriggerType, culture);
            return eventTriggerTypeResource;
        }
    }
}
