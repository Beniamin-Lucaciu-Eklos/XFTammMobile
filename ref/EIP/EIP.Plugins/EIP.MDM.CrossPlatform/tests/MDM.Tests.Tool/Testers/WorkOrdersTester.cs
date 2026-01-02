using System.Collections.Generic;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool.Testers
{
    public static class WorkOrdersTester
    {
        public static async Task<TrnHttpClientOutcome<IEnumerable<WorkOrderV1>>> GetWorkOrders(PerformOptions options)
        {
            var loginOutcome = await AuthTester.ThrowIfNotLoginAsApplicationAsync(options);

            var relativeUrl = "api/mdm/v1/web/workorders/";
            return await TestHelper.PerformJsonGetAsync<IEnumerable<WorkOrderV1>>(relativeUrl, loginOutcome.Outcome.Data.Token, options).ConfigureAwait(false);
        }

        public static async Task<TrnHttpClientOutcome<WorkOrderV1>> PatchWorkOrderAsync(WorkOrderActionRequestV1 workOrder, PerformOptions options)
        {
            var loginOutcome = await AuthTester.ThrowIfNotLoginAsApplicationAsync(options);

            var relativeUrl = $"api/mdm/v1/erp/workorders/";
            return await TestHelper.PerformJsonPatchAsync<WorkOrderActionRequestV1, WorkOrderV1>(workOrder, relativeUrl, loginOutcome.Outcome.Data.Token, options).ConfigureAwait(false);
        }
    }
}
