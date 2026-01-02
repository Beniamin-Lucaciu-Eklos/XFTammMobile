using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwCustomReports
{
    public class SwCustomReportV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, SwCustomReportV1Filters>
    {
        public override string DataType => MdmOperationDataType.SwCustomReport;

        public ISwCustomReportV1Service SwCustomReportService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SwCustomReportService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}