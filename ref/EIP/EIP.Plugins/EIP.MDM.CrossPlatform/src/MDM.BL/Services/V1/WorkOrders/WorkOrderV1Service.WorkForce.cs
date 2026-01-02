using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private byte[] BuildWorkForceData(string workOrderId, string companyId, WfmWorkOrderRequestV1 request)
        {
            return BuildWorkForceData(workOrderId, companyId, (WorkOrderRequestV1)request);
        }

        private byte[] BuildWorkForceData(string workOrderId, string companyId, WorkOrderRequestV1 request)
        {
            var workForceOrder = BuildWorkForceOrder(workOrderId, companyId, request);
            return workForceOrder?.WorkOrder.SafeEncode(UnitOfWork.Context.Data.Settings.Dto);
        }

        private InternalTammMobileWorkOrderV1 BuildWorkForceOrder(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request)
        {
            var workForceOrder = UnitOfWork.TammMobile.WorkOrder.BuildWorkForceOrder(workOrderId, companyId, request);
            return workForceOrder;
        }
    }
}