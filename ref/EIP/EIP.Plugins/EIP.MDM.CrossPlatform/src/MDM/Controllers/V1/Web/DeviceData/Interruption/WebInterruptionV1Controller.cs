using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.DeviceData
{
    [SwaggerTag("WebInterruptionV1", AddToDocument = true, Description = "Device Data Interruption")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/interruptions", ApiVersions.ApiVersion1)]
    public class WebInterruptionV1Controller : MdmAuthorizedController<IInterruptionV1UnitOfWork>
    {
        public WebInterruptionV1Controller()
             : this(null)
        {
        }

        public WebInterruptionV1Controller(IInterruptionV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IInterruptionV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetInterruptionV1UnitOfWork(context);
        }

        /// <summary>
        /// Search devices data interruptions
        /// </summary>
        /// <param name="filters">See <see cref="ElectricInterruptionV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="ElectricInterruptionV1"/> that matched the search criteria</returns>
        [Route("electric/")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<ElectricInterruptionV1>>))]
        public TrnWebApiResult Search([FromUri] ElectricInterruptionV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new ElectricInterruptionV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.InterruptionV1Service.SearchForApi(filters, settings);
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
        /// Enqueue a report for data interruptions
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="ElectricInterruptionV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, [FromUri] ElectricInterruptionV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new InterruptionV1Constraints() { Service = service };
                    filters = filters ?? new ElectricInterruptionV1Filters();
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