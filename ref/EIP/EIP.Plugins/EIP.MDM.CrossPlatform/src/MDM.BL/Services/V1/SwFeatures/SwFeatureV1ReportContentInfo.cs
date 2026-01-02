using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwFeatures
{
    public class SwFeatureV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, SwFeatureV1Filters>
    {
        public override string DataType => MdmOperationDataType.SwFeatures;

        public ISwFeatureV1Service SwFeatureItemService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = SwFeatureItemService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}