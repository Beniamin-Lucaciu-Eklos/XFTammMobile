using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public abstract class MdmSupplyPointDataCode
    {
        public const string ResourcePrefix = nameof(MdmSupplyPointDataCode);

        public const string TariffConfiguration = "TARCFG";
        public const string OutboundCallingSlotsConfiguration = "OCSCFG";
    }

    public static class MdmSupplyPointDataCodeExtensions
    {
        public static string GetSupplyPointDataCodeResource(this string supplyPointDataCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string supplyPointDataCodeResource = manager.GetConstantResource(MdmSupplyPointDataCode.ResourcePrefix, supplyPointDataCode, culture);
            return supplyPointDataCodeResource;
        }
    }
}
