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
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.WorkOrders
{
    [SwaggerTag("WebWorkOrderV1", AddToDocument = true,
        Description = @"Web: Work Orders (WO).")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/workorders", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebWorkOrderV1Controller : MdmAuthorizedController<IWorkOrderV1UnitOfWork>
    {
        public WebWorkOrderV1Controller()
            : this(null)
        {
        }

        public WebWorkOrderV1Controller(IWorkOrderV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IWorkOrderV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetWorkOrdersV1UnitOfWork(context);
        }

        /// <summary>
        /// Get a work orders
        /// </summary>
        /// <param name="id">Work Order Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="WebWorkOrderV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<WebWorkOrderV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkOrderV1Service.LoadForWebApi(id, settings);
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
        /// Get a work orders extended
        /// </summary>
        /// <param name="id">Work Order Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="WebWorkOrderExtendedV1"/></returns>
        [Route("{id}/extended")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<WebWorkOrderExtendedV1>))]
        public TrnWebApiResult LoadForExtended(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkOrderV1Service.LoadForExtendedWebApi(id, settings);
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
        /// Search for work orders
        /// </summary>
        /// <param name="filters">See <see cref="WorkOrderV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WebWorkOrderV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WebWorkOrderV1>>))]
        public TrnWebApiResult Search([FromUri] WorkOrderV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new WorkOrderV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WorkOrderV1Service.SearchForWebApi(filters, settings);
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
        /// Enqueues a WO request. Return value represents just a \"take in charge\" of the request.
        /// WO outcome will be returned by a scheduler method.
        /// An Erp - MDM integration is needed, because MDM needs to know the return API to invoke.
        /// </summary>
        /// <version>1</version>
        /// <param name="request">WO to enqueue</param>
        /// <returns>The enqueued <see cref="WebWorkOrderRequestV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<WebWorkOrderV1>))]
        public TrnWebApiResult Enqueue(WebWorkOrderRequestV1 request)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkOrderV1Service.EnqueueForWebApi(request, true);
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
        /// Updates Work Order status.
        /// </summary>
        /// <version>1</version>
        /// <param name="actionRequest">Work order info to update</param>
        /// <returns>The updated <see cref="WebWorkOrderV1"/></returns>
        [Route()]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<WebWorkOrderV1>))]
        public TrnWebApiResult Update(WorkOrderActionRequestV1 actionRequest)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkOrderV1Service.UpdateForWebApi(actionRequest);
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
        /// Enqueue a report on work orders
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="WorkOrderV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] WorkOrderV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new WorkOrderV1Filters();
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