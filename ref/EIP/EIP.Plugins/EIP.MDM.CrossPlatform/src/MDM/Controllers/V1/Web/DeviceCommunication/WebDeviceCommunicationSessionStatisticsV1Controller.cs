using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.DeviceCommunication
{
    [SwaggerTag("WebDeviceCommunicationSessionStatisticsV1", AddToDocument = true, Description = "Device communication session statistics")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/devicecommunicationsessionstatistics", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebDeviceCommunicationSessionStatisticsV1Controller : MdmAuthorizedController<IDeviceCommunicationSessionStatisticsV1UnitOfWork>
    {
        public WebDeviceCommunicationSessionStatisticsV1Controller()
            : this(null)
        {
        }

        public WebDeviceCommunicationSessionStatisticsV1Controller(IDeviceCommunicationSessionStatisticsV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IDeviceCommunicationSessionStatisticsV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(context);
        }

        /// <summary>
        /// Get device communication session statistics
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Device communication session statistics Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="DeviceCommunicationSessionStatisticsV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceCommunicationSessionStatisticsV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DeviceCommunicationSessionStatisticsV1Constraints() { };
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceCommunicationSessionStatisticsV1Service.LoadForApi(constraints, id, settings);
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
        /// Get device communication session statistics extended
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Device communication session statistics Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="DeviceCommunicationSessionStatisticsExtendedV1"/></returns>
        [Route("{id}/extended")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceCommunicationSessionStatisticsExtendedV1>))]
        public TrnWebApiResult LoadForExtended(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DeviceCommunicationSessionStatisticsV1Constraints() { };
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceCommunicationSessionStatisticsV1Service.LoadExtendedForApi(constraints, id, settings);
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
        /// Search device communication session statistics
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="DeviceCommunicationSessionStatisticsV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="DeviceCommunicationSessionStatisticsV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<DeviceCommunicationSessionStatisticsV1>>))]
        public TrnWebApiResult Search([FromUri] DeviceCommunicationSessionStatisticsV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DeviceCommunicationSessionStatisticsV1Constraints() { };
                    filters = filters ?? new DeviceCommunicationSessionStatisticsV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceCommunicationSessionStatisticsV1Service.SearchForApi(constraints, filters, settings);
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
        /// Search device communication session statistics extended
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="DeviceCommunicationSessionStatisticsExtendedV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="DeviceCommunicationSessionStatisticsExtendedV1"/> that matched the search criteria</returns>
        [Route("extended")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<DeviceCommunicationSessionStatisticsExtendedV1>>))]
        public TrnWebApiResult SearchForExtended([FromUri] DeviceCommunicationSessionStatisticsExtendedV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DeviceCommunicationSessionStatisticsV1Constraints() { };
                    filters = filters ?? new DeviceCommunicationSessionStatisticsExtendedV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceCommunicationSessionStatisticsV1Service.SearchExtendedForApi(constraints, filters, settings);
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
        /// Enqueue a device communication session statistics
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="DeviceCommunicationSessionStatisticsV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] DeviceCommunicationSessionStatisticsV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new DeviceCommunicationSessionStatisticsV1Constraints() { };
                    filters = filters ?? new DeviceCommunicationSessionStatisticsV1Filters();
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