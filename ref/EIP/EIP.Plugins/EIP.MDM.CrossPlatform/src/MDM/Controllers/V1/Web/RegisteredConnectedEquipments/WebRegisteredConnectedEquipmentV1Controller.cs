using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredConnectedEquipments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.RegisteredConnectedEquipments
{
    [SwaggerTag("WebRegisteredConnectedEquipmentV1", AddToDocument = true, Description = "Registered connected equipments")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/connectedequipments", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebRegisteredConnectedEquipmentV1Controller : MdmAuthorizedController<IRegisteredConnectedEquipmentV1UnitOfWork>
    {
        public WebRegisteredConnectedEquipmentV1Controller()
            : this(null)
        {
        }

        public WebRegisteredConnectedEquipmentV1Controller(IRegisteredConnectedEquipmentV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IRegisteredConnectedEquipmentV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetRegisteredConnectedEquipmentV1UnitOfWork(context);
        }

        /// <summary>
        /// Get registered connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="id">Registered connected equipment Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="RegisteredConnectedEquipmentV1"/></returns>
        [Route("{service}/{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<RegisteredConnectedEquipmentV1>))]
        public TrnWebApiResult Load(MdmServiceKind service, string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.RegisteredConnectedEquipmentV1Service.LoadForApi(service, id, settings);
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
        /// Search registered connected equipment
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="RegisteredConnectedEquipmentV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="RegisteredConnectedEquipmentV1"/> that matched the search criteria</returns>
        [Route("{service}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<RegisteredConnectedEquipmentV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, [FromUri] RegisteredConnectedEquipmentV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new RegisteredConnectedEquipmentV1Constraints() { Service = service };
                    filters = filters ?? new RegisteredConnectedEquipmentV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.RegisteredConnectedEquipmentV1Service.SearchForApi(constraints, filters, settings);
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
        /// Enqueue a report on registered connected equipments
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="RegisteredConnectedEquipmentV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, [FromUri] RegisteredConnectedEquipmentV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new RegisteredConnectedEquipmentV1Constraints() { Service = service };
                    filters = filters ?? new RegisteredConnectedEquipmentV1Filters();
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