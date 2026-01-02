using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.WarehouseConnectedEquipments
{
    /// <summary>
    /// Web: Warehouse Devices (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/warehouseconnectedequipments", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebWarehouseConnectedEquipmentV1Controller : MdmAuthorizedController<IWarehouseConnectedEquipmentV1UnitOfWork>
    {
        public WebWarehouseConnectedEquipmentV1Controller()
            : this(null)
        {
        }

        public WebWarehouseConnectedEquipmentV1Controller(IWarehouseConnectedEquipmentV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IWarehouseConnectedEquipmentV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetWarehouseConnectedEquipmentV1UnitOfWork(context);
        }

        /// <summary>
        /// Get warehouse connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="id">warehouse connected equipment Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="WarehouseConnectedEquipmentV1"/></returns>
        [Route("{service}/{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<WarehouseConnectedEquipmentV1>))]
        public TrnWebApiResult Load(MdmServiceKind service, string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WarehouseConnectedEquipmentV1Service.LoadForApi(service, id, settings);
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
        /// Search warehouse connected equipments
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="WarehouseConnectedEquipmentV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WarehouseConnectedEquipmentV1"/> that matched the search criteria</returns>
        [Route("{service}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WarehouseConnectedEquipmentV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, [FromUri] WarehouseConnectedEquipmentV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new WarehouseConnectedEquipmentV1Constraints() { Service = service };
                    filters = filters ?? new WarehouseConnectedEquipmentV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WarehouseConnectedEquipmentV1Service.SearchForApi(constraints, filters, settings);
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
        /// Enqueue a report on warehouse connected equipments
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="WarehouseConnectedEquipmentV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, [FromUri] WarehouseConnectedEquipmentV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new WarehouseConnectedEquipmentV1Constraints() { Service = service };
                    filters = filters ?? new WarehouseConnectedEquipmentV1Filters();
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

        /// <summary>
        /// Creates a warehouse connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="warehouseConnectedEquipment">Warehouse meter to create</param>
        /// <returns>The created <see cref="WarehouseConnectedEquipmentV1"/></returns>
        [Route("{service}")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<WarehouseConnectedEquipmentV1>))]
        public TrnWebApiResult Create(MdmServiceKind service, WarehouseConnectedEquipmentV1 warehouseConnectedEquipment)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WarehouseConnectedEquipmentV1Service.Create(service, warehouseConnectedEquipment);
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
        /// Updates a warehouse connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="warehouseConnectedEquipment">Registered Meter to update</param>
        /// <returns>The updated <see cref="WarehouseConnectedEquipmentV1"/></returns>
        [Route("{service}")]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<WarehouseConnectedEquipmentV1>))]
        public TrnWebApiResult Update(MdmServiceKind service, WarehouseConnectedEquipmentV1 warehouseConnectedEquipment)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WarehouseConnectedEquipmentV1Service.Update(service, warehouseConnectedEquipment);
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
        /// Deletes a warehouse connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="id">Warehouse meter Id</param>
        /// <returns></returns>
        [Route("{service}/{id}")]
        [HttpDelete]
        [SwaggerResponse(typeof(TrnDataOutcome<int>))]
        public TrnWebApiResult Delete(MdmServiceKind service, string id)
        {
            try
            {
                return DeleteResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WarehouseConnectedEquipmentV1Service.Delete(service, id);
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
        /// Deletes a warehouse connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="idItems">List of Id of the <see cref="WarehouseConnectedEquipmentV1"/> to delete</param>
        /// <returns></returns>
        [Route("{service}")]
        [HttpDelete]
        [SwaggerResponse(typeof(TrnDataOutcome<int>))]
        public TrnWebApiResult DeleteForDataSet(MdmServiceKind service, [FromUri] List<string> idItems)
        {
            try
            {
                return DeleteResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WarehouseConnectedEquipmentV1Service.DeleteForDataSet(service, idItems);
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