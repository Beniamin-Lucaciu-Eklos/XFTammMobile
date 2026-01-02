using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour
{
    public class QuarterHourLoadProfileV1ReportContentInfo : TrnReportContentInfo<QuarterHourlyLoadProfileV1Constraints, QuarterHourlyLoadProfileV1Filters>
    {
        public override string DataType => MdmOperationDataType.MontlyLoadProfile;

        public IQuarterHourLoadProfileV1Service QuarterHourLoadProfileService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = QuarterHourLoadProfileService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}