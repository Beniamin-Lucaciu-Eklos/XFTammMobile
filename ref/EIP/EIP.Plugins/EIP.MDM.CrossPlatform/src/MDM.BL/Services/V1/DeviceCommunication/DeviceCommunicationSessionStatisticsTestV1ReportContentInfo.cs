using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication
{
    public class DeviceCommunicationSessionStatisticsTestV1ReportContentInfo : TrnReportContentInfo<DeviceCommunicationSessionStatisticsTestV1Constraints, DeviceCommunicationTestV1Filters>
    {
        public override string DataType => MdmOperationDataType.CommunicationTest;

        public IDeviceCommunicationSessionStatisticsV1Service Service { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = Service.SearchForDeviceCommunicationSessionStatisticsTestReport(Constraints, Filters, Settings);
            return data;
        }
    }
}