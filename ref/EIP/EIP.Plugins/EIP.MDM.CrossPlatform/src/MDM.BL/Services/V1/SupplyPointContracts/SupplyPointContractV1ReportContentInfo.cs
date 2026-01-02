using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointContracts;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointContracts
{
    public class SupplyPointContractV1ReportContentInfo : TrnReportContentInfo<SupplyPointContractV1Constraints, SupplyPointContractV1Filters>
    {
        public override string DataType => MdmOperationDataType.SupplyPointContracts;

        public ISupplyPointContractV1Service SupplyPointContractService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SupplyPointContractService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}