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
    [SwaggerTag("WebDeviceCommunicationSessionStatisticsTestV1", AddToDocument = true, Description = "Device communication session statistics test")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/devicecommunicationsessionstatisticstest", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebDeviceCommunicationSessionStatisticsTestV1Controller : MdmAuthorizedController<IDeviceCommunicationSessionStatisticsTestV1UnitOfWork>
    {
        public WebDeviceCommunicationSessionStatisticsTestV1Controller()
            : this(null)
        {
        }

        public WebDeviceCommunicationSessionStatisticsTestV1Controller(IDeviceCommunicationSessionStatisticsTestV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IDeviceCommunicationSessionStatisticsTestV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetDeviceCommunicationSessionStatisticsTestV1UnitOfWork(context);
        }

        /// <summary>
        /// Search device communication tests
        /// </summary>
        /// <version>1</version>
        /// <param name="service">Service kind, see <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="DeviceCommunicationTestV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="DeviceCommunicationTestV1"/> that matched the search criteria</returns>
        [Route("{service}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<DeviceCommunicationTestV1>>))]
        public TrnWebApiResult SearchTests(MdmServiceKind service, [FromUri] DeviceCommunicationTestV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DeviceCommunicationSessionStatisticsTestV1Constraints()
                    {
                        Service = service,
                        Source = MdmDeviceCommunicationTestSource.TammMDM
                    };

                    filters = filters ?? new DeviceCommunicationTestV1Filters();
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
        /// Get device test communication
        /// </summary>
        /// <version>1</version>
        /// <param name="service">Service kind, see <see cref="MdmServiceKind"/></param>
        /// <param name="id">Device test communication Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="DeviceCommunicationTestV1"/></returns>
        [Route("{service}/{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceCommunicationTestV1>))]
        public TrnWebApiResult LoadTest(MdmServiceKind service, string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DeviceCommunicationSessionStatisticsTestV1Constraints()
                    {
                        Service = service,
                        Source = MdmDeviceCommunicationTestSource.TammMDM
                    };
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
        /// Enqueue a device test communication
        /// </summary>
        /// <version>1</version>
        /// <param name="service">Service kind, see <see cref="MdmServiceKind"/></param>
        /// <param name="request">Test communication to enqueue</param>
        /// <returns>The enqueued test</returns>
        [Route("{service}")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceCommunicationTestV1>))]
        public TrnWebApiResult EnqueueTest(MdmServiceKind service, DeviceCommunicationTestRequestV1 request)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DeviceCommunicationSessionStatisticsTestV1Constraints()
                    {
                        Service = service,
                        Source = MdmDeviceCommunicationTestSource.TammMDM
                    };

                    var outcome = UnitOfWork.DeviceCommunicationSessionStatisticsV1Service.EnqueueForApi(constraints, request);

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
        /// <param name="service">Service kind, see <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="DeviceCommunicationTestV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, [FromUri] DeviceCommunicationTestV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new DeviceCommunicationSessionStatisticsTestV1Constraints()
                    {
                        Service = service,
                        Source = MdmDeviceCommunicationTestSource.TammMDM
                    };
                    filters = filters ?? new DeviceCommunicationTestV1Filters();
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