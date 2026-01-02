using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands
{
    public class CommandV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, StandAloneCommandV1Filters>
    {
        public override string DataType => MdmOperationDataType.Commands;

        public ICommandV1Service CommandService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = CommandService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}