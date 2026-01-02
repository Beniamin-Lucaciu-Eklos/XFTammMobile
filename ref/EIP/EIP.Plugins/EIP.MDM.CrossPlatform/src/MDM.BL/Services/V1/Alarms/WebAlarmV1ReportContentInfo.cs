using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms
{
    public class WebAlarmV1ReportContentInfo : TrnReportContentInfo<WebAlarmV1Constraints, WebAlarmV1ReportFilters>
    {
        public override string DataType => MdmOperationDataType.Alarms;

        public IAlarmV1Service AlarmService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = AlarmService.SearchForReport(Constraints, Filters, null, Settings);
            return data;
        }
    }
}