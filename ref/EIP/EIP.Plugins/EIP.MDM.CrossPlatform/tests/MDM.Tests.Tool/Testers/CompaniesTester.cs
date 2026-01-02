using System.Collections.Generic;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool.Testers
{
    public static class CompaniesTester
    {
        public static async Task<TrnHttpClientOutcome<CompanyV1>> GetCompany(string companyId, PerformOptions options)
        {
            var loginOutcome = await AuthTester.ThrowIfNotLoginAsApplicationAsync(options);

            var relativeUrl = $"api/mdm/v1/web/framework/companies/{companyId}";

            return await TestHelper.PerformJsonGetAsync<CompanyV1>(relativeUrl, loginOutcome.Outcome.Data.Token, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<IEnumerable<CompanyV1>>> GetCompanies(PerformOptions options)
        {
            var loginOutcome = await AuthTester.ThrowIfNotLoginAsApplicationAsync(options);

            var relativeUrl = $"api/mdm/v1/web/framework/companies/";

            return await TestHelper.PerformJsonGetAsync<IEnumerable<CompanyV1>>(relativeUrl, loginOutcome.Outcome.Data.Token, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<IEnumerable<CompanyV1>>> GetCompaniesByCompanyProfile(string companyProfileId, PerformOptions options)
        {
            var loginOutcome = await AuthTester.ThrowIfNotLoginAsApplicationAsync(options);

            TrnQueryStringBuilder qsb = new TrnQueryStringBuilder();
            qsb.AddQuery("filters.Id.Value", companyProfileId);

            var relativeUrl = $"api/mdm/v1/web/framework/companies/{qsb}";

            return await TestHelper.PerformJsonGetAsync<IEnumerable<CompanyV1>>(relativeUrl, loginOutcome.Outcome.Data.Token, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<IEnumerable<CompanyV1>>> GetCompaniesNotInCompanyProfileAsync(string companyProfileId, PerformOptions options)
        {
            var loginOutcome = await AuthTester.ThrowIfNotLoginAsApplicationAsync(options);

            TrnQueryStringBuilder qsb = new TrnQueryStringBuilder();
            qsb.AddQuery("filters.Id.Value", companyProfileId);
            qsb.AddQuery("filters.Id.Mode", "NotEqual");
            var relativeUrl = $"api/mdm/v1/web/framework/companies/{qsb}";

            return await TestHelper.PerformJsonGetAsync<IEnumerable<CompanyV1>>(relativeUrl, loginOutcome.Outcome.Data.Token, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<CompanyV1>> CreateCompanyAsync(CompanyV1 company, PerformOptions options)
        {
            var relativeUrl = $"api/mdm/v1/web/framework/companies/";
            return await TestHelper.PerformJsonPostAsync(company, relativeUrl, null, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<CompanyV1>> UpdateCompanyAsync(CompanyV1 company, PerformOptions options)
        {
            var relativeUrl = $"api/mdm/v1/web/framework/companies/";
            return await TestHelper.PerformJsonPutAsync(company, relativeUrl, null, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<object>> EnqueueReportAsync(PerformOptions options)
        {
            var loginOutcome = await AuthTester.ThrowIfNotLoginAsApplicationAsync(options);

            string queryString = "FileKind=Excel&Target=ReportForDownload";
            var relativeUrl = $"api/mdm/v1/web/framework/companies/reports?{queryString}";
            return await TestHelper.PerformJsonPostAsync<object>(null, relativeUrl, loginOutcome.Outcome.Data.Token, options).ConfigureAwait(false);
        }
    }
}
