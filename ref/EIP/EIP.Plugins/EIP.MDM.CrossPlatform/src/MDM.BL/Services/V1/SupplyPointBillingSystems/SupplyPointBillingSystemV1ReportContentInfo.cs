using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointBillingSystems;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointBillingSystems
{
    public class SupplyPointBillingSystemV1ReportContentInfo : TrnReportContentInfo<SupplyPointBillingSystemV1Constraints, SupplyPointBillingSystemV1Filters>
    {
        public override string DataType => MdmOperationDataType.SupplyPointBillingSystems;

        public ISupplyPointBillingSystemV1Service SupplyPointBillingSystemService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SupplyPointBillingSystemService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}