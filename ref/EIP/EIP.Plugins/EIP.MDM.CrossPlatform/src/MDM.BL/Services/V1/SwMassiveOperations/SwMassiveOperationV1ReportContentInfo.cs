using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations
{
    public class SwMassiveOperationV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, SwMassiveOperationV1Filters>
    {
        public override string DataType => MdmOperationDataType.SwMassiveOperations;

        public ISwMassiveOperationV1Service SwMassiveOperationService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SwMassiveOperationService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}