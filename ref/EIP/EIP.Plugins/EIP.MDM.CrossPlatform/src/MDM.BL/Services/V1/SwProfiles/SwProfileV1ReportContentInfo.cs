using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwProfiles
{
    public class SwProfileV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, SwProfileV1Filters>
    {
        public override string DataType => MdmOperationDataType.SwProfiles;

        public ISwProfileV1Service SwProfileService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SwProfileService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}