using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmDeviceDataCode
    {
        public const string ResourcePrefix = nameof(MdmDeviceDataCode);

        public const string SupplyPointCode = "PDM";
        public const string EndOfDay = "OFG";
        public const string GprsApn = "APN";
        public const string PhoneNumber = "TELNUM";
        public const string PrimayHesReference = "PHESREF";
        public const string SecondaryHesReference = "SHESREF";
        public const string FirmwareVersion = "FWVERS";
        public const string AutomaticWakeUp = "AUTOWUP";
        public const string RadioSignalStrength = "RADSIG";
        public const string RadioChannel = "RADCH";
        public const string PushSetup = "PUSHCFG";
        public const string GasParameters = "GASCFG";
        public const string ModemConfiguration = "MODEMCFG";
        public const string ValveConfiguration = "VALCFG";
        public const string BatteryStatus = "BATTST";
        public const string Diagnostics = "DIAG";
        public const string FirmwareUpdateStatus = "FWUPDST";
        public const string ClockMisalignment = "CLKMSLG";
        public const string InstallationStatus = "INSTST";
        public const string ReachabilityStatus = "REACHST";
        public const string ValveState = "VALST";
        public const string TariffConfiguration = "TARCFG";
    }

    public static class MdmDeviceDataCodeExtensions
    {
        public static string GetDeviceDataCodeResource(this string deviceDataCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string deviceDataCodeResource = manager.GetConstantResource(MdmDeviceDataCode.ResourcePrefix, deviceDataCode, culture);
            return deviceDataCodeResource;
        }
    }
}
