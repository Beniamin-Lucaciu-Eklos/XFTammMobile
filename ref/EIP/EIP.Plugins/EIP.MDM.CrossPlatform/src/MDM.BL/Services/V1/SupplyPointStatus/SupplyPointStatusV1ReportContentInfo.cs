using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointStatus;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointStatus
{
    public class SupplyPointStatusV1ReportContentInfo : TrnReportContentInfo<SupplyPointStatusV1Constraints, SupplyPointStatusV1Filters>
    {
        public override string DataType => MdmOperationDataType.SupplyPointStatus;

        public ISupplyPointStatusV1Service SupplyPointStatusService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SupplyPointStatusService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}