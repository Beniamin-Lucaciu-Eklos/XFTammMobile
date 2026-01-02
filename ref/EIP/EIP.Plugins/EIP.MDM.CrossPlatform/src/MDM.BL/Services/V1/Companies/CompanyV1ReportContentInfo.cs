using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies
{
    public class CompanyV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, CompanyV1Filters>
    {
        public override string DataType => MdmOperationDataType.Companies;

        public ICompanyV1Service CompanyService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = CompanyService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}