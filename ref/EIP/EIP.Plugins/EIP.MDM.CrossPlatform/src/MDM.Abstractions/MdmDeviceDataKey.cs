using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmDeviceDataKey
    {
        public const string ResourcePrefix = nameof(MdmDeviceDataKey);

        public const string CommissioningStatusReachable = "CommissioningStatusReachable"; //TB_COM
        public const string CommissioningStatusUnreachable = "CommissioningStatusUnreachable"; //TB_IRR
        public const string CommissioningStatusInstalled = "CommissioningStatusInstalled"; //TB_INS
        public const string CommissioningStatusRemoved = "CommissioningStatusRemoved"; //TB_RIM
        public const string FirmwareVersionDetected = "FirmwareVersionDetected"; //VF
        public const string SignalStrength = "SignalStrength"; //SIG
        public const string SupplyPointCode = "SupplyPointCode"; //PDR
    }

    public static class MdmDeviceDataKeyExtensions
    {
        public static string GetDeviceDataKeyResource(this string deviceDataKey, ITrnResourcesService manager, CultureInfo culture)
        {
            string deviceDataKeyResource = manager.GetConstantResource(MdmDeviceDataKey.ResourcePrefix, deviceDataKey, culture);
            return deviceDataKeyResource;
        }
    }
}
