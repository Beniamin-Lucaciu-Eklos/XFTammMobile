using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.CurrentDeviceData
{
    [SwaggerTag("WebCurrentDeviceDataV1", AddToDocument = true, Description = @"Web: Current Device Data")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/currentdevicedata", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebCurrentDeviceDataV1Controller : MdmAuthorizedController<ICurrentDeviceDataV1UnitOfWork>
    {
        public WebCurrentDeviceDataV1Controller()
            : this(null)
        {
        }

        public WebCurrentDeviceDataV1Controller(ICurrentDeviceDataV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ICurrentDeviceDataV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCurrentDeviceDataV1UnitOfWork(context);
        }

        /// <summary>
        /// Get current device data
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="id">Device Data Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="DeviceDataExtendedV1"/> that matched the search criteria</returns>
        [Route("{service}/{id}/extended")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceDataExtendedV1>))]
        public TrnWebApiResult LoadForExtended(MdmServiceKind service, string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new CurrentDeviceDataV1Constraints() { Service = service };
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CurrentDeviceDataV1Service.LoadForExtendedApi(constraints, id, settings);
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
        /// Search current devices data extended
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="CurrentDeviceDataV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="DeviceDataExtendedV1"/> that matched the search criteria</returns>
        [Route("{service}/extended")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<DeviceDataExtendedV1>>))]
        public TrnWebApiResult SearchForExtended(MdmServiceKind service, [FromUri] CurrentDeviceDataV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new CurrentDeviceDataV1Constraints() { Service = service };
                    filters = filters ?? new CurrentDeviceDataV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CurrentDeviceDataV1Service.SearchForExtendedApi(constraints, filters, settings);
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
        /// Enqueue a report on current devices data
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="CurrentDeviceDataV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/extended/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReportForExtended(MdmServiceKind service, [FromUri] CurrentDeviceDataV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new CurrentDeviceDataV1Constraints() { Service = service };
                    filters = filters ?? new CurrentDeviceDataV1Filters();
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