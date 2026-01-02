using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseMeters
{
    public class WarehouseMeterV1ReportContentInfo : TrnReportContentInfo<WarehouseMeterV1Constraints, WarehouseMeterV1Filters>
    {
        public override string DataType => MdmOperationDataType.WarehouseMeters;

        public IWarehouseMeterV1Service WarehouseMeterService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = WarehouseMeterService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}