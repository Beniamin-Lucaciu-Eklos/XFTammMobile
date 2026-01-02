using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConnectedEquipments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.SupplyPointConnectedEquipments
{
    [SwaggerTag("WebSupplyPointConnectedEquipmentV1", AddToDocument = true, Description = "Historical of connected equipments installed on the Supply point (e.g. SIM, converter, modem)")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/supplypointconnectedequipments", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebSupplyPointConnectedEquipmentV1Controller : MdmAuthorizedController<ISupplyPointConnectedEquipmentV1UnitOfWork>
    {
        public WebSupplyPointConnectedEquipmentV1Controller()
            : this(null)
        {
        }

        public WebSupplyPointConnectedEquipmentV1Controller(ISupplyPointConnectedEquipmentV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISupplyPointConnectedEquipmentV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSupplyPointConnectedEquipmentV1UnitOfWork(context);
        }

        /// <summary>
        /// Get supply point connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="id">Supply point connected equipment Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="SupplyPointConnectedEquipmentV1"/></returns>
        [Route("{service}/{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<SupplyPointConnectedEquipmentV1>))]
        public TrnWebApiResult Load(MdmServiceKind service, string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SupplyPointConnectedEquipmentV1Service.LoadForApi(service, id, settings);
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
        /// Search supply point connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="SupplyPointConnectedEquipmentV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="SupplyPointConnectedEquipmentV1"/> that matched the search criteria</returns>
        [Route("{service}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SupplyPointConnectedEquipmentV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, [FromUri] SupplyPointConnectedEquipmentV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new SupplyPointConnectedEquipmentV1Constraints() { Service = service };
                    filters = filters ?? new SupplyPointConnectedEquipmentV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SupplyPointConnectedEquipmentV1Service.SearchForApi(constraints, filters, settings);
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
        /// Enqueue a report on supply point connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="SupplyPointConnectedEquipmentV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, [FromUri] SupplyPointConnectedEquipmentV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new SupplyPointConnectedEquipmentV1Constraints() { Service = service };
                    filters = filters ?? new SupplyPointConnectedEquipmentV1Filters();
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
        /// Creates a supply point connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="supplyPointConnectedEquipment">Supply point connected equipment to create</param>
        /// <returns>The created <see cref="SupplyPointConnectedEquipmentV1"/></returns>
        [Route("{service}")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SupplyPointConnectedEquipmentV1>))]
        public TrnWebApiResult Create(MdmServiceKind service, SupplyPointConnectedEquipmentV1 supplyPointConnectedEquipment)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SupplyPointConnectedEquipmentV1Service.Create(service, supplyPointConnectedEquipment);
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
        /// Updates a supply point connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="supplyPointConnectedEquipment">Supply point connected equipment to update</param>
        /// <returns>The updated <see cref="SupplyPointConnectedEquipmentV1"/></returns>
        [Route("{service}")]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<SupplyPointConnectedEquipmentV1>))]
        public TrnWebApiResult Update(MdmServiceKind service, SupplyPointConnectedEquipmentV1 supplyPointConnectedEquipment)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SupplyPointConnectedEquipmentV1Service.Update(service, supplyPointConnectedEquipment);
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
        /// Deletes a supply point connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="id">Supply point connected equipment Id</param>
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
                    var outcome = UnitOfWork.SupplyPointConnectedEquipmentV1Service.Delete(service, id);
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