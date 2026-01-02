using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.WarehouseMeters
{
    [SwaggerTag("WebWarehouseMeterV1", AddToDocument = true, Description = "WebWarehouse meter")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/warehousemeters", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebWarehouseMeterV1Controller : MdmAuthorizedController<IWarehouseMeterV1UnitOfWork>
    {
        public WebWarehouseMeterV1Controller()
            : this(null)
        {
        }

        public WebWarehouseMeterV1Controller(IWarehouseMeterV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IWarehouseMeterV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetWarehouseMeterV1UnitOfWork(context);
        }

        /// <summary>
        /// Get warehouse meter
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="id">Warehouse meter Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="WarehouseMeterV1"/></returns>
        [Route("{service}/{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<WarehouseMeterV1>))]
        public TrnWebApiResult Load(MdmServiceKind service, string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WarehouseMeterV1Service.LoadForApi(service, id, settings);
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
        /// Search warehouse meter
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="WarehouseMeterV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WarehouseMeterV1"/> that matched the search criteria</returns>
        [Route("{service}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WarehouseMeterV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, [FromUri] WarehouseMeterV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new WarehouseMeterV1Constraints() { Service = service };
                    filters = filters ?? new WarehouseMeterV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WarehouseMeterV1Service.SearchForApi(constraints, filters, settings);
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
        /// Enqueue a report on warehouse meters
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="WarehouseMeterV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, [FromUri] WarehouseMeterV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new WarehouseMeterV1Constraints() { Service = service };
                    filters = filters ?? new WarehouseMeterV1Filters();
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
        /// Creates a warehouse meter
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="warehouseMeter">Warehouse meter to create</param>
        /// <returns>The created <see cref="WarehouseMeterV1"/></returns>
        [Route("{service}")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<WarehouseMeterV1>))]
        public TrnWebApiResult Create(MdmServiceKind service, WarehouseMeterV1 warehouseMeter)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WarehouseMeterV1Service.Create(service, warehouseMeter);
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
        /// Updates a warehouse meter
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="warehouseMeter">Registered Meter to update</param>
        /// <returns>The updated <see cref="WarehouseMeterV1"/></returns>
        [Route("{service}")]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<WarehouseMeterV1>))]
        public TrnWebApiResult Update(MdmServiceKind service, WarehouseMeterV1 warehouseMeter)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WarehouseMeterV1Service.Update(service, warehouseMeter);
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
        /// Deletes a warehouse meter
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
                    var outcome = UnitOfWork.WarehouseMeterV1Service.Delete(service, id);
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
        /// Deletes a warehouse meter
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="idItems">List of Id of the <see cref="WarehouseMeterV1"/> to delete</param>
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
                    var outcome = UnitOfWork.WarehouseMeterV1Service.DeleteForDataSet(service, idItems);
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