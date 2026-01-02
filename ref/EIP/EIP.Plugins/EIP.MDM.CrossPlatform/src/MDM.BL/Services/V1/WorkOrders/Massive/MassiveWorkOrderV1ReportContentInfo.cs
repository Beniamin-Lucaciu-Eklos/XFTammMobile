using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders.Massive
{
    public class MassiveWorkOrderV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, MassiveWorkOrderV1Filters>
    {
        public override string DataType => MdmOperationDataType.Campaigns;

        public IWorkOrderV1Service WorkOrderService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = WorkOrderService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}