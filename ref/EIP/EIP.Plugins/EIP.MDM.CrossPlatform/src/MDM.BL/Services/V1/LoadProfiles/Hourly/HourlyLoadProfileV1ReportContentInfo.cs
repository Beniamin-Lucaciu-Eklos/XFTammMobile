using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public class HourlyLoadProfileV1ReportContentInfo : TrnReportContentInfo<HourlyLoadProfileV1Constraints, HourlyLoadProfileV1Filters>
    {
        public override string DataType => MdmOperationDataType.HourlyLoadProfile;

        public IHourlyLoadProfileV1Service HourlyLoadProfileService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = HourlyLoadProfileService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}