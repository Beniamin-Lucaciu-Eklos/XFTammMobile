using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public class DailyLoadProfileV1ReportContentInfo : TrnReportContentInfo<DailyLoadProfileV1Constraints, DailyLoadProfileV1Filters>
    {
        public override string DataType => MdmOperationDataType.DailyLoadProfile;

        public IDailyLoadProfileV1Service DailyLoadProfileService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = DailyLoadProfileService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}