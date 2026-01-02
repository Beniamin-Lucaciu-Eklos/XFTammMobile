using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.CompanyProfiles
{
    public class CompanyProfileV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, CompanyProfileV1Filters>
    {
        public override string DataType => MdmOperationDataType.CompanyProfiles;

        public ICompanyProfileV1Service CompanyProfileService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = CompanyProfileService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}
