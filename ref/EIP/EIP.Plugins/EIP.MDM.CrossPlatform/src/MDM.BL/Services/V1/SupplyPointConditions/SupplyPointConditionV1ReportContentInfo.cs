using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConditions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointConditions
{
    public class SupplyPointConditionV1ReportContentInfo : TrnReportContentInfo<SupplyPointConditionV1Constraints, SupplyPointConditionV1Filters>
    {
        public override string DataType => MdmOperationDataType.SupplyPointConditions;

        public ISupplyPointConditionV1Service SupplyPointConditionService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SupplyPointConditionService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}