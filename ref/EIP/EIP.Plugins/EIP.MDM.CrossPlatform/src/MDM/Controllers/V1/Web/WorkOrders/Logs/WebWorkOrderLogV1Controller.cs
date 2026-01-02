using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.WorkOrders
{
    [SwaggerTag("WebWorkOrderLogV1", AddToDocument = true,
        Description = @"Web: Work Orders Logs (WO).")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/workorderlogs", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebWorkOrderLogV1Controller : MdmAuthorizedController<IWorkOrderLogV1UnitOfWork>
    {
        public WebWorkOrderLogV1Controller()
            : this(null)
        {
        }

        public WebWorkOrderLogV1Controller(IWorkOrderLogV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IWorkOrderLogV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetWorkOrderLogV1UnitOfWork(context);
        }

        /// <summary>
        /// Search for work order logs
        /// </summary>
        /// <param name="workOrderId">Work order Id</param>
        /// <param name="filters">See <see cref="WorkOrderLogV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WorkOrderLogV1"/> that matched the search criteria</returns>
        [Route("{workOrderId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WorkOrderLogV1>>))]
        public TrnWebApiResult Search(string workOrderId, [FromUri] WorkOrderLogV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new WorkOrderLogV1Constraints() { WorkOrderId = workOrderId };
                    filters = filters ?? new WorkOrderLogV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WorkOrderLogV1Service.SearchForApi(constraints, filters, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Enqueue a report.
        /// Result is returned asynchronously via a SignalR broadcaster.
        /// </summary>
        /// <version>1</version>
        /// <param name="workOrderId">Work order Id</param>
        /// <param name="filters">Search criteria: see <see cref="WorkOrderLogV1Filters"/></param>
        /// <param name="settings">Report settings: see <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{workOrderId}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(string workOrderId, [FromUri] WorkOrderLogV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new WorkOrderLogV1Constraints() { WorkOrderId = workOrderId };
                    filters = filters ?? new WorkOrderLogV1Filters();
                    settings = settings ?? new TrnReportSettingsV1();

                    var outcome = UnitOfWork.CreateReport(PluginSettings.TAMMPluginCode, constraints, filters, settings,
                                                            new SwMassiveOperationBroadcaster(), new NotificationBroadcaster(),
                                                            isAsync: AsyncAllowed);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }
    }
}