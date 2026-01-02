using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunicationPeriod
{
    public class DeviceCommunicationPeriodV1ReportContentInfo : TrnReportContentInfo<DeviceCommunicationPeriodInfoV1Constraints, WebDeviceCommunicationPeriodInfoV1Filters>
    {
        public override string DataType => MdmOperationDataType.MonthlyCommunications; 

        public IDeviceCommunicationPeriodInfoV1Service DeviceCommunicationPeriodInfoV1Service { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = DeviceCommunicationPeriodInfoV1Service.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}
