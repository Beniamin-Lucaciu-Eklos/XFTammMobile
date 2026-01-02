using System.Collections.Generic;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Resources;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool.Testers
{
    public static class WfmTester
    {
        //public static async Task<ITrnHttpClientOutcome> RequireLicenseAsync(TammMobileLicenseRequestMainInfoV1 tammMobileLicenseRequest)
        //{
        //    string url = $"api/mdm/v1/wfm/tammmobile/licenses/";
        //    return await TestHelper.PerformJsonPostAsync<TammMobileLicenseRequestMainInfoV1, TammMobileLicenseV1>(url, tammMobileLicenseRequest);
        //}

        //public static async Task<ITrnHttpClientOutcome> RevokeLicenseAsync(TammMobileLicenseRequestV1 licenseRequest)
        //{
        //    TrnQueryStringBuilder qsb = GetStringBuilderForRoute(licenseRequest);

        //    string url = $"api/mdm/v1/wfm/tammmobile/licenses/{qsb}";
        //    return await TestHelper.PerformJsonDeleteAsync(url);
        //}

        //public static async Task<ITrnHttpClientOutcome> LoadLicenseAsync(TammMobileLicenseRequestV1 licenseRequest)
        //{
        //    TrnQueryStringBuilder qsb = GetStringBuilderForRoute(licenseRequest);

        //    string url = $"api/mdm/v1/wfm/tammmobile/licenses/{qsb}";
        //    return await TestHelper.PerformJsonGetAsync<TammMobileLicenseV1>(url);
        //}

        public static async Task<TrnHttpClientOutcome<IEnumerable<SecurityKeyV1>>> SearchSecurityKeyV1ForMDMLogTestAsync(PerformOptions options)
        {
            var loginOutcome = await AuthTester.ThrowIfNotLoginAsApplicationAsync(options);

            var relativeUrl = $"api/mdm/v1/wfm/tammmobile/securitykeys/Electric/?filters.DeviceSerialNumber.Value=19B4E5MA800005341&filters.SupplyPointCode.Value=IT250T99990002&filters.Kind.Value[0]=Installer&filters.Kind.Value[1]=Token&deviceSecurityKeysRequest.DeviceSerialNumber=19B4E5MA800005341&deviceSecurityKeysRequest.SupplyPointCode=IT250T99990002&deviceSecurityKeysRequest.DeviceModelCode=ENEL_2G_GETIS&deviceSecurityKeysRequest.DeviceKind=GdM&deviceSecurityKeysRequest.Source=WorkOrder&deviceSecurityKeysRequest.SourceExternalId=10&deviceSecurityKeysRequest.SourceCode=DeviceReprogramming&deviceSecurityKeysRequest.SourceActivityCode=DiagnosticsReset&deviceSecurityKeysRequest.HandHeldId=0025021&deviceSecurityKeysRequest.HandHeldInfo.Brand=samsung&deviceSecurityKeysRequest.HandHeldInfo.Model=SM-N981B&deviceSecurityKeysRequest.HandHeldInfo.OsVersion=12&deviceSecurityKeysRequest.Description=Galaxy%20Note20%205G&deviceSecurityKeysRequest.ApplicationVersion=4.0.17.2&deviceSecurityKeysRequest.Platform=AndroidXamarin&deviceSecurityKeysRequest.DeviceId=0050590d4d5bc6cad5a43c73e01e07afc271320d52efdcacf5379b5ba3ba9aa4";
            return await TestHelper.PerformJsonGetAsync<IEnumerable<SecurityKeyV1>>(relativeUrl, loginOutcome.Outcome.Data.Token, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<IEnumerable<CompanyV1>>> SearchCompaniesAsync(string wfmId, PerformOptions options)
        {
            var relativeUrl = $"api/mdm/v1/wfm/tammmobile/companies/{wfmId}/";
            return await TestHelper.PerformJsonGetAsync<IEnumerable<CompanyV1>>(relativeUrl, null, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<IEnumerable<OperatorV1>>> SearchOperatorsAsync(string wfmId, PerformOptions options)
        {
            var relativeUrl = $"api/mdm/v1/wfm/tammmobile/operators/{wfmId}/";
            return await TestHelper.PerformJsonGetAsync<IEnumerable<OperatorV1>>(relativeUrl, null, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<IEnumerable<SwSettingV1>>> SearchSwSettingsAsync(string wfmId, PerformOptions options)
        {
            var relativeUrl = $"api/mdm/v1/wfm/tammmobile/swsettings/{wfmId}/";
            return await TestHelper.PerformJsonGetAsync<IEnumerable<SwSettingV1>>(relativeUrl, null, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<IEnumerable<TammMobileResourceV1>>> SearchMobileResourcesAsync(PerformOptions options)
        {
            var relativeUrl = $"api/mdm/v1/wfm/tammmobile/resources/";
            return await TestHelper.PerformJsonGetAsync<IEnumerable<TammMobileResourceV1>>(relativeUrl, null, options).ConfigureAwait(false);
        }
    }
}
