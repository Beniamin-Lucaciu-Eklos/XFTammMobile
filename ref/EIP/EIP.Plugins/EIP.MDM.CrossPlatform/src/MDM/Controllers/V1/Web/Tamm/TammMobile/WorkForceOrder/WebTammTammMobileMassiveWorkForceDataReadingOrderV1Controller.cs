using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi;
using Terranova.WebApi.Data;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.TammMobile.WorkForceOrder
{
    /// <summary>
    /// Work force data reading orders
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/tammmobile/massiveworkforcedatareadingorders", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammTammMobileMassiveWorkForceDataReadingOrderV1Controller : MdmAuthorizedController<IMassiveWorkForceDataReadingOrderV1UnitOfWork>
    {
        public WebTammTammMobileMassiveWorkForceDataReadingOrderV1Controller()
            : this(null)
        {
        }

        public WebTammTammMobileMassiveWorkForceDataReadingOrderV1Controller(IMassiveWorkForceDataReadingOrderV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override IMassiveWorkForceDataReadingOrderV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMassiveWorkForceDataReadingOrderV1UnitOfWork(context);
        }

        /// <summary>
        /// Search work force data reading orders
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="MassiveWorkForceDataReadingOrderV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WebMassiveWorkForceDataReadingOrderV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WebMassiveWorkForceDataReadingOrderV1>>))]
        public TrnWebApiResult Search([FromUri] MassiveWorkForceDataReadingOrderV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new MassiveWorkForceDataReadingOrderV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WorkForceDataReadingOrderV1Service.SearchForWebApi(filters, settings);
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
        /// Get a work force data reading orders extended
        /// </summary>
        /// <param name="id">work force data reading order Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="WebMassiveWorkForceDataReadingOrderExtendedV1"/></returns>
        [Route("{id}/extended")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<WebMassiveWorkForceDataReadingOrderExtendedV1>))]
        public TrnWebApiResult LoadForExtended(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkForceDataReadingOrderV1Service.LoadForExtendedForApi(id, settings);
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
        /// Enqueue a work force data reading orders
        /// </summary>
        /// <version>1</version>
        /// <param name="request"></param>
        /// <returns>A <see cref="WebMassiveWorkForceDataReadingOrderV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<WebMassiveWorkForceDataReadingOrderV1>))]
        public TrnWebApiResult Enqueue(WebMassiveWorkForceDataReadingOrderRequestV1 request)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    request ??= new WebMassiveWorkForceDataReadingOrderRequestV1();

                    string requestOperatorId = UnitOfWork.Context.User.OperatorId;

                    UnitOfWork.Framework.LoadUserFile(request.FileId);

                    var uploadFileInfo = new UploadedUserFileInfoV1
                    {
                        File = new TrnWebApiFileInfo() { Kind = TrnWebApiFileKind.Excel },
                        Id = request.FileId,
                        UploadTimestamp = DateTime.Now,
                        UserId = UnitOfWork.Context.User.Id
                    };

                    var outcome = UnitOfWork.WorkForceDataReadingOrderV1Service.Enqueue(request, PluginSettings.TAMMPluginCode, uploadFileInfo, requestOperatorId);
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
        /// Updates work force data reading orders
        /// </summary>
        /// <version>1</version>
        /// <param name="request">work force data reading orders to update</param>
        /// <returns>The updated <see cref="WebMassiveWorkForceDataReadingOrderV1"/></returns>
        [Route()]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<WebMassiveWorkForceDataReadingOrderV1>))]
        public TrnWebApiResult Update(WebMassiveWorkForceDataReadingOrderActionRequestV1 request)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkForceDataReadingOrderV1Service.UpdateForWebApi(request);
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
        /// Enqueue a report on work force data reading orders
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="MassiveWorkForceDataReadingOrderV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] MassiveWorkForceDataReadingOrderV1Filters filters, [FromUri] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new MassiveWorkForceDataReadingOrderV1Filters();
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

        /// <summary>
        /// Search For Temporary work force data reading request
        /// </summary>
        /// <version>1</version>
        /// <param name="fileId">File Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of<see cref="WorkForceDataReadingOrderRequestV1"/> that matched the search criteria</returns>
        [Route("temporaryrequests/{fileId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WorkForceDataReadingOrderRequestV1>>))]
        public TrnWebApiResult SearchForTemporaryRequests(string fileId, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WorkForceDataReadingOrderV1Service.SearchForTemporaryRequestsForWebApi(fileId, settings);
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
        /// Get a work force data reading outcomes
        /// </summary>
        /// <param name="id">Unique identifier of the readings campaign</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of<see cref="WorkForceDataReadingOrderOutcomeV1"/></returns>
        [Route("{id}/outcomes")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WorkForceDataReadingOrderOutcomeV1>>))]
        public TrnWebApiResult SearchForOutcomes(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkForceDataReadingOrderV1Service.SearchOutcomesForApi(id, settings);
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
        /// Get a work force data reading requests
        /// </summary>
        /// <param name="id">Unique identifier of the readings campaign</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of<see cref="WorkForceDataReadingOrderRequestV1"/></returns>
        [Route("{id}/requests")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WorkForceDataReadingOrderRequestV1>>))]
        public TrnWebApiResult SearchForRequests(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkForceDataReadingOrderV1Service.SearchRequestsForApi(id, settings);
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