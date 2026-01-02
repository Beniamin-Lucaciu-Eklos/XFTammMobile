using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPoints
{
    public class SupplyPointV1ReportContentInfo : TrnReportContentInfo<SupplyPointV1Constraints, SupplyPointV1Filters>
    {
        public override string DataType => MdmOperationDataType.SupplyPoints;

        public ISupplyPointV1Service SupplyPointService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SupplyPointService.SearchForReport(Constraints, Filters, null, Settings);
            return data;
        }
    }
}