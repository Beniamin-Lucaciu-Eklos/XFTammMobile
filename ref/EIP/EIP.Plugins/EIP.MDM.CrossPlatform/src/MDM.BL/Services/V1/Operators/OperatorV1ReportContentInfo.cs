using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Operators
{
    public class OperatorV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, OperatorV1Filters>
    {
        public override string DataType => MdmOperationDataType.Operators;

        public IOperatorV1Service OperatorService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = OperatorService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}