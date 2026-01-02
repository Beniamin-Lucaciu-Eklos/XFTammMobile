using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointCustomers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointCustomers
{
    public class SupplyPointCustomerV1ReportContentInfo : TrnReportContentInfo<SupplyPointCustomerV1Constraints, SupplyPointCustomerV1Filters>
    {
        public override string DataType => MdmOperationDataType.SupplyPointCustomers;

        public ISupplyPointCustomerV1Service SupplyPointCustomerService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SupplyPointCustomerService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}