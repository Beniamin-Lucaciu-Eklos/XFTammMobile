using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwCustomReports
{
    public class SwCustomReportV1ExecutionReportContentInfo : TrnReportContentInfo<ITrnConstraints, SwCustomReportV1ExecutionFilters>
    {
        public override string DataType => MdmOperationDataType.SwCustomReport;

        public ISwCustomReportV1Service SwCustomReportService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SwCustomReportService.SearchForCustomReport(Filters, Settings);
            Settings.Properties = data.Properties;
            return data;
        }
    }
}