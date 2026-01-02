using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Plants
{
    public class PlantV1ReportContentInfo : TrnReportContentInfo<PlantV1Constraints, PlantV1Filters>
    {
        public override string DataType => MdmOperationDataType.Plants;

        public IPlantV1Service PlantService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = PlantService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}