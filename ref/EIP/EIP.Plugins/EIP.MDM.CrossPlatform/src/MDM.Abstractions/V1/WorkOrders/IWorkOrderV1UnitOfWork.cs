using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public interface IWorkOrderV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, WorkOrderV1Filters>
    {
        IWorkOrderV1Service WorkOrderV1Service { get; }
        IUserFileV1Service UserFileV1Service { get; }
    }
}