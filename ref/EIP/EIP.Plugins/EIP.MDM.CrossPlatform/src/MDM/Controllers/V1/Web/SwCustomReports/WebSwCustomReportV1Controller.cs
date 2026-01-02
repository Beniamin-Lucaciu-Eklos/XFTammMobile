using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwCustomReports;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.SwCustomReports
{
    /// <summary>
    /// Customized reports
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/swcustomreports", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebSwCustomReportV1Controller : MdmAuthorizedController<ISwCustomReportV1UnitOfWork>
    {
        public WebSwCustomReportV1Controller()
            : this(null)
        {
        }

        public WebSwCustomReportV1Controller(ISwCustomReportV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISwCustomReportV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSwCustomReportV1UnitOfWork(context);
        }

        //TODO: unire uow con quella dei custom report
        private ISwCustomReportV1ExecutionUnitOfWork BuildSwCustomReportV1ExecutionUnitOfWork(IMdmContext context)
        {
            string operatorCode = GetEipOperatorCode();
            string token = GetAuthToken();
            string operatorId = GetOperatorId();

            var selfDisposingUnitOfWork = new SwCustomReportV1ExecutionUnitOfWork(context);

            selfDisposingUnitOfWork.CheckCurrentUserAndAcquireIt(operatorCode, token, operatorId);

            return selfDisposingUnitOfWork;
        }

        /// <summary>
        /// Get a custom report
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Custom report Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="SwCustomReportV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<SwCustomReportV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwCustomReportV1Service.LoadForApi(id, settings);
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
        /// Search custom reports
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwCustomReportV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="SwCustomReportV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwCustomReportV1>>))]
        public TrnWebApiResult Search([FromUri] SwCustomReportV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new SwCustomReportV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwCustomReportV1Service.SearchForApi(filters, settings);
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
        /// Enqueue a report on available custom reports
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwCustomReportV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] SwCustomReportV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new SwCustomReportV1Filters();
                    settings = settings ?? new TrnReportSettingsV1();

                    var outcome = UnitOfWork.CreateReport(PluginSettings.TAMMPluginCode, TrnConstraints.Empty, filters, settings, new SwMassiveOperationBroadcaster(), new NotificationBroadcaster(), isAsync: AsyncAllowed);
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
        /// Enqueue a custom report
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Report id</param>
        /// <param name="filters">See <see cref="SwCustomReportV1ExecutionFilters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("enqueuing/{id}")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueCustomReport(string id, [FromUri] SwCustomReportV1ExecutionFilters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new SwCustomReportV1ExecutionFilters();
                    filters.Id = id;
                    settings = settings ?? new TrnReportSettingsV1();

                    TrnDataOutcome<SwMassiveOperationInfoV1> outcome;
                    IMdmContext context = BuildContext();

                    var selfDisposingUnitOfWork = BuildSwCustomReportV1ExecutionUnitOfWork(context);

                    outcome = selfDisposingUnitOfWork.CreateReport(PluginSettings.TAMMPluginCode, TrnConstraints.Empty, filters, settings, new SwMassiveOperationBroadcaster(), new NotificationBroadcaster(), isAsync: AsyncAllowed);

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
        /// Enqueue a custom report with raw query
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwCustomReportV1ExecutionFilters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("enqueuing")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueCustomReportWithRawQuery([FromUri] SwCustomReportV1ExecutionFilters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new SwCustomReportV1ExecutionFilters();
                    settings = settings ?? new TrnReportSettingsV1();

                    TrnDataOutcome<SwMassiveOperationInfoV1> outcome;
                    IMdmContext context = BuildContext();

                    var selfDisposingUnitOfWork = BuildSwCustomReportV1ExecutionUnitOfWork(context);

                    outcome = selfDisposingUnitOfWork.CreateReport(PluginSettings.TAMMPluginCode, TrnConstraints.Empty, filters, settings, new SwMassiveOperationBroadcaster(), new NotificationBroadcaster(), isAsync: AsyncAllowed);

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