using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat
{
    /// <summary>
    /// TODO [CR][TWOBEAT AXE] NEVER START BOTH SENDER AND RECEIVER
    /// </summary>
    public interface IEnelTwoBeatQueuesV1UnitOfWork : IMdmUnitOfWork
    {
        IWorkOrderV1Service WorkOrderService { get; }
        IEnelTwoBeatV1Service EnelTwoBeatService { get; }
        InternalWorkOrderLogV1 SafeCreateLog(InternalWorkOrderLogV1 logItem);
        string GetCompanyModeOrEmpty(string companyInternalId);
    }
}