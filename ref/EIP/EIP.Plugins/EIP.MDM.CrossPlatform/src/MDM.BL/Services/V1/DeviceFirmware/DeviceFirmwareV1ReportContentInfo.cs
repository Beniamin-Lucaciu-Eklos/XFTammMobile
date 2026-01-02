using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceFirmware
{
    public class DeviceFirmwareV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, DeviceFirmwareInfoV1Filters>
    {
        public override string DataType => MdmOperationDataType.DeviceFirmware;

        public IDeviceFirmwareV1Service DeviceFirmwareService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = DeviceFirmwareService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}