using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    public interface ITammMobileWorkOrderV1Service : IMdmService<IMdmUnitOfWork>
    {
        InternalTammMobileWorkOrderV1 BuildWorkForceOrder(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request);
    }
}