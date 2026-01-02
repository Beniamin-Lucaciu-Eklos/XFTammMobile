using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi;
using Terranova.WebApi.Data;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.TammMobile.Licenses
{
    /// <summary>
    /// Work force order
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/tammmobile/workforceorders", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammTammMobileWorkForceOrderV1Controller : MdmAuthorizedController<IWorkForceOrderV1UnitOfWork>
    {
        public WebTammTammMobileWorkForceOrderV1Controller()
            : this(null) { }

        public WebTammTammMobileWorkForceOrderV1Controller(IWorkForceOrderV1UnitOfWork uow)
            : base(uow) { }

        public override IWorkForceOrderV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetWorkForceOrdersV1UnitOfWork(context);
        }

        /// <summary>
        /// Get a work orders extended
        /// </summary>
        /// <param name="id">Work Order Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="WebWorkForceOrderExtendedV1"/></returns>
        [Route("{id}/extended")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<WebWorkForceOrderExtendedV1>))]
        public TrnWebApiResult LoadForExtended(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkOrderV1Service.LoadForWorkForceOrderExtendedWebApi(id, settings);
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
        /// <param name="externalId">Work Order External Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="WebWorkForceOrderExtendedV1"/></returns>
        [Route("externallinks/{externalid}/extended")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<WebWorkForceOrderExtendedV1>))]
        public TrnWebApiResult LoadForExtendedByExternalId(string externalId, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkOrderV1Service.LoadForWorkForceOrderExtendedWebApiByExternalId(externalId, settings);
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
        /// Search work force orders
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="WorkForceOrderV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WebWorkForceOrderV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WebWorkForceOrderV1>>))]
        public TrnWebApiResult Search([FromUri] WorkForceOrderV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new WorkForceOrderV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WorkOrderV1Service.SearchForWorkForceOrderWebApi(filters, settings);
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
        /// <returns>The updated <see cref="WebWorkForceOrderV1"/></returns>
        [Route()]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<WebWorkForceOrderV1>))]
        public TrnWebApiResult Update(WorkForceOrderActionRequestV1 actionRequest)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    TrnDataOutcome<WebWorkForceOrderV1> outcome = UnitOfWork.WorkOrderV1Service.UpdateForWorkForceOrderWebApi(actionRequest);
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
        /// Enqueue a list of work force order
        /// </summary>
        /// <version>1</version>
        /// <param name="requests">WO to enqueue</param>
        /// <param name="settings"></param>
        /// <returns>The list of WO items enqueued, see <see cref="WebWorkForceOrderV1"/></returns>
        [Route("dataset")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<WebWorkForceOrderV1>>>))]
        public TrnWebApiResult Enqueue(List<WebWorkForceOrderRequestV1> requests, [FromUri] TrnDataItemOutcomeSettings settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnDataItemOutcomeSettings();

                    string requestOperatorId = UnitOfWork.Context.User.OperatorId;

                    var outcome = UnitOfWork.WorkOrderV1Service.EnqueueForDataSetWorkForceOrderWebApi(requests, requestOperatorId, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        [Route("imports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueImport(WebWorkForceOrderImportRequestV1 request)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    request = request ?? new WebWorkForceOrderImportRequestV1();

                    string requestOperatorId = UnitOfWork.Context.User.OperatorId;

                    UnitOfWork.Framework.LoadUserFile(request.FileId);

                    var uploadFileInfo = new UploadedUserFileInfoV1
                    {
                        File = new TrnWebApiFileInfo() { Kind = TrnWebApiFileKind.Excel },
                        Id = request.FileId,
                        UploadTimestamp = DateTime.Now,
                        UserId = UnitOfWork.Context.User.Id
                    };

                    InternalSwMassiveOperationInfoV1 outcome = UnitOfWork.Framework.EnqueueSoftwareMassiveOperation
                    (
                        PluginSettings.TAMMPluginCode,
                        TrnOperationKind.Import,
                        TrnOperationTarget.NewData,
                        uploadFileInfo,
                        MdmOperationDataType.ImportMassiveWorkForceOrder,
                        request.Service,
                        UnitOfWork.Context.User.Id,
                        requestOperatorId
                    );

                    return outcome.AsCompleted();
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Enqueue a report on work force orders
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="WorkForceOrderV1ReportFilters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] WorkForceOrderV1ReportFilters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new WorkForceOrderV1ReportFilters();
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