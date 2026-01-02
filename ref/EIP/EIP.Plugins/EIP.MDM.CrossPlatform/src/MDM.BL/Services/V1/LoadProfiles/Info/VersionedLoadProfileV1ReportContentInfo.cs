using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public class AnalysisLoadProfileV1ReportContentInfo : TrnReportContentInfo<VersionedLoadProfileInfoV1Constraints, VersionedLoadProfileInfoV1Filters>
    {
        public override string DataType => MdmOperationDataType.VersionedLoadProfile;

        public ILoadProfileV1Service LoadProfileInfoService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = LoadProfileInfoService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}