using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class MdmWorkForceOrderCodeExtensions
    {
        public static bool IsKnownWorkForceOrderCode(this string workOrderCode)
        {
            return !workOrderCode.IsNullOrWhiteSpace() && MdmWorkOrderCode.KnownWorkForceOrderCodes.Contains(workOrderCode);
        }
    }
}
