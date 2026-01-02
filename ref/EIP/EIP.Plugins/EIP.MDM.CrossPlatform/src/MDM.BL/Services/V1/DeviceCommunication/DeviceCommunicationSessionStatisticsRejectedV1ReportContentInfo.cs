using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication
{
    public class DeviceCommunicationSessionStatisticsRejectedV1ReportContentInfo : TrnReportContentInfo<DeviceCommunicationSessionStatisticsRejectedV1Constraints, DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters>
    {
        public override string DataType => MdmOperationDataType.CommunicationsRejected;

        public IDeviceCommunicationSessionStatisticsRejectedV1Service Service { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = Service.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}