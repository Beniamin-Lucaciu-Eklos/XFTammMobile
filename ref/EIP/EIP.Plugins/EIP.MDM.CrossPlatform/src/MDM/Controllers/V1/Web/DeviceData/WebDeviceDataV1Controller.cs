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

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.DeviceData
{
    [SwaggerTag("WebDeviceDataV1", AddToDocument = true, Description = @"Web: Device Data")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/devicedata", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebDeviceDataV1Controller : MdmAuthorizedController<IDeviceDataV1UnitOfWork>
    {
        public WebDeviceDataV1Controller()
            : this(null)
        {
        }

        public WebDeviceDataV1Controller(IDeviceDataV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IDeviceDataV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetDeviceDataV1UnitOfWork(context);
        }

        /// <summary>
        /// Get device data
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="id">Device Data Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="DeviceDataV1"/> that matched the search criteria</returns>
        [Route("{service}/{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceDataV1>))]
        public TrnWebApiResult Load(MdmServiceKind service, string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DeviceDataV1Constraints() { Service = service };
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceDataV1Service.LoadForApi(constraints, id, settings);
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
        /// Get device data extended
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
                    var constraints = new DeviceDataV1Constraints() { Service = service };
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceDataV1Service.LoadForExtendedApi(constraints, id, settings);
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
        /// Search devices data
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="DeviceDataV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="DeviceDataV1"/> that matched the search criteria</returns>
        [Route("{service}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<DeviceDataV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, [FromUri] DeviceDataV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DeviceDataV1Constraints() { Service = service };
                    filters = filters ?? new DeviceDataV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceDataV1Service.SearchForApi(constraints, filters, settings);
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
        /// Search devices data extended
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="DeviceDataExtendedV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="DeviceDataExtendedV1"/> that matched the search criteria</returns>
        [Route("{service}/extended")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<DeviceDataExtendedV1>>))]
        public TrnWebApiResult SearchForExtended(MdmServiceKind service, [FromUri] DeviceDataExtendedV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DeviceDataV1Constraints() { Service = service };
                    filters = filters ?? new DeviceDataExtendedV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceDataV1Service.SearchForExtendedApi(constraints, filters, settings);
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
        /// Enqueue a report on devices data
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="DeviceDataV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, [FromUri] DeviceDataV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new DeviceDataV1Constraints() { Service = service };
                    filters = filters ?? new DeviceDataV1Filters();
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