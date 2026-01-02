using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices
{
    public class WarehouseDeviceV1ReportContentInfo : TrnReportContentInfo<WarehouseDeviceV1Constraints, WarehouseDeviceV1Filters>
    {
        public override string DataType => MdmOperationDataType.WarehouseDevices;

        public IWarehouseDeviceV1Service WarehouseDeviceService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = WarehouseDeviceService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}
