using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.DeviceFirmware
{
    [SwaggerTag("WebDeviceFirmwareV1", AddToDocument = true, Description = "Web: device firmware")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/devicefirmware", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WebDeviceFirmwareV1Controller : MdmAuthorizedController<IDeviceFirmwareV1UnitOfWork>
    {
        public WebDeviceFirmwareV1Controller()
            : this(null)
        {
        }

        public WebDeviceFirmwareV1Controller(IDeviceFirmwareV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IDeviceFirmwareV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetDeviceFirmwareV1UnitOfWork(context);
        }

        /// <summary>
        /// Get a device firmware
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Device firmware Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="DeviceFirmwareInfoV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceFirmwareInfoV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceFirmwareV1Service.LoadForApi(id, settings);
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
        /// Search device firmware
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="DeviceFirmwareInfoV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="DeviceFirmwareInfoV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<DeviceFirmwareInfoV1>>))]
        public TrnWebApiResult Search([FromUri] DeviceFirmwareInfoV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new DeviceFirmwareInfoV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceFirmwareV1Service.SearchForApi(filters, settings);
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
        /// Creates a device firmware resource
        /// </summary>
        /// <version>1</version>
        /// <param name="deviceFirmware">Device firmware to create. See <see cref="DeviceFirmwareV1"/></param>
        /// <returns>The created <see cref="DeviceFirmwareInfoV1"/> resource info</returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceFirmwareInfoV1>))]
        public TrnWebApiResult Create(DeviceFirmwareV1 deviceFirmware)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.DeviceFirmwareV1Service.Create(deviceFirmware);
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
        /// Updates a device firmware info
        /// </summary>
        /// <version>1</version>
        /// <param name="deviceFirmwareEdit">Device firmware info to update. See <see cref="DeviceFirmwareEditV1"/></param>
        /// <returns>The updated <see cref="DeviceFirmwareInfoV1"/> resource info</returns>
        [Route()]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceFirmwareInfoV1>))]
        public TrnWebApiResult Update(DeviceFirmwareEditV1 deviceFirmwareEdit)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.DeviceFirmwareV1Service.Update(deviceFirmwareEdit);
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
        /// Delete a device firmware
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Id of the <see cref="DeviceFirmwareInfoV1"/> to delete</param>
        /// <returns></returns>
        [Route("{id}")]
        [HttpDelete]
        [SwaggerResponse(typeof(TrnDataOutcome<int>))]
        public TrnWebApiResult Delete(string id)
        {
            try
            {
                return DeleteResultOrFail(() =>
                {
                    var outcome = UnitOfWork.DeviceFirmwareV1Service.Delete(id);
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
        /// Download a file from server
        /// </summary>
        /// <version>1</version>
        /// <param name="id">File Id</param>
        /// <returns>File content (as a byte array)</returns>
        [Route("contents/{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<UserFileV1>))]
        public TrnWebApiFileResult<UserFileV1> DownloadContent(string id)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.UserFileV1Service.DownloadForApi(id);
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
        /// Enqueue a report.
        /// Result is returned asynchronously via a SignalR broadcaster.
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">Search criteria: see <see cref="DeviceFirmwareInfoV1Filters"/></param>
        /// <param name="settings">Report settings: see <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] DeviceFirmwareInfoV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new DeviceFirmwareInfoV1Filters();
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
    }
}