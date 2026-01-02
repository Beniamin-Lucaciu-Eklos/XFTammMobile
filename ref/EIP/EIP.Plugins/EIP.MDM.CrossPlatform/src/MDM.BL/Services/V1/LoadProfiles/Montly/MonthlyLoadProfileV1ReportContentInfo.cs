using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public class MonthlyLoadProfileV1ReportContentInfo : TrnReportContentInfo<MonthlyLoadProfileV1Constraints, MonthlyLoadProfileV1Filters>
    {
        public override string DataType => MdmOperationDataType.MontlyLoadProfile;

        public IMonthlyLoadProfileV1Service MontlyLoadProfileService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = MontlyLoadProfileService.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}