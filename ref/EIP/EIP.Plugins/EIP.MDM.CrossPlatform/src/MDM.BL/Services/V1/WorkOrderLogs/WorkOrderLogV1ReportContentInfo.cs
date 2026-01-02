using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrderLogs
{
    public class WorkOrderLogV1ReportContentInfo : TrnReportContentInfo<WorkOrderLogV1Constraints, WorkOrderLogV1Filters>
    {
        public override string DataType => MdmOperationDataType.WorkOrderLogs;

        public IWorkOrderLogV1Service WorkOrderLogService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = WorkOrderLogService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}