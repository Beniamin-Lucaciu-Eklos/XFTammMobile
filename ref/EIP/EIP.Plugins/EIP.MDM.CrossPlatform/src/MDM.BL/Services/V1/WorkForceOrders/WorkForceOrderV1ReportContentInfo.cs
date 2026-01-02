using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public class WorkForceOrderV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, WorkForceOrderV1ReportFilters>
    {
        public override string DataType => MdmOperationDataType.WorkForceOrders;

        public IWorkOrderV1Service WorkOrderService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = WorkOrderService.SearchForWorkForceOrderReport(Constraints, Filters, Settings);
            return data;
        }
    }
}
