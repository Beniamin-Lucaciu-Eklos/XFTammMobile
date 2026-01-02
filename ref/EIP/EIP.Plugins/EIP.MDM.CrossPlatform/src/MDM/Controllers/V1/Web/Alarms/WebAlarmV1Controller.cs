using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Alarms
{
    [SwaggerTag("WebAlarmV1", AddToDocument = true, Description = "Alarms")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/alarms", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebAlarmV1Controller : MdmAuthorizedController<IAlarmV1UnitOfWork>
    {
        public WebAlarmV1Controller()
            : this(null)
        {
        }

        public WebAlarmV1Controller(IAlarmV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IAlarmV1UnitOfWork BuildUnitOfWork()
        {
            return DependencyResolverV1.GetAlarmV1UnitOfWork(BuildContext());
        }

        /// <summary>
        /// Search alarms
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="WebAlarmV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WebAlarmV1"/> that matched the search criteria</returns>
        [Route("{service}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WebAlarmV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, [FromUri] WebAlarmV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new WebAlarmV1Constraints() { Service = service };
                    filters = filters ?? new WebAlarmV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.AlarmV1Service.SearchForApi(constraints, filters, settings);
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
        /// Get alarm extended
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="id">Alarm Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="WebAlarmExtendedV1"/></returns>
        [Route("{service}/{id}/extended")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<WebAlarmExtendedV1>))]
        public TrnWebApiResult LoadForExtended(MdmServiceKind service, string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new WebAlarmV1Constraints() { Service = service };
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.AlarmV1Service.LoadForExtendedForApi(constraints, id, settings);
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
        /// Update alarms status
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="request">See <see cref="MassiveAlarmUpdateStatusRequestV1"/></param>
        /// <returns>List of updated alarms (Id)</returns>
        [Route("{service}/dataset")]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<string>>>))]
        public TrnWebApiResult MassiveUpdate(MdmServiceKind service, MassiveAlarmUpdateStatusRequestV1 request)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var constraints = new WebAlarmV1Constraints() { Service = service };

                    var outcome = UnitOfWork.AlarmV1Service.UpdateForApi(constraints, request);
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
        /// Enqueue a report on alarms
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="WebAlarmV1ReportFilters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, [FromUri] WebAlarmV1ReportFilters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new WebAlarmV1Constraints() { Service = service };
                    filters = filters ?? new WebAlarmV1ReportFilters();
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