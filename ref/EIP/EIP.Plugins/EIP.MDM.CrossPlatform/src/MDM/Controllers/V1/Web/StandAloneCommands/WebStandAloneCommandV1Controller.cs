using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.StandAloneCommands
{
    [SwaggerTag("WebStandAloneCommandV1", AddToDocument = true,
    Description =
    @"Web: Stand-alone commands.
        Manages requests from an Web Erp to create a stand-alone commands.")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/standalonecommands", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebStandAloneCommandV1Controller : MdmAuthorizedController<ICommandV1UnitOfWork>
    {
        public WebStandAloneCommandV1Controller()
            : this(null)
        {
        }

        public WebStandAloneCommandV1Controller(ICommandV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ICommandV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCommandV1UnitOfWork(context);
        }

        /// <summary>
        /// Enqueues a (Web) Stand-alone command request. Return value represents just a \"take in charge\" of the request.
        /// </summary>
        /// <version>1</version>
        /// <param name="request">Command to enqueue</param>
        /// <returns>The enqueued <see cref="WebStandAloneCommandV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<WebStandAloneCommandV1>))]
        public TrnWebApiResult Enqueue(WebStandAloneCommandRequestV1 request)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CommandV1Service.EnqueueForWebApi(request);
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
        /// Get a stand-alone command extended
        /// </summary>
        /// <param name="id">Stand-alone command Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="WebStandAloneCommandExtendedV1"/></returns>
        [Route("{id}/extended")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<WebStandAloneCommandExtendedV1>))]
        public TrnWebApiResult LoadForExtended(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CommandV1Service.LoadForStandAloneCommandExtendedWebApi(id, settings);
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
        /// Search for stand-alone commands
        /// </summary>
        /// <param name="filters">See <see cref="StandAloneCommandV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WebStandAloneCommandV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WebStandAloneCommandV1>>))]
        public TrnWebApiResult Search([FromUri] StandAloneCommandV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new StandAloneCommandV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CommandV1Service.SearchForStandAloneCommandWebApi(filters, settings);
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
        /// <param name="filters">Search criteria: see <see cref="StandAloneCommandV1Filters"/></param>
        /// <param name="settings">Report settings: see <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] StandAloneCommandV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new StandAloneCommandV1Filters();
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