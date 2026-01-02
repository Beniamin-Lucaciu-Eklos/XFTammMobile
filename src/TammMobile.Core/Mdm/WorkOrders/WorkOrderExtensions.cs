using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace TammMobile.Core
{
    public static class WorkOrderExtensions
    {
        public static bool IsCurrentReadings(this TammMobileWorkOrderV1 workOrder)
        {
            return workOrder?.ExecutionData?.ReadingParameters?.Informations?.Any(x => x.Kind == TammMobileWorkOrderReadingKind.Current) ?? false;
        }
    }
}
