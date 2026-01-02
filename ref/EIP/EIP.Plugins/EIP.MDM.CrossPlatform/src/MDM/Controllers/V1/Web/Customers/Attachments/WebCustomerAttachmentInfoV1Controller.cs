using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Customers.Attachments
{
    /// <summary>
    /// Web: Customer Attachments (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/customer/attachments", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebCustomerAttachmentInfoV1Controller : MdmAuthorizedController<ICustomerAttachmentV1UnitOfWork>
    {
        public WebCustomerAttachmentInfoV1Controller()
            : this(null)
        {
        }

        public WebCustomerAttachmentInfoV1Controller(ICustomerAttachmentV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ICustomerAttachmentV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCustomerAttachmentV1UnitOfWork(context);
        }

        /// <summary>
        /// Get a Customer Attachment
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Customer Attachment Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="CustomerAttachmentInfoV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<CustomerAttachmentInfoV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CustomerAttachmentV1Service.LoadForApi(id, settings);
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
        /// Search Customers
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="CustomerAttachmentInfoV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="CustomerAttachmentInfoV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<CustomerAttachmentInfoV1>>))]
        public TrnWebApiResult Search([FromUri] CustomerAttachmentInfoV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new CustomerAttachmentInfoV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CustomerAttachmentV1Service.SearchForApi(filters, settings);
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
        /// Enqueue a report on customer attachments
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="CustomerAttachmentInfoV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] CustomerAttachmentInfoV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new CustomerAttachmentInfoV1Filters();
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
        /// Downloads a customer attachment
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Customer Attachment Id</param>
        /// <returns>File content (as a byte array)</returns>
        [Route("attachments/{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<byte>>))]
        public TrnWebApiResult DownloadAttachment(string id)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var fullOutcome = UnitOfWork.CustomerAttachmentV1Service.DownloadAttachmentForApi(id);
                    var outcome = fullOutcome.Data.Content.AsCompleted();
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