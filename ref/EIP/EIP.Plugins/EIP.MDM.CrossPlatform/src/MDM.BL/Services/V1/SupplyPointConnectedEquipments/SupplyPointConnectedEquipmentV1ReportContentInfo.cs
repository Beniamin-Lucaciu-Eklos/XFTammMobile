using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConnectedEquipments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointConnectedEquipments
{
    public class SupplyPointConnectedEquipmentV1ReportContentInfo : TrnReportContentInfo<SupplyPointConnectedEquipmentV1Constraints, SupplyPointConnectedEquipmentV1Filters>
    {
        public override string DataType => MdmOperationDataType.SupplyPointConnectedEquipments;

        public ISupplyPointConnectedEquipmentV1Service SupplyPointConnectedEquipmentService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SupplyPointConnectedEquipmentService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}