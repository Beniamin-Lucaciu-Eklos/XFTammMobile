using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public class WorkOrderV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, WorkOrderV1Filters>
    {
        public override string DataType => MdmOperationDataType.WorkOrders;

        public IWorkOrderV1Service WorkOrderService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = WorkOrderService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}
