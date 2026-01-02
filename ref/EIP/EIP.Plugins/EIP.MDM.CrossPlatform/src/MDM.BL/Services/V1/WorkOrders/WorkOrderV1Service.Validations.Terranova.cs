using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderOutboundCallingSlotsConfigurationElectricContentV1 workOrderContent)
        {
            CommandContentV1Helper.ValidateSpecializedContent(workOrderContent, null, UnitOfWork.Resources);
        }
    }
}
