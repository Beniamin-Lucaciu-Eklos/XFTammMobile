using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat
{
    /// <summary>
    /// TODO [CR][TWOBEAT AXE]
    /// </summary>
    public interface IEnelTwoBeatWSV1UnitOfWork : IMdmUnitOfWork
    {
        IWorkOrderV1Service WorkOrderService { get; }
        InternalWorkOrderLogV1 SafeCreateLog(InternalWorkOrderLogV1 logItem);
    }
}