using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.DeviceCommunicationPeriod
{
    [SwaggerTag("WebDeviceCommunicationPeriodInfoV1", AddToDocument = true, Description = "Device communication period")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/devicecommunicationperiodinformations", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebDeviceCommunicationPeriodInfoV1Controller : MdmAuthorizedController<IDeviceCommunicationPeriodInfoV1UnitOfWork>
    {
        public WebDeviceCommunicationPeriodInfoV1Controller()
             : this(null)
        {
        }

        public WebDeviceCommunicationPeriodInfoV1Controller(IDeviceCommunicationPeriodInfoV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IDeviceCommunicationPeriodInfoV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetDeviceCommunicationPeriodInfoV1UnitOfWork(context);
        }

        /// <summary>
        /// Search Device Communication Periods
        /// </summary>
        /// <param name="service"></param>
        /// <param name="filters">See <see cref="WebDeviceCommunicationPeriodInfoV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WebDeviceCommunicationPeriodInfoV1"/> that matched the search criteria</returns>
        [Route("{service}/")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WebDeviceCommunicationPeriodInfoV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, [FromUri] WebDeviceCommunicationPeriodInfoV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new WebDeviceCommunicationPeriodInfoV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceCommunicationPeriodInfoV1Service.SearchForApi(service, filters, settings);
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
        /// Get device Communication Periods
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="day">day Communication Periods</param>
        /// <param name="deviceid">Device id Communication Periods <see cref="TrnSearchSettingsV1"/></param>
        /// <param name="settings"></param>
        /// <returns>A <see cref="WebDailyDeviceCommunicationInfoV1"/></returns>
        [Route("{service}/{day}/{deviceid}/")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<WebDailyDeviceCommunicationInfoV1>))]
        public TrnWebApiResult Load(MdmServiceKind service, string day, string deviceid, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceCommunicationPeriodInfoV1Service.LoadForApi(service, day, deviceid, settings);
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
        /// Enqueue a report on device communications
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="WebDeviceCommunicationPeriodInfoV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, [FromUri] WebDeviceCommunicationPeriodInfoV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new DeviceCommunicationPeriodInfoV1Constraints() { Service = service };
                    filters = filters ?? new WebDeviceCommunicationPeriodInfoV1Filters();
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