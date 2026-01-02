using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Readings
{
    [SwaggerTag("WebReadingV1", AddToDocument = true, Description = @"Web: Readings")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/readings", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebReadingV1Controller : MdmAuthorizedController<IReadingV1UnitOfWork>
    {
        public WebReadingV1Controller()
            : this(null)
        {
        }

        public WebReadingV1Controller(IReadingV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IReadingV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetReadingsV1UnitOfWork(context);
        }

        /// <summary>
        /// Search for readings
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="ReadingV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="ReadingV1"/> that matched the search criteria</returns>
        [Route("{service}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<ReadingV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, [FromUri] ReadingV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new ReadingV1Constraints() { Service = service };
                    filters = filters ?? new ReadingV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.ReadingV1Service.SearchForApi(constraints, filters, settings);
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
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">Search criteria: see <see cref="ReadingV1Filters"/></param>
        /// <param name="settings">Report settings: see <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, [FromUri] ReadingV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new ReadingV1Constraints() { Service = service };
                    filters = filters ?? new ReadingV1Filters();
                    settings = settings ?? new TrnReportSettingsV1();

                    var outcome = UnitOfWork.CreateReport(PluginSettings.TAMMPluginCode, constraints, filters, settings,
                                                            new SwMassiveOperationBroadcaster(), new NotificationBroadcaster(), isAsync: AsyncAllowed);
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