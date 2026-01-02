using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Users.SwNotifications
{
    /// <summary>
    /// Web: Sw Notifications (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/userswnotifications", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkSwNotificationV1Controller : MdmAuthorizedController<ISwNotificationV1UnitOfWork>
    {
        public WebFrameworkSwNotificationV1Controller()
            : this(null)
        {
        }

        public WebFrameworkSwNotificationV1Controller(ISwNotificationV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISwNotificationV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSwNotificationV1UnitOfWork(context);
        }

        /// <summary>
        /// Get a notification
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Notification Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="SwNotificationV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<SwNotificationV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwNotificationV1Service.LoadForApi(id, settings);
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
        /// Search notifications
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwNotificationV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="SwNotificationV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwNotificationV1>>))]
        public TrnWebApiResult Search([FromUri] SwNotificationV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new SwNotificationV1Filters();                    
                    settings = settings ?? new TrnSearchSettingsV1() ;
                    var outcome = UnitOfWork.SwNotificationV1Service.SearchForApi(filters, settings);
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
        /// Download Attachment ???
        /// </summary>
        /// <version>1</version>
        /// <param name="id">SwNotification Id</param>
        /// <returns></returns>
        [Route("attachments/{id}")]
        [HttpGet]
        public TrnWebApiResult DownloadAttachment(string id)
        {
            try
            {
                throw new TrnNotSupportedException($"attachments/{id}");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Enqueue a report
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwNotificationV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] SwNotificationV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new SwNotificationV1Filters();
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
        /// Updates a notification
        /// </summary>
        /// <version>1</version>
        /// <param name="swNotification">Notification to update</param>
        /// <returns>The updated <see cref="SwNotificationV1"/></returns>
        [Route()]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<SwNotificationV1>))]
        public TrnWebApiResult Update(SwNotificationV1 swNotification)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwNotificationV1Service.Update(swNotification);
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
        /// Updates a list of notifications
        /// </summary>
        /// <version>1</version>
        /// <param name="swNotifications">Notifications to update</param>
        /// <returns>The created list of <see cref="SwNotificationV1"/></returns>
        [Route("dataset/")]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwNotificationV1>>))]
        public TrnWebApiResult UpdateForDataSet(List<SwNotificationV1> swNotifications)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwNotificationV1Service.UpdateForDataSet(swNotifications);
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
        /// Create and Dispatch notification 
        /// </summary>
        /// <version>1</version>
        /// <param name="userId">User id to dispatch notification</param>
        /// <param name="notificationInfo">Notification to dispatch</param>
        /// <returns>The dispatched <see cref="SwNotificationV1"/></returns>
        [Route("dispatch/{userId}")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwNotificationV1>))]
        public TrnWebApiResult CreateAndDispatch(string userId, [FromBody] NotificationInfoV1 notificationInfo)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwNotificationV1Service.CreateAndDispatch(userId, notificationInfo, false, new NotificationBroadcaster());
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
        /// Replace and dispatch notification 
        /// </summary>
        /// <version>1</version>
        /// <param name="userId">User id to dispatch notification</param>
        /// <param name="notificationInfo">Notification to dispatch</param>
        /// <returns>The dispatched <see cref="SwNotificationV1"/></returns>
        [Route("replaceanddispatch/{userId}")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwNotificationV1>))]
        public TrnWebApiResult ReplaceAndDispatch(string userId, [FromBody] NotificationInfoV1 notificationInfo)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwNotificationV1Service.CreateAndDispatch(userId, notificationInfo, true, new NotificationBroadcaster());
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