using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData
{
    public class CurrentDeviceDataV1ReportContentInfo : TrnReportContentInfo<CurrentDeviceDataV1Constraints, CurrentDeviceDataV1Filters>
    {
        public override string DataType => MdmOperationDataType.Parameters;

        public ICurrentDeviceDataV1Service Service { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = Service.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}