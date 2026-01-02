using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class MdmWorkOrderCodeExtensions
    {
        public static string GetWorkOrderCodeResource(this string workOrderCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string workOrderCodeResource = manager.GetConstantResource(MdmWorkOrderCode.ResourcePrefix, workOrderCode, culture);
            return workOrderCodeResource;
        }

        public static bool IsKnownWorkOrderCode(this string workOrderCode)
        {
            return !workOrderCode.IsNullOrWhiteSpace() && MdmWorkOrderCode.KnownWorkOrderCodes.Contains(workOrderCode);
        }

        public static bool IsTammMobileAdditionalAllowedWorkOrderCode(this string workOrderCode)
        {
            return !workOrderCode.IsNullOrWhiteSpace() && MdmWorkOrderCode.TammMobileAdditionalAllowedWorkOrderCodes.Contains(workOrderCode);
        }
    }
}
