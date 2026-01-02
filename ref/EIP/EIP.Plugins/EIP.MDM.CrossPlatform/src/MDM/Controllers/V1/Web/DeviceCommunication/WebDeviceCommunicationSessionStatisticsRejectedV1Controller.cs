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
    [SwaggerTag("WebDeviceCommunicationSessionStatisticsRejectedV1", AddToDocument = true, Description = "Device communication session statistics rejected")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/devicecommunicationsessionstatisticsrejected", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebDeviceCommunicationSessionStatisticsRejectedV1Controller : MdmAuthorizedController<IDeviceCommunicationSessionStatisticsRejectedV1UnitOfWork>
    {
        public WebDeviceCommunicationSessionStatisticsRejectedV1Controller()
            : this(null)
        {
        }

        public WebDeviceCommunicationSessionStatisticsRejectedV1Controller(IDeviceCommunicationSessionStatisticsRejectedV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IDeviceCommunicationSessionStatisticsRejectedV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetDeviceCommunicationSessionStatisticsRejectedV1UnitOfWork(context);
        }

        /// <summary>
        /// Search device communication session statistics rejected extended
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="DeviceCommunicationSessionStatisticsRejectedExtendedV1"/> that matched the search criteria</returns>
        [Route("extended/{service}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<DeviceCommunicationSessionStatisticsRejectedExtendedV1>>))]
        public TrnWebApiResult SearchForExtended(MdmServiceKind service, [FromUri] DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DeviceCommunicationSessionStatisticsRejectedV1Constraints() 
                    { 
                        Service = service,
                    };
                    filters = filters ?? new DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceCommunicationSessionStatisticsRejectedV1Service.SearchExtendedForApi(constraints, filters, settings);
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
        /// Enqueue a device communication session statistics rejected
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, [FromUri] DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters, [FromUri] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new DeviceCommunicationSessionStatisticsRejectedV1Constraints()
                    {
                        Service = service,
                    };
                    filters = filters ?? new DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters();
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