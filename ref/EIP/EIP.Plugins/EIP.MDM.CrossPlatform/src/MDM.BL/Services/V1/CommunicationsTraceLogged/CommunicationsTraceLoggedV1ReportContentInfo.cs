using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged
{
    public class CommunicationsTraceLoggedV1ReportContentInfo : TrnReportContentInfo<CommunicationsTraceLoggedV1Constraints, CommunicationsTraceLoggedV1Filters>
    {
        public override string DataType => MdmOperationDataType.CommunicationsTraceLogged;

        public ICommunicationsTraceLoggedV1Service CommunicationsTraceLoggedV1Service { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = CommunicationsTraceLoggedV1Service.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}