using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseConnectedEquipments
{
    public class WarehouseConnectedEquipmentV1ReportContentInfo : TrnReportContentInfo<WarehouseConnectedEquipmentV1Constraints, WarehouseConnectedEquipmentV1Filters>
    {
        public override string DataType => MdmOperationDataType.WarehouseConnectedEquipments;

        public IWarehouseConnectedEquipmentV1Service WarehouseConnectedEquipmentService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = WarehouseConnectedEquipmentService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}