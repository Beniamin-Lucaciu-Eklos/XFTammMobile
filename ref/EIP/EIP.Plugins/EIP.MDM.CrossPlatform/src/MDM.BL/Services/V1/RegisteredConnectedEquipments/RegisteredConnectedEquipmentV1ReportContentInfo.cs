using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredConnectedEquipments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.RegisteredConnectedEquipments
{
    public class RegisteredConnectedEquipmentV1ReportContentInfo : TrnReportContentInfo<RegisteredConnectedEquipmentV1Constraints, RegisteredConnectedEquipmentV1Filters>
    {
        public override string DataType => MdmOperationDataType.RegisteredConnectedEquipments;

        public IRegisteredConnectedEquipmentV1Service RegisteredConnectedEquipmentService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = RegisteredConnectedEquipmentService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}