using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmDeviceDataUnitOfMeasurementCode
    {
        public const string ResourcePrefix = nameof(MdmDeviceDataUnitOfMeasurementCode);

        public const string RadioSignalStrength = "DBM";
        public const string BatteryStatus = "HRES";
        public const string FirmwareUpdateStatus = "PERC";
        public const string ClockMisalignment = "SEC";
    }

    public static class MdmDeviceDataUnitOfMeasurementCodeExtensions
    {
        public static string GetMdmDeviceDataUnitOfMeasurementCodeResource(this string deviceDataUnitOfMeasurementCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string deviceDataUnitOfMeasurementCodeResource = manager.GetConstantResource(MdmDeviceDataUnitOfMeasurementCode.ResourcePrefix, deviceDataUnitOfMeasurementCode, culture);
            return deviceDataUnitOfMeasurementCodeResource;
        }
    }
}
