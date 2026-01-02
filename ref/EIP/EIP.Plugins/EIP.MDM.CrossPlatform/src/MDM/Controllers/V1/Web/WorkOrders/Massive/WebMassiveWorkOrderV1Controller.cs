using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.WorkOrders.Massive
{
    [SwaggerTag("WebMassiveWorkOrderV1", AddToDocument = true,
        Description = @"Web: Massive Work Orders (WO).")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/massiveworkorders", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebMassiveWorkOrderV1Controller : MdmAuthorizedController<IMassiveWorkOrderV1UnitOfWork>
    {
        public WebMassiveWorkOrderV1Controller()
            : this(null)
        {
        }

        public WebMassiveWorkOrderV1Controller(IMassiveWorkOrderV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IMassiveWorkOrderV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMassiveWorkOrdersV1UnitOfWork(context);
        }

        /// <summary>
        /// Get a massive work order
        /// </summary>
        /// <param name="id">Massive work order Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="MassiveWorkOrderV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<MassiveWorkOrderV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkOrderV1Service.LoadMassiveForApi(id, settings);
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
        /// Search for massive work orders
        /// </summary>
        /// <param name="filters">See <see cref="MassiveWorkOrderV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WorkOrderV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<MassiveWorkOrderV1>>))]
        public TrnWebApiResult Search([FromUri] MassiveWorkOrderV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new MassiveWorkOrderV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WorkOrderV1Service.SearchMassiveForApi(filters, settings);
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
        /// Massively enqueues WO items. For each Supply Point / Device, creates separate WO with same Code, Start Date, Due Date, etc.
        /// Return value represents just a \"take in charge\" of each request.
        /// WO outcomes will be returned separately by a scheduler method.
        /// An Erp - MDM integration is needed, because MDM needs to know the return API to invoke.
        /// </summary>
        /// <version>1</version>
        /// <param name="request">WO items to enqueue</param>
        /// <returns>The list of WO items enqueued, see <see cref="WorkOrderReducedV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderReducedV1>>>))]
        public TrnWebApiResult Enqueue(WebMassiveWorkOrderRequestV1 request)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkOrderV1Service.EnqueueForMassiveWebApi(request);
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
        /// <param name="filters">Search criteria: see <see cref="MassiveWorkOrderV1Filters"/></param>
        /// <param name="settings">Report settings: see <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] MassiveWorkOrderV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new MassiveWorkOrderV1Filters();
                    settings = settings ?? new TrnReportSettingsV1();

                    var outcome = UnitOfWork.CreateReport(PluginSettings.TAMMPluginCode, TrnConstraints.Empty, filters, settings,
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