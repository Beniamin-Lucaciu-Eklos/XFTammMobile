using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointPlants;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointPlants
{
    public class SupplyPointPlantV1ReportContentInfo : TrnReportContentInfo<SupplyPointPlantV1Constraints, SupplyPointPlantV1Filters>
    {
        public override string DataType => MdmOperationDataType.SupplyPointPlants;

        public ISupplyPointPlantV1Service SupplyPointPlantService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SupplyPointPlantService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}