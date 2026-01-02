using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    public interface IWorkForceOrderV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, WorkForceOrderV1ReportFilters>
    {
        IWorkOrderV1Service WorkOrderV1Service { get; }
        IUserFileV1Service UserFileV1Service { get; }
    }
}