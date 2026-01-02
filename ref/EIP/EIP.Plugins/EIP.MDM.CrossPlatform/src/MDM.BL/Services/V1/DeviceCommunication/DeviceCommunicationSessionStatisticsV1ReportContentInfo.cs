using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication
{
    public class DeviceCommunicationSessionStatisticsV1ReportContentInfo : TrnReportContentInfo<DeviceCommunicationSessionStatisticsV1Constraints, DeviceCommunicationSessionStatisticsV1Filters>
    {
        public override string DataType => MdmOperationDataType.Records;

        public IDeviceCommunicationSessionStatisticsV1Service Service { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = Service.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}