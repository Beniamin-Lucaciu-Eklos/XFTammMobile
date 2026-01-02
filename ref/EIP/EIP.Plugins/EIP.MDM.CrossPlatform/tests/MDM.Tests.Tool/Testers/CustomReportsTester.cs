using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_RPTC;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool.Testers
{
    public static class CustomReportsTester
    {
        public static async Task<TrnHttpClientOutcome<SwCustomReportV1>> Load(PerformOptions options)
        {
            var loginOutcome = await AuthTester.ThrowIfNotLoginAsApplicationAsync(options);

            M_RPTCKEY key = new M_RPTCKEY() { IDN = "0010", KRPTC = "002" };
            string id = key.GetId(MdmApplicationStub.Current.Container.Resolve<ITrnTextEncryptor>());
            string queryString = null;
            var relativeUrl = $"api/mdm/v1/web/swcustomreports/{id}?{queryString}";

            return await TestHelper.PerformJsonGetAsync<SwCustomReportV1>(relativeUrl, loginOutcome.Outcome.Data.Token, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<SwMassiveOperationInfoV1>> EnqueueReportAsyncWithCustomDescription(PerformOptions options)
        {
            M_RPTCKEY key = new M_RPTCKEY() { IDN = "0010", KRPTC = "002" };
            string id = key.GetId(MdmApplicationStub.Current.Container.Resolve<ITrnTextEncryptor>());
            string queryString = "settings.FileKind=Excel&settings.Target=ReportForDownload&settings.Description=Description From Client";
            var relativeUrl = $"api/mdm/v1/web/swcustomreports/enqueuing/{id}/?{queryString}";

            return await TestHelper.PerformJsonPostAsync<SwMassiveOperationInfoV1>(null, relativeUrl, null, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<SwMassiveOperationInfoV1>> EnqueueReportAsync(PerformOptions options)
        {
            M_RPTCKEY key = new M_RPTCKEY() { IDN = "0010", KRPTC = "002" };
            string id = key.GetId(MdmApplicationStub.Current.Container.Resolve<ITrnTextEncryptor>());
            string queryString = "settings.FileKind=Excel&settings.Target=ReportForDownload";
            var relativeUrl = $"api/mdm/v1/web/swcustomreports/enqueuing/{id}/?{queryString}";

            return await TestHelper.PerformJsonPostAsync<SwMassiveOperationInfoV1>(null, relativeUrl, null, options).ConfigureAwait(false);
        }
    }
}
