using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.RegisteredMeters
{
    public class RegisteredMeterV1ReportContentInfo : TrnReportContentInfo<RegisteredMeterV1Constraints, RegisteredMeterV1Filters>
    {
        public override string DataType => MdmOperationDataType.RegisteredMeters;

        public IRegisteredMeterV1Service RegisteredMeterService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = RegisteredMeterService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}