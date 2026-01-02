using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool.Testers
{
    public static class CompanyProfilesTester
    {
        public static async Task<TrnHttpClientOutcome<CompanyProfileV1>> GetCompanyProfilesByIdAsync(string companyProfileId, PerformOptions options)
        {
            var loginOutcome = await AuthTester.ThrowIfNotLoginAsApplicationAsync(options);

            TrnQueryStringBuilder qsb = new TrnQueryStringBuilder();

            if (!companyProfileId.IsNullOrEmpty())
                qsb.AddQuery("id", companyProfileId);
            var relativeUrl = $"api/mdm/v1/web/framework/companyprofiles/{qsb}";

            return await TestHelper.PerformJsonGetAsync<CompanyProfileV1>(relativeUrl, loginOutcome.Outcome.Data.Token, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<CompanyProfileV1>> InsertCompanyProfileAsync(CompanyProfileV1 companyProfile, PerformOptions options)
        {
            var relativeUrl = $"api/mdm/v1/web/framework/companyprofiles/";
            return await TestHelper.PerformJsonPostAsync(companyProfile, relativeUrl, null, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<CompanyProfileV1>> UpdateCompanyProfileAsync(CompanyProfileV1 companyProfile, PerformOptions options)
        {
            var relativeUrl = $"api/mdm/v1/web/framework/companyprofiles/";
            return await TestHelper.PerformJsonPutAsync(companyProfile, relativeUrl, null, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<SwMassiveOperationInfoV1>> EnqueueReportAsync(PerformOptions options)
        {
            var loginOutcome = await AuthTester.ThrowIfNotLoginAsApplicationAsync(options);

            StringBuilder sbQueryString = new StringBuilder();

            sbQueryString.Append("?filters.Kind.Value[0]=Holding");
            sbQueryString.Append("&filters.Kind.Value[1]=Owner");

            sbQueryString.Append("&settings.Properties[0].Name=Description");
            sbQueryString.Append("&settings.Properties[0].Text=Name");

            sbQueryString.Append("&settings.Properties[1].Name=Id");
            sbQueryString.Append("&settings.Properties[1].Text=Id");

            sbQueryString.Append("&settings.Properties[2].Name=Kind");
            sbQueryString.Append("&settings.Properties[2].Text=Type");
            sbQueryString.Append("&settings.Properties[3].Name=LinkedCompaniesSize");
            sbQueryString.Append("&settings.Properties[3].Text=Linked Companies");
            sbQueryString.Append("&settings.Target=ReportForDownload&settings.FileKind=Excel");

            var relativeUrl = $"api/mdm/v1/web/framework/companyprofiles/reports?{sbQueryString}";
            return await TestHelper.PerformJsonPostAsync<SwMassiveOperationInfoV1>(null, relativeUrl, loginOutcome.Outcome.Data.Token, options).ConfigureAwait(false);
        }
    }
}
