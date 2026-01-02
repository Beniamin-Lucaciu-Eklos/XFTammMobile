using System;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Atlantica
{
    /// <summary>
    /// TODO [CR][TWOBEAT AXE] NEVER START BOTH SENDER AND RECEIVER
    /// </summary>
    public interface IAtlanticaQueuesV1UnitOfWork : IMdmUnitOfWork
    {
        IWorkOrderV1Service WorkOrderService { get; }
        IAtlanticaV1Service AtlanticaService { get; }
        InternalWorkOrderLogV1 SafeCreateLog(InternalWorkOrderLogV1 logItem);
        void UpdateAndLogSuccessfulSentCommand(QueueCommandV1 queueCommand);
        string GetCompanyModeOrEmpty(string companyInternalId);
    }
}