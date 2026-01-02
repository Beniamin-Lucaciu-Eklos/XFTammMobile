using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class MdmWorkOrderSoftwareCodeExtensions
    {
        public static string GetWorkOrderSoftwareCodeResource(this string mdmSoftwareCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string workOrderCodeResource = manager.GetConstantResource(MdmWorkOrderSoftwareCode.ResourcePrefix, mdmSoftwareCode, culture);
            return workOrderCodeResource;
        }
    }
}
