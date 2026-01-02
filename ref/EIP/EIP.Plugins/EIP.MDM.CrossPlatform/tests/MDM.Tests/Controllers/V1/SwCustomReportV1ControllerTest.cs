using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwCustomReports;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.SwCustomReports;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi;
using Terranova.WebApi.Data;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class SwCustomReportV1ControllerTest : MdmNonParallelTester
    {
        [Fact(Skip = "For debug use only")]
        public void TestCustomReport()
        {
            using (var uow = DependencyResolverV1.GetSwCustomReportV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSwCustomReportV1Controller controller = new WebSwCustomReportV1Controller(uow).SetupForTest();

                    SwCustomReportV1Filters filtersCustomReport = new SwCustomReportV1Filters();
                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();
                    var resultSearch = controller.Search(filtersCustomReport, settings) as TrnWebApiResult<TrnDtoCollection>;
                    HttpResponseMessage responseSearch = resultSearch.ExecuteAsync(CancellationToken.None).Result;
                    var items = resultSearch.Content.Data.ConvertTo<List<SwCustomReportV1>>();

                    TrnReportSettingsV1 reportSettings = new TrnReportSettingsV1();
                    reportSettings.FileKind = TrnWebApiFileKind.Excel;
                    reportSettings.Target = TrnOperationTarget.ReportForDownload;

                    var resultEnqueue = controller.EnqueueCustomReport(items.Last().Id, null, reportSettings);
                    HttpResponseMessage responseEnqueue = resultEnqueue.ExecuteAsync(CancellationToken.None).Result;

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "For debug use only")]
        public void TestCustomReportWithRawQuery()
        {
            using (var uow = DependencyResolverV1.GetSwCustomReportV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    string query = uow.Encryptor.Encrypt("select idh as 'Profilo aziendale', KLGN as 'Chiave della LGN' from LGN");

                    var filters = new SwCustomReportV1ExecutionFilters
                    {
                        RawQuery = query,
                    };

                    TrnReportSettingsV1 reportSettings = new TrnReportSettingsV1();
                    reportSettings.FileKind = TrnWebApiFileKind.Excel;
                    reportSettings.Target = TrnOperationTarget.ReportForDownload;

                    using (var uowCustomReportV1Execution = new SwCustomReportV1ExecutionUnitOfWork(uow.Context))
                    {
                        var outcome = uowCustomReportV1Execution.CreateReport(PluginSettings.TAMMPluginCode, TrnConstraints.Empty, filters, reportSettings, new SwMassiveOperationBroadcaster(), new NotificationBroadcaster(), isAsync: false);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}