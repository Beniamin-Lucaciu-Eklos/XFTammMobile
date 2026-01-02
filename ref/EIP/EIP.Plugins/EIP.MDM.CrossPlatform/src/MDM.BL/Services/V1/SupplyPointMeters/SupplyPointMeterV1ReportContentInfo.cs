using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeters
{
    public class SupplyPointMeterV1ReportContentInfo : TrnReportContentInfo<SupplyPointMeterV1Constraints, SupplyPointMeterV1Filters>
    {
        public override string DataType => MdmOperationDataType.SupplyPointMeters;

        public ISupplyPointMeterV1Service SupplyPointMeterService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SupplyPointMeterService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}