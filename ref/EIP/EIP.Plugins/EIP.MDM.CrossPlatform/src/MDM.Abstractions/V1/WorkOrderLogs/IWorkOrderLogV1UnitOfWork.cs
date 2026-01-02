using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs
{
    public interface IWorkOrderLogV1UnitOfWork : IReportV1UnitOfWork<WorkOrderLogV1Constraints, WorkOrderLogV1Filters>
    {
        IWorkOrderLogV1Service WorkOrderLogV1Service { get; }
    }
}
